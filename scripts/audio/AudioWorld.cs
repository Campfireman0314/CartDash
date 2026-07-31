using System;
using System.Collections.Generic;
using Godot;

namespace CartDash.Audio;

/// <summary>
/// Owns persistent acoustic identities and keeps middleware instances private.
/// Calls are main-thread only; gameplay submits meaning, never runtime handles.
/// </summary>
public sealed class AudioWorld
{
    private sealed class SourceEntry
    {
        public required AudioSourceRegistration Registration { get; init; }
        public AudioProfile Profile { get; init; }
        public AudioSourceLifecycle Lifecycle { get; set; }
        public AudioHandle Handle { get; set; } = AudioHandle.Invalid;
        public AudioSpatialAttributes Spatial { get; set; }
        public Dictionary<AudioParameterId, float> Parameters { get; } = new();
        public Dictionary<AudioParameterId, AudioParameterTrack> ParameterTracks { get; } = new();
        public bool WantsPlayback { get; set; }
        public float Audibility { get; set; } = 1.0f;
    }

    private readonly record struct VoiceCandidate(AudioSourceId SourceId, SourceEntry Source);

    private readonly IAudioRuntime _runtime;
    private readonly AudioCatalog _catalog;
    private readonly AudioVoiceBudget _voiceBudget;
    private readonly Dictionary<AudioSourceId, SourceEntry> _sources = new();
    private readonly Dictionary<AudioBankId, int> _bankReferences = new();
    private readonly Dictionary<AudioMixStateId, float> _mixStates = new();
    private readonly List<VoiceCandidate> _voiceCandidates = new();
    private readonly HashSet<AudioSourceId> _selectedVoices = new();
    private readonly int[] _categoryVoiceCounts = new int[Enum.GetValues<AudioCategory>().Length];
    private readonly float[] _categoryGains = new float[Enum.GetValues<AudioCategory>().Length];
    private readonly int _ownerThreadId = System.Environment.CurrentManagedThreadId;
    private readonly AudioTraceBuffer _trace;
    private ulong _nextSourceId = 1;
    private ulong _nextListenerId = 1;
    private AudioListenerId _listenerOwner;
    private AudioListenerState _listenerState;
    private int _rejectedCommands;
    private bool _shutdown;
    private float _masterGain = 1.0f;

    public AudioWorld(
        IAudioRuntime runtime,
        AudioCatalog catalog = null,
        AudioVoiceBudget voiceBudget = null,
        int traceCapacity = 512)
    {
        _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
        if (!runtime.IsInitialized)
            throw new InvalidOperationException("The audio runtime must be initialized before AudioWorld is created.");

        _catalog = catalog;
        _voiceBudget = voiceBudget ?? new AudioVoiceBudget();
        IReadOnlyList<string> budgetErrors = _voiceBudget.ValidateBudget();
        if (budgetErrors.Count > 0)
            throw new ArgumentException(string.Join(" ", budgetErrors), nameof(voiceBudget));
        _trace = new AudioTraceBuffer(traceCapacity);
        Array.Fill(_categoryGains, 1.0f);
    }

    public event Action<AudioAccessibilityCue> AccessibilityCueRaised;

    public AudioRuntimeCapabilities RuntimeCapabilities => _runtime.Capabilities;
    public AudioSourceId RegisterSource(AudioCueId cueId)
    {
        EnsureUsable();
        if (_catalog == null || !_catalog.TryGetProfile(cueId, out AudioProfile profile))
            throw new InvalidOperationException($"Audio cue '{cueId}' is absent from the active catalog.");

        return RegisterSource(profile.BuildRegistration(), profile);
    }

    public AudioSourceId RegisterSource(in AudioSourceRegistration registration)
    {
        return RegisterSource(registration, null);
    }

    public AudioListenerId AllocateListenerId()
    {
        EnsureUsable();
        return new AudioListenerId(_nextListenerId++);
    }

