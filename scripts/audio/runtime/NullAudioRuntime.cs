using System;
using System.Collections.Generic;
using CartDash.Audio.Voice;

namespace CartDash.Audio;

/// <summary>
/// Deterministic silent backend for headless tests and degraded startup.
/// It exercises handle and lifecycle behavior without initializing FMOD.
/// </summary>
public sealed class NullAudioRuntime : IAudioRuntime, IVoiceRuntime
{
    private sealed class EventSlot
    {
        public uint Generation;
        public bool InUse;
        public AudioPlaybackState PlaybackState;
    }

    private sealed class VoicePlayback
    {
        public required VoiceRuntimeRequest Request { get; init; }
        public bool Started { get; set; }
        public double ElapsedSeconds { get; set; }
    }

    private readonly List<EventSlot> _slots = new();
    private readonly Stack<int> _freeSlots = new();
    private readonly HashSet<AudioBankId> _loadedBanks = new();
    private readonly Dictionary<AudioMixStateId, float> _mixStates = new();
    private readonly float[] _categoryGains = new float[Enum.GetValues<AudioCategory>().Length];
    private readonly Dictionary<AudioHandle, VoicePlayback> _voicePlaybacks = new();
    private readonly List<AudioHandle> _completedVoices = new();
    private readonly VoiceNotificationBuffer _voiceNotifications = new(128);
    private uint _nextGeneration = 1;
    private AudioRuntimeDiagnostics _diagnostics;

    public AudioRuntimeCapabilities Capabilities => new(
        IsSilent: true,
        SupportsHeadless: true,
        SupportsDeviceRecovery: true,
        SpatialFeatures: AudioSpatialFeature.None);

    public bool IsInitialized { get; private set; }
    public bool Initialize(AudioRuntimeConfiguration configuration)
    {
        if (IsInitialized)
            return true;

        if (configuration.SampleRate <= 0 || configuration.CommandQueueCapacity <= 0)
            return false;

        Array.Fill(_categoryGains, 1.0f);
        IsInitialized = true;
        return true;
    }

    public void Update(double deltaSeconds)
    {
        if (!IsInitialized)
            return;

        _diagnostics = _diagnostics with { UpdateCount = _diagnostics.UpdateCount + 1 };

        _completedVoices.Clear();
        foreach ((AudioHandle handle, VoicePlayback playback) in _voicePlaybacks)
        {
            if (!playback.Started)
                continue;
            playback.ElapsedSeconds += Math.Max(0.0, deltaSeconds);
            if (playback.ElapsedSeconds >= playback.Request.ExpectedDurationSeconds)
                _completedVoices.Add(handle);
        }

        foreach (AudioHandle handle in _completedVoices)
        {
            if (!_voicePlaybacks.Remove(handle, out VoicePlayback playback))
                continue;
            Release(handle);
            _voiceNotifications.Write(new VoiceRuntimeNotification(
                handle,
                playback.Request.LineId,
                VoiceRuntimeNotificationKind.Completed));
        }
    }

    public void Shutdown()
    {
        if (!IsInitialized)
            return;

        for (int index = 0; index < _slots.Count; index++)
        {
            EventSlot slot = _slots[index];
            if (!slot.InUse)
                continue;

            slot.InUse = false;
            slot.PlaybackState = AudioPlaybackState.Invalid;
            slot.Generation = NextGeneration();
        }

        _freeSlots.Clear();
        for (int index = _slots.Count - 1; index >= 0; index--)
            _freeSlots.Push(index);

        _loadedBanks.Clear();
        _mixStates.Clear();
        _voicePlaybacks.Clear();
        _voiceNotifications.Clear();
        Array.Fill(_categoryGains, 1.0f);
        _diagnostics = _diagnostics with { ActiveEvents = 0, LoadedBanks = 0 };
        IsInitialized = false;
    }

    public AudioHandle CreateEvent(in AudioEventRequest request)
    {
        if (!IsInitialized || !request.CueId.IsValid)
            return RejectHandle();

        return AllocateEvent(isVoice: false);
    }

    private AudioHandle AllocateEvent(bool isVoice)
    {

        int index;
        EventSlot slot;
        if (_freeSlots.Count > 0)
        {
            index = _freeSlots.Pop();
            slot = _slots[index];
        }
        else
        {
            index = _slots.Count;
            slot = new EventSlot();
            _slots.Add(slot);
        }

        slot.Generation = NextGeneration();
        slot.InUse = true;
        slot.PlaybackState = AudioPlaybackState.Prepared;
        _diagnostics = _diagnostics with
        {
            ActiveEvents = _diagnostics.ActiveEvents + 1,
            PeakActiveEvents = Math.Max(_diagnostics.PeakActiveEvents, _diagnostics.ActiveEvents + 1),
            CreatedEvents = _diagnostics.CreatedEvents + 1,
            VoiceEventsCreated = _diagnostics.VoiceEventsCreated + (isVoice ? 1 : 0),
        };
        return new AudioHandle(index, slot.Generation);
    }