    public bool SetSpatialAttributes(AudioSourceId sourceId, in AudioSpatialAttributes spatial)
    {
        EnsureUsable();
        if (!TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        source.Spatial = spatial;
        return source.Lifecycle != AudioSourceLifecycle.Realized
            || _runtime.SetSpatialAttributes(source.Handle, spatial);
    }

    public bool SetSourceAudibility(AudioSourceId sourceId, float audibility)
    {
        EnsureUsable();
        if (!float.IsFinite(audibility) || !TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        source.Audibility = Math.Clamp(audibility, 0.0f, 1.0f);
        RebalanceVoices();
        return true;
    }

    public bool SetParameter(AudioSourceId sourceId, AudioParameterId parameterId, float normalizedValue)
    {
        EnsureUsable();
        if (!parameterId.IsValid || !float.IsFinite(normalizedValue) || !TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        float clampedValue = Math.Clamp(normalizedValue, 0.0f, 1.0f);
        source.ParameterTracks.Remove(parameterId);
        source.Parameters[parameterId] = clampedValue;
        bool succeeded = source.Lifecycle != AudioSourceLifecycle.Realized
            || _runtime.SetParameter(source.Handle, parameterId, clampedValue);
        _trace.Write(AudioTraceKind.ParameterWritten, sourceId, source.Registration.CueId, clampedValue, succeeded);
        return succeeded;
    }

    public bool SetParameterTarget(
        AudioSourceId sourceId,
        AudioParameterId parameterId,
        float normalizedTarget,
        float attackSeconds,
        float releaseSeconds,
        float deadBand)
    {
        EnsureUsable();
        if (!parameterId.IsValid || !float.IsFinite(normalizedTarget) || !TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        if (!source.ParameterTracks.TryGetValue(parameterId, out AudioParameterTrack track))
        {
            float initial = source.Parameters.GetValueOrDefault(parameterId, Math.Clamp(normalizedTarget, 0.0f, 1.0f));
            track = new AudioParameterTrack(initial, attackSeconds, releaseSeconds, deadBand);
            source.ParameterTracks.Add(parameterId, track);
        }
        track.SetTarget(normalizedTarget);
        return true;
    }

    public bool SetParameterTarget(AudioSourceId sourceId, AudioParameterProfile profile, float normalizedTarget)
    {
        EnsureUsable();
        if (profile == null || profile.ValidateParameter().Count > 0)
            return Reject(sourceId);

        return SetParameterTarget(
            sourceId,
            new AudioParameterId(profile.ParameterId),
            normalizedTarget,
            profile.AttackSeconds,
            profile.ReleaseSeconds,
            profile.DeadBand);
    }

    public bool ActivateSource(AudioSourceId sourceId)
    {
        EnsureUsable();
        if (!TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);
        if (source.WantsPlayback)
            return true;

        source.WantsPlayback = true;
        source.Lifecycle = AudioSourceLifecycle.Virtual;
        _trace.Write(AudioTraceKind.SourceActivated, sourceId, source.Registration.CueId);
        RebalanceVoices();
        RaiseAccessibilityCue(sourceId, source.Profile);
        return true;
    }

    public bool DeactivateSource(AudioSourceId sourceId, AudioStopMode stopMode = AudioStopMode.AllowFadeOut)
    {
        EnsureUsable();
        if (!TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        source.WantsPlayback = false;
        bool stopped = StopRealizedSource(sourceId, source, stopMode, AudioSourceLifecycle.Registered);
        source.Lifecycle = AudioSourceLifecycle.Registered;
        RebalanceVoices();
        return stopped;
    }

    public bool UnregisterSource(AudioSourceId sourceId, AudioStopMode stopMode = AudioStopMode.Immediate)
    {
        EnsureUsable();
        if (!TryGetSource(sourceId, out SourceEntry source))
            return Reject(sourceId);

        bool stopped = StopRealizedSource(sourceId, source, stopMode, AudioSourceLifecycle.Registered);
        _sources.Remove(sourceId);
        _trace.Write(AudioTraceKind.SourceUnregistered, sourceId, source.Registration.CueId, succeeded: stopped);
        RebalanceVoices();
        return stopped;
    }

    public bool PlayOneShot(in AudioIntent intent)
    {
        EnsureUsable();
        if (!intent.CueId.IsValid)
            return Reject(intent.SourceId);

        AudioProfile profile = null;
        AudioSourceRegistration registration = new(
            intent.CueId,
            intent.IsSpatial,
            IsLooping: false,
            intent.Priority);
        if (_catalog != null && _catalog.TryGetProfile(intent.CueId, out profile))
            registration = profile.BuildRegistration() with { IsLooping = false };

        if (registration.BankId.IsValid && _runtime.GetBankState(registration.BankId) != AudioBankState.Loaded)
            return Reject(intent.SourceId);

        AudioSpatialAttributes spatial = intent.Spatial;
        if (intent.SourceId.IsValid && _sources.TryGetValue(intent.SourceId, out SourceEntry attachedSource))
            spatial = attachedSource.Spatial;

        var request = new AudioEventRequest(
            intent.CueId,
            intent.SourceId,
            spatial,
            registration.IsSpatial,
            IsLooping: false,
            registration.Priority,
            registration.Category,
            registration.BankId);

        AudioHandle handle = _runtime.CreateEvent(request);
        if (!handle.IsValid)
            return Reject(intent.SourceId);

        bool configured = !registration.IsSpatial || _runtime.SetSpatialAttributes(handle, spatial);
        bool started = configured && _runtime.Start(handle);
        bool released = _runtime.Release(handle);
        bool succeeded = configured && started && released;
        _trace.Write(AudioTraceKind.OneShotSubmitted, intent.SourceId, intent.CueId, succeeded: succeeded);
        if (succeeded)
            RaiseAccessibilityCue(intent.SourceId, profile);
        return succeeded;
    }

    public bool SetListener(AudioListenerId ownerId, in AudioListenerState listener)
    {
        EnsureUsable();
        if (!ownerId.IsValid || (_listenerOwner.IsValid && _listenerOwner != ownerId))
        {
            _trace.Write(AudioTraceKind.ListenerRejected, succeeded: false);
            return Reject();
        }
        if (!_runtime.SetListener(listener))
            return Reject();

        _listenerOwner = ownerId;
        _listenerState = listener;
        _trace.Write(AudioTraceKind.ListenerClaimed);
        return true;
    }

    public bool ReleaseListener(AudioListenerId ownerId)
    {
        EnsureUsable();
        if (!_listenerOwner.IsValid || _listenerOwner != ownerId)
        {
            _trace.Write(AudioTraceKind.ListenerRejected, succeeded: false);
            return Reject();
        }

        _runtime.ClearListener();
        _listenerOwner = default;
        return true;
    }

    public bool AcquireBank(AudioBankId bankId)
    {
        EnsureUsable();
        if (!bankId.IsValid)
            return Reject();

        int references = _bankReferences.GetValueOrDefault(bankId);
        if (references == 0 && !_runtime.LoadBank(bankId))
            return Reject();

        _bankReferences[bankId] = references + 1;
        _trace.Write(AudioTraceKind.BankAcquired, value: references + 1);
        RebalanceVoices();
        return true;
    }

    public bool ReleaseBank(AudioBankId bankId)
    {
        EnsureUsable();
        if (!bankId.IsValid || !_bankReferences.TryGetValue(bankId, out int references))
            return Reject();

        if (references > 1)
        {
            _bankReferences[bankId] = references - 1;
            _trace.Write(AudioTraceKind.BankReleased, value: references - 1);
            return true;
        }

        foreach ((AudioSourceId sourceId, SourceEntry source) in _sources)
        {
            if (source.Registration.BankId == bankId && source.Lifecycle == AudioSourceLifecycle.Realized)
                StopRealizedSource(sourceId, source, AudioStopMode.Immediate, AudioSourceLifecycle.Virtual);
        }

        if (!_runtime.UnloadBank(bankId))
        {
            RebalanceVoices();
            return Reject();
        }
        _bankReferences.Remove(bankId);
        _trace.Write(AudioTraceKind.BankReleased);
        return true;
    }

    public bool SetMixState(AudioMixStateId mixStateId, float intensity)
    {
        EnsureUsable();
        if (!mixStateId.IsValid || !float.IsFinite(intensity))
            return Reject();

        float clamped = Math.Clamp(intensity, 0.0f, 1.0f);
        if (!_runtime.SetMixState(mixStateId, clamped))
            return Reject();
        _mixStates[mixStateId] = clamped;
        _trace.Write(AudioTraceKind.MixChanged, value: clamped);
        return true;
    }

    public bool ClearMixState(AudioMixStateId mixStateId)
    {
        EnsureUsable();
        if (!mixStateId.IsValid || !_mixStates.ContainsKey(mixStateId) || !_runtime.ClearMixState(mixStateId))
            return Reject();

        _mixStates.Remove(mixStateId);
        _trace.Write(AudioTraceKind.MixChanged);
        return true;
    }

    public bool SetMasterGain(float normalizedGain)
    {
        EnsureUsable();
        if (!float.IsFinite(normalizedGain))
            return Reject();

        float clamped = Math.Clamp(normalizedGain, 0.0f, 1.0f);
        if (!_runtime.SetMasterGain(clamped))
            return Reject();
        _masterGain = clamped;
        return true;
    }

    public bool SetCategoryGain(AudioCategory category, float normalizedGain)
    {
        EnsureUsable();
        int index = (int)category;
        if (index < 0 || index >= _categoryGains.Length || !float.IsFinite(normalizedGain))
            return Reject();

        float clamped = Math.Clamp(normalizedGain, 0.0f, 1.0f);
        if (!_runtime.SetCategoryGain(category, clamped))
            return Reject();
        _categoryGains[index] = clamped;
        return true;
    }

    public bool TryRecoverRuntimeDevice()
    {
        EnsureUsable();
        if (!_runtime.TryRecoverDevice())
            return Reject();

        foreach (AudioBankId bankId in _bankReferences.Keys)
            _runtime.LoadBank(bankId);
        foreach ((AudioMixStateId mixStateId, float intensity) in _mixStates)
            _runtime.SetMixState(mixStateId, intensity);
        _runtime.SetMasterGain(_masterGain);
        foreach (AudioCategory category in Enum.GetValues<AudioCategory>())
            _runtime.SetCategoryGain(category, _categoryGains[(int)category]);
        if (_listenerOwner.IsValid)
            _runtime.SetListener(_listenerState);

        foreach (SourceEntry source in _sources.Values)
        {
            if (source.Lifecycle != AudioSourceLifecycle.Realized)
                continue;
            if (!_runtime.IsHandleValid(source.Handle))
            {
                source.Handle = AudioHandle.Invalid;
                source.Lifecycle = AudioSourceLifecycle.Virtual;
                continue;
            }

            if (source.Registration.IsSpatial)
                _runtime.SetSpatialAttributes(source.Handle, source.Spatial);
            foreach ((AudioParameterId parameterId, float value) in source.Parameters)
                _runtime.SetParameter(source.Handle, parameterId, value);
        }
        RebalanceVoices();
        _trace.Write(AudioTraceKind.RuntimeRecovered);
        return true;
    }

    public void SetPaused(bool paused)
    {
        EnsureUsable();
        _runtime.SetPaused(paused);
    }

    public void Tick(double deltaSeconds)
    {
        EnsureUsable();
        double safeDelta = Math.Max(0.0, deltaSeconds);
        UpdateParameters(safeDelta);
        _runtime.Update(safeDelta);
    }

    public AudioWorldDiagnostics GetDiagnostics()
    {
        EnsureThread();
        int realized = 0;
        int virtualSources = 0;
        foreach (SourceEntry source in _sources.Values)
        {
            if (source.Lifecycle == AudioSourceLifecycle.Realized)
                realized++;
            else if (source.Lifecycle == AudioSourceLifecycle.Virtual)
                virtualSources++;
        }

        return new AudioWorldDiagnostics(
            _sources.Count,
            virtualSources,
            realized,
            _listenerOwner.IsValid,
            _rejectedCommands,
            _mixStates.Count,
            _bankReferences.Count,
            _runtime.GetDiagnostics());
    }

    public int CopyTrace(Span<AudioTraceRecord> destination)
    {
        EnsureThread();
        return _trace.CopyTo(destination);
    }

    public void Shutdown()
    {
        EnsureThread();
        if (_shutdown)
            return;

        foreach (SourceEntry source in _sources.Values)
        {
            if (source.Lifecycle != AudioSourceLifecycle.Realized)
                continue;
            _runtime.Stop(source.Handle, AudioStopMode.Immediate);
            _runtime.Release(source.Handle);
        }

        foreach (AudioMixStateId mixStateId in _mixStates.Keys)
            _runtime.ClearMixState(mixStateId);
        foreach (AudioBankId bankId in _bankReferences.Keys)
            _runtime.UnloadBank(bankId);

        _sources.Clear();
        _mixStates.Clear();
        _bankReferences.Clear();
        if (_listenerOwner.IsValid)
            _runtime.ClearListener();
        _listenerOwner = default;
        _runtime.Shutdown();
        _shutdown = true;
    }

    internal bool TryGetRuntimeHandle(AudioSourceId sourceId, out AudioHandle handle)
    {
        EnsureUsable();
        if (_sources.TryGetValue(sourceId, out SourceEntry source)
            && source.Lifecycle == AudioSourceLifecycle.Realized)
        {
            handle = source.Handle;
            return true;
        }

        handle = AudioHandle.Invalid;
        return false;
    }

    internal bool TryGetProfile(AudioCueId cueId, out AudioProfile profile)
    {
        EnsureUsable();
        if (_catalog != null && cueId.IsValid && _catalog.TryGetProfile(cueId, out AudioProfile found))
        {
            profile = found;
            return true;
        }

        profile = null;
        return false;
    }

    internal bool TryGetCurrentParameter(AudioSourceId sourceId, AudioParameterId parameterId, out float value)
    {
        EnsureUsable();
        if (_sources.TryGetValue(sourceId, out SourceEntry source)
            && source.Parameters.TryGetValue(parameterId, out value))
            return true;
        value = 0.0f;
        return false;
    }

    public bool TryGetSpatialAttributes(AudioSourceId sourceId, out AudioSpatialAttributes spatial)
    {
        EnsureUsable();
        if (_sources.TryGetValue(sourceId, out SourceEntry source))
        {
            spatial = source.Spatial;
            return true;
        }
        spatial = default;
        return false;
    }

    private AudioSourceId RegisterSource(in AudioSourceRegistration registration, AudioProfile profile)
    {
        EnsureUsable();
        if (!registration.CueId.IsValid)
            throw new ArgumentException("A registered source requires a valid cue ID.", nameof(registration));

        var sourceId = new AudioSourceId(_nextSourceId++);
        _sources.Add(sourceId, new SourceEntry
        {
            Registration = registration,
            Profile = profile,
            Lifecycle = AudioSourceLifecycle.Registered,
            Spatial = AudioSpatialAttributes.At(Transform3D.Identity),
        });
        _trace.Write(AudioTraceKind.SourceRegistered, sourceId, registration.CueId);
        return sourceId;
    }

    private void RebalanceVoices()
    {
        _voiceCandidates.Clear();
        _selectedVoices.Clear();
        Array.Clear(_categoryVoiceCounts);
        foreach ((AudioSourceId sourceId, SourceEntry source) in _sources)
        {
            if (source.WantsPlayback)
                _voiceCandidates.Add(new VoiceCandidate(sourceId, source));
        }

        _voiceCandidates.Sort(static (left, right) =>
        {
            int priority = right.Source.Registration.Priority.CompareTo(left.Source.Registration.Priority);
            if (priority != 0)
                return priority;
            int audibility = right.Source.Audibility.CompareTo(left.Source.Audibility);
            return audibility != 0 ? audibility : left.SourceId.Value.CompareTo(right.SourceId.Value);
        });

        int selected = 0;
        foreach (VoiceCandidate candidate in _voiceCandidates)
        {
            SourceEntry source = candidate.Source;
            int categoryIndex = (int)source.Registration.Category;
            bool bankReady = !source.Registration.BankId.IsValid
                || _runtime.GetBankState(source.Registration.BankId) == AudioBankState.Loaded;
            bool categoryAvailable = _categoryVoiceCounts[categoryIndex] < _voiceBudget.GetLimit(source.Registration.Category);
            bool shouldRealize = bankReady
                && source.Audibility > 0.001f
                && selected < _voiceBudget.Total
                && categoryAvailable;

            if (!shouldRealize)
                continue;

            _selectedVoices.Add(candidate.SourceId);
            selected++;
            _categoryVoiceCounts[categoryIndex]++;
        }

        // Release displaced voices before realizing replacements so the cap is never
        // exceeded even transiently during a priority change.
        foreach (VoiceCandidate candidate in _voiceCandidates)
        {
            SourceEntry source = candidate.Source;
            if (!_selectedVoices.Contains(candidate.SourceId)
                && source.Lifecycle == AudioSourceLifecycle.Realized)
            {
                StopRealizedSource(candidate.SourceId, source, AudioStopMode.AllowFadeOut, AudioSourceLifecycle.Virtual);
            }
            else if (!_selectedVoices.Contains(candidate.SourceId))
            {
                source.Lifecycle = AudioSourceLifecycle.Virtual;
            }
        }

        foreach (VoiceCandidate candidate in _voiceCandidates)
        {
            if (_selectedVoices.Contains(candidate.SourceId)
                && candidate.Source.Lifecycle != AudioSourceLifecycle.Realized)
                RealizeSource(candidate.SourceId, candidate.Source);
        }
    }

    private bool RealizeSource(AudioSourceId sourceId, SourceEntry source)
    {
        var request = new AudioEventRequest(
            source.Registration.CueId,
            sourceId,
            source.Spatial,
            source.Registration.IsSpatial,
            source.Registration.IsLooping,
            source.Registration.Priority,
            source.Registration.Category,
            source.Registration.BankId);

        AudioHandle handle = _runtime.CreateEvent(request);
        if (!handle.IsValid)
            return false;
        if (source.Registration.IsSpatial && !_runtime.SetSpatialAttributes(handle, source.Spatial))
        {
            _runtime.Release(handle);
            return false;
        }

        foreach ((AudioParameterId parameterId, float value) in source.Parameters)
        {
            if (!_runtime.SetParameter(handle, parameterId, value))
            {
                _runtime.Release(handle);
                return false;
            }
        }
        if (!_runtime.Start(handle))
        {
            _runtime.Release(handle);
            return false;
        }

        source.Handle = handle;
        source.Lifecycle = AudioSourceLifecycle.Realized;
        foreach (AudioParameterTrack track in source.ParameterTracks.Values)
            track.MarkForResend();
        _trace.Write(AudioTraceKind.SourceRealized, sourceId, source.Registration.CueId);
        return true;
    }

    private bool StopRealizedSource(
        AudioSourceId sourceId,
        SourceEntry source,
        AudioStopMode stopMode,
        AudioSourceLifecycle nextState)
    {
        if (source.Lifecycle != AudioSourceLifecycle.Realized)
        {
            source.Lifecycle = nextState;
            return true;
        }

        bool stopped = _runtime.Stop(source.Handle, stopMode);
        bool released = _runtime.Release(source.Handle);
        source.Handle = AudioHandle.Invalid;
        source.Lifecycle = nextState;
        _trace.Write(
            nextState == AudioSourceLifecycle.Virtual ? AudioTraceKind.SourceVirtualized : AudioTraceKind.SourceStopped,
            sourceId,
            source.Registration.CueId,
            succeeded: stopped && released);
        return stopped && released;
    }

    private void UpdateParameters(double deltaSeconds)
    {
        foreach ((AudioSourceId sourceId, SourceEntry source) in _sources)
        {
            foreach ((AudioParameterId parameterId, AudioParameterTrack track) in source.ParameterTracks)
            {
                if (!track.Step(deltaSeconds, out float value))
                    continue;

                source.Parameters[parameterId] = value;
                bool succeeded = source.Lifecycle != AudioSourceLifecycle.Realized
                    || _runtime.SetParameter(source.Handle, parameterId, value);
                _trace.Write(AudioTraceKind.ParameterWritten, sourceId, source.Registration.CueId, value, succeeded);
            }
        }
    }

    private void RaiseAccessibilityCue(AudioSourceId sourceId, AudioProfile profile)
    {
        if (profile == null || (string.IsNullOrWhiteSpace(profile.CaptionKey) && string.IsNullOrWhiteSpace(profile.VisualCueId)))
            return;

        AccessibilityCueRaised?.Invoke(new AudioAccessibilityCue(
            new AudioCueId(profile.CueId),
            sourceId,
            profile.CaptionKey,
            profile.VisualCueId,
            profile.Criticality));
    }

    private bool TryGetSource(AudioSourceId sourceId, out SourceEntry source)
    {
        if (sourceId.IsValid && _sources.TryGetValue(sourceId, out SourceEntry found))
        {
            source = found;
            return true;
        }

        source = null;
        return false;
    }

    private bool Reject(AudioSourceId sourceId = default)
    {
        _rejectedCommands++;
        _trace.Write(AudioTraceKind.CommandRejected, sourceId, succeeded: false);
        return false;
    }

    private void EnsureUsable()
    {
        EnsureThread();
        if (_shutdown)
            throw new ObjectDisposedException(nameof(AudioWorld));
    }

    private void EnsureThread()
    {
        if (System.Environment.CurrentManagedThreadId != _ownerThreadId)
            throw new InvalidOperationException("AudioWorld must be accessed from its owning thread.");
    }
}