    public bool IsHandleValid(AudioHandle handle) => TryGetSlot(handle, out _);

    public bool Start(AudioHandle handle)
    {
        if (!TryGetSlot(handle, out EventSlot slot))
            return Reject();

        slot.PlaybackState = AudioPlaybackState.Playing;
        _diagnostics = _diagnostics with { StartedEvents = _diagnostics.StartedEvents + 1 };
        return true;
    }

    public bool Stop(AudioHandle handle, AudioStopMode mode)
    {
        if (!TryGetSlot(handle, out EventSlot slot))
            return Reject();

        slot.PlaybackState = AudioPlaybackState.Stopped;
        _diagnostics = _diagnostics with { StoppedEvents = _diagnostics.StoppedEvents + 1 };
        return true;
    }

    public bool Release(AudioHandle handle)
    {
        if (!TryGetSlot(handle, out EventSlot slot))
            return Reject();

        slot.InUse = false;
        slot.PlaybackState = AudioPlaybackState.Invalid;
        slot.Generation = NextGeneration();
        _freeSlots.Push(handle.Slot);
        _diagnostics = _diagnostics with
        {
            ActiveEvents = _diagnostics.ActiveEvents - 1,
            ReleasedEvents = _diagnostics.ReleasedEvents + 1,
        };
        return true;
    }

    public bool SetSpatialAttributes(AudioHandle handle, in AudioSpatialAttributes spatial)
    {
        if (!TryGetSlot(handle, out _))
            return Reject();

        _diagnostics = _diagnostics with { SpatialWrites = _diagnostics.SpatialWrites + 1 };
        return true;
    }

    public bool SetParameter(AudioHandle handle, AudioParameterId parameterId, float normalizedValue)
    {
        if (!parameterId.IsValid || !float.IsFinite(normalizedValue) || !TryGetSlot(handle, out _))
            return Reject();

        _diagnostics = _diagnostics with { ParameterWrites = _diagnostics.ParameterWrites + 1 };
        return true;
    }

    public bool SetListener(in AudioListenerState listener)
    {
        if (!IsInitialized)
            return Reject();

        return true;
    }

    public void ClearListener()
    {
    }

    public void SetPaused(bool paused)
    {
        if (!IsInitialized)
            Reject();
    }

    public bool LoadBank(AudioBankId bankId)
    {
        if (!IsInitialized || !bankId.IsValid)
            return Reject();

        if (_loadedBanks.Add(bankId))
        {
            _diagnostics = _diagnostics with
            {
                LoadedBanks = _loadedBanks.Count,
                BankLoads = _diagnostics.BankLoads + 1,
            };
        }
        return true;
    }

    public bool UnloadBank(AudioBankId bankId)
    {
        if (!IsInitialized || !bankId.IsValid || !_loadedBanks.Remove(bankId))
            return Reject();

        _diagnostics = _diagnostics with
        {
            LoadedBanks = _loadedBanks.Count,
            BankUnloads = _diagnostics.BankUnloads + 1,
        };
        return true;
    }

    public AudioBankState GetBankState(AudioBankId bankId)
    {
        return IsInitialized && bankId.IsValid && _loadedBanks.Contains(bankId)
            ? AudioBankState.Loaded
            : AudioBankState.Unloaded;
    }

    public bool SetMixState(AudioMixStateId mixStateId, float intensity)
    {
        if (!IsInitialized || !mixStateId.IsValid || !float.IsFinite(intensity))
            return Reject();

        _mixStates[mixStateId] = Math.Clamp(intensity, 0.0f, 1.0f);
        _diagnostics = _diagnostics with { MixWrites = _diagnostics.MixWrites + 1 };
        return true;
    }

    public bool ClearMixState(AudioMixStateId mixStateId)
    {
        if (!IsInitialized || !mixStateId.IsValid || !_mixStates.Remove(mixStateId))
            return Reject();

        _diagnostics = _diagnostics with { MixWrites = _diagnostics.MixWrites + 1 };
        return true;
    }

    public bool SetMasterGain(float normalizedGain)
    {
        if (!IsInitialized || !float.IsFinite(normalizedGain))
            return Reject();

        _diagnostics = _diagnostics with { GainWrites = _diagnostics.GainWrites + 1 };
        return true;
    }

    public bool SetCategoryGain(AudioCategory category, float normalizedGain)
    {
        int index = (int)category;
        if (!IsInitialized
            || index < 0
            || index >= _categoryGains.Length
            || !float.IsFinite(normalizedGain))
            return Reject();

        _categoryGains[index] = Math.Clamp(normalizedGain, 0.0f, 1.0f);
        _diagnostics = _diagnostics with { GainWrites = _diagnostics.GainWrites + 1 };
        return true;
    }

    public bool TryRecoverDevice()
    {
        if (!IsInitialized)
            return Reject();

        _diagnostics = _diagnostics with { RecoveryAttempts = _diagnostics.RecoveryAttempts + 1 };
        return true;
    }

    public AudioHandle CreateVoice(in VoiceRuntimeRequest request)
    {
        if (!IsInitialized
            || !request.LineId.IsValid
            || !request.SpeakerId.IsValid
            || !request.ContainerCueId.IsValid
            || string.IsNullOrWhiteSpace(request.ProgrammerSoundKey)
            || !float.IsFinite(request.ExpectedDurationSeconds)
            || request.ExpectedDurationSeconds <= 0.0f
            || GetBankState(request.ContainerBankId) != AudioBankState.Loaded
            || GetBankState(request.PerformanceBankId) != AudioBankState.Loaded)
            return RejectHandle();

        AudioHandle handle = AllocateEvent(isVoice: true);
        if (!handle.IsValid)
            return handle;

        _voicePlaybacks.Add(handle, new VoicePlayback { Request = request });
        return handle;
    }

    public bool StartVoice(AudioHandle handle)
    {
        if (!_voicePlaybacks.TryGetValue(handle, out VoicePlayback playback) || !Start(handle))
            return Reject();
        playback.Started = true;
        _voiceNotifications.Write(new VoiceRuntimeNotification(
            handle,
            playback.Request.LineId,
            VoiceRuntimeNotificationKind.Started));
        return true;
    }

    public bool StopVoice(AudioHandle handle, AudioStopMode stopMode)
    {
        if (!_voicePlaybacks.Remove(handle, out VoicePlayback playback))
            return Reject();

        bool stopped = Stop(handle, stopMode);
        bool released = Release(handle);
        _voiceNotifications.Write(new VoiceRuntimeNotification(
            handle,
            playback.Request.LineId,
            VoiceRuntimeNotificationKind.Stopped));
        return stopped && released;
    }

    public bool IsVoiceHandleValid(AudioHandle handle)
    {
        return _voicePlaybacks.ContainsKey(handle) && IsHandleValid(handle);
    }

    public bool SetVoiceSpatialAttributes(AudioHandle handle, in AudioSpatialAttributes spatial)
    {
        return _voicePlaybacks.ContainsKey(handle) && SetSpatialAttributes(handle, spatial);
    }

    public bool SetVoiceParameter(AudioHandle handle, AudioParameterId parameterId, float normalizedValue)
    {
        return _voicePlaybacks.ContainsKey(handle) && SetParameter(handle, parameterId, normalizedValue);
    }

    public int DrainVoiceNotifications(Span<VoiceRuntimeNotification> destination)
    {
        return _voiceNotifications.DrainTo(destination);
    }

    internal bool TryGetVoiceRequest(AudioHandle handle, out VoiceRuntimeRequest request)
    {
        if (_voicePlaybacks.TryGetValue(handle, out VoicePlayback playback))
        {
            request = playback.Request;
            return true;
        }
        request = default;
        return false;
    }

    internal bool InjectVoiceNotificationForTesting(in VoiceRuntimeNotification notification)
    {
        return _voiceNotifications.Write(notification);
    }

    public AudioRuntimeDiagnostics GetDiagnostics() => _diagnostics;

    private bool TryGetSlot(AudioHandle handle, out EventSlot slot)
    {
        if (IsInitialized && handle.IsValid && handle.Slot < _slots.Count)
        {
            EventSlot candidate = _slots[handle.Slot];
            if (candidate.InUse && candidate.Generation == handle.Generation)
            {
                slot = candidate;
                return true;
            }
        }

        slot = null;
        return false;
    }

    private bool Reject()
    {
        _diagnostics = _diagnostics with { RejectedCommands = _diagnostics.RejectedCommands + 1 };
        return false;
    }

    private AudioHandle RejectHandle()
    {
        Reject();
        return AudioHandle.Invalid;
    }

    private uint NextGeneration()
    {
        uint generation = _nextGeneration++;
        if (generation == 0)
            generation = _nextGeneration++;
        return generation;
    }
}
