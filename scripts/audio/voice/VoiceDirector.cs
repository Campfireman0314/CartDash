using System;
using System.Collections.Generic;

namespace CartDash.Audio.Voice;

public sealed class VoiceDirector
{
    private readonly record struct PendingVoice(
        VoiceLineRequest Request,
        VoiceLineDefinition Line,
        VoicePerformanceVariant Performance,
        AudioProfile Container);

    private sealed class ActiveVoice
    {
        public required PendingVoice Pending { get; init; }
        public required AudioHandle Handle { get; init; }
        public bool Started { get; set; }
        public bool Interrupted { get; set; }
        public bool ContainerBankAcquired { get; set; }
        public bool PerformanceBankAcquired { get; set; }
        public double ElapsedSeconds { get; set; }
        public int SubtitleSegmentIndex { get; set; } = -2;
    }

    private readonly AudioWorld _world;
    private readonly IVoiceRuntime _runtime;
    private readonly VoiceCatalog _catalog;
    private readonly VoiceDirectorSettings _settings;
    private readonly Dictionary<string, ActiveVoice> _activeByGroup = new(StringComparer.Ordinal);
    private readonly Dictionary<AudioHandle, ActiveVoice> _activeByHandle = new();
    private readonly Dictionary<VoiceLineId, double> _lastFinishedAt = new();
    private readonly List<PendingVoice> _queue = new();
    private readonly VoiceRuntimeNotification[] _notificationScratch = new VoiceRuntimeNotification[64];
    private readonly AudioHandle[] _lostHandleScratch;
    private double _clockSeconds;
    private int _startedVoices;
    private int _completedVoices;
    private int _interruptedVoices;
    private int _rejectedRequests;
    private int _ignoredNotifications;
    private bool _shutdown;

    public VoiceDirector(
        AudioWorld world,
        IVoiceRuntime runtime,
        VoiceCatalog catalog,
        VoiceDirectorSettings settings = null)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _settings = settings ?? new VoiceDirectorSettings();
        IReadOnlyList<string> errors = _settings.ValidateSettings();
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors), nameof(settings));
        _lostHandleScratch = new AudioHandle[_settings.MaximumConcurrentVoices];
    }

    public event Action<VoiceLineStarted> LineStarted;
    public event Action<VoiceSubtitleChanged> SubtitleChanged;
    public event Action<VoiceLineEnded> LineEnded;

    public bool RequestLine(in VoiceLineRequest request)
    {
        EnsureUsable();
        if (!request.LineId.IsValid
            || !request.ContainerCueId.IsValid
            || !_catalog.TryGetLine(request.LineId, out VoiceLineDefinition line))
            return Reject();

        string locale = string.IsNullOrWhiteSpace(request.PerformanceLocale)
            ? _catalog.DefaultPerformanceLocale
            : request.PerformanceLocale;
        if (!line.TryGetPerformance(locale, _catalog.DefaultPerformanceLocale, out VoicePerformanceVariant performance))
            return Reject();

        if (!_world.TryGetProfile(request.ContainerCueId, out AudioProfile container)
            || !container.IsVoiceContainer
            || container.ValidateProfile().Count > 0)
            return Reject();

        if (line.CooldownSeconds > 0.0f
            && _lastFinishedAt.TryGetValue(request.LineId, out double lastFinished)
            && _clockSeconds - lastFinished < line.CooldownSeconds)
            return Reject();

        var pending = new PendingVoice(request, line, performance, container);
        if (_activeByGroup.TryGetValue(line.ConcurrencyGroup, out ActiveVoice active))
        {
            switch (line.InterruptPolicy)
            {
                case VoiceInterruptPolicy.RejectWhileBusy:
                    return Reject();
                case VoiceInterruptPolicy.InterruptAny:
                    if (!CanEnqueue())
                        return Reject();
                    if (!Interrupt(active))
                        return Reject();
                    return Enqueue(pending, front: true);
                case VoiceInterruptPolicy.InterruptLowerPriority:
                    if (line.Priority > active.Pending.Line.Priority)
                    {
                        if (!CanEnqueue())
                            return Reject();
                        if (!Interrupt(active))
                            return Reject();
                        return Enqueue(pending, front: true);
                    }
                    return Enqueue(pending);
                default:
                    return Enqueue(pending);
            }
        }

        if (_activeByHandle.Count < _settings.MaximumConcurrentVoices)
            return Start(pending);
        return Enqueue(pending);
    }

    public bool StopGroup(string concurrencyGroup, AudioStopMode stopMode = AudioStopMode.AllowFadeOut)
    {
        EnsureUsable();
        if (string.IsNullOrWhiteSpace(concurrencyGroup)
            || !_activeByGroup.TryGetValue(concurrencyGroup, out ActiveVoice active))
            return false;

        active.Interrupted = true;
        if (_runtime.StopVoice(active.Handle, stopMode))
            return true;

        active.Interrupted = false;
        return false;
    }

    public bool SetGroupParameter(string concurrencyGroup, AudioParameterId parameterId, float normalizedValue)
    {
        EnsureUsable();
        if (string.IsNullOrWhiteSpace(concurrencyGroup)
            || !parameterId.IsValid
            || !float.IsFinite(normalizedValue)
            || !_activeByGroup.TryGetValue(concurrencyGroup, out ActiveVoice active))
            return false;

        return _runtime.SetVoiceParameter(
            active.Handle,
            parameterId,
            Math.Clamp(normalizedValue, 0.0f, 1.0f));
    }

    public void Tick(double deltaSeconds)
    {
        EnsureUsable();
        double safeDelta = Math.Max(0.0, deltaSeconds);
        _clockSeconds += safeDelta;
        DrainNotifications();
        ReconcileLostHandles();
        StartQueuedVoices();
        UpdateActiveVoices(safeDelta);
    }

    public VoiceDirectorDiagnostics GetDiagnostics() => new(
        _activeByHandle.Count,
        _queue.Count,
        _startedVoices,
        _completedVoices,
        _interruptedVoices,
        _rejectedRequests,
        _ignoredNotifications);

    public void Shutdown()
    {
        if (_shutdown)
            return;

        foreach (ActiveVoice active in _activeByHandle.Values)
        {
            _runtime.StopVoice(active.Handle, AudioStopMode.Immediate);
            ReleaseBanks(active);
            LineEnded?.Invoke(new VoiceLineEnded(
                new VoiceLineId(active.Pending.Line.LineId),
                new VoiceSpeakerId(active.Pending.Line.SpeakerId),
                VoiceEndReason.Shutdown));
        }
        _activeByHandle.Clear();
        _activeByGroup.Clear();
        _queue.Clear();
        _shutdown = true;
    }

    internal bool TryGetActiveHandle(string concurrencyGroup, out AudioHandle handle)
    {
        if (_activeByGroup.TryGetValue(concurrencyGroup, out ActiveVoice active))
        {
            handle = active.Handle;
            return true;
        }
        handle = AudioHandle.Invalid;
        return false;
    }

    private bool Start(in PendingVoice pending)
    {
        var containerBank = new AudioBankId(pending.Container.BankId);
        var performanceBank = new AudioBankId(pending.Performance.BankId);
        if (!_world.AcquireBank(containerBank))
            return Reject();

        bool performanceBankAcquired = false;
        if (performanceBank != containerBank)
        {
            if (!_world.AcquireBank(performanceBank))
            {
                _world.ReleaseBank(containerBank);
                return Reject();
            }
            performanceBankAcquired = true;
        }

        AudioSpatialAttributes spatial = pending.Request.Spatial;
        if (pending.Request.SourceId.IsValid
            && _world.TryGetSpatialAttributes(pending.Request.SourceId, out AudioSpatialAttributes attachedSpatial))
            spatial = attachedSpatial;

        var runtimeRequest = new VoiceRuntimeRequest(
            new VoiceLineId(pending.Line.LineId),
            new VoiceSpeakerId(pending.Line.SpeakerId),
            pending.Request.ContainerCueId,
            containerBank,
            performanceBank,
            pending.Performance.ProgrammerSoundKey,
            pending.Request.SourceId,
            spatial,
            pending.Container.IsSpatial,
            pending.Line.Priority,
            pending.Performance.ExpectedDurationSeconds);

        AudioHandle handle = _runtime.CreateVoice(runtimeRequest);
        if (!handle.IsValid || !_runtime.StartVoice(handle))
        {
            if (handle.IsValid)
                _runtime.StopVoice(handle, AudioStopMode.Immediate);
            if (performanceBankAcquired)
                _world.ReleaseBank(performanceBank);
            _world.ReleaseBank(containerBank);
            return Reject();
        }

        var active = new ActiveVoice
        {
            Pending = pending,
            Handle = handle,
            ContainerBankAcquired = true,
            PerformanceBankAcquired = performanceBankAcquired,
        };
        _activeByGroup.Add(pending.Line.ConcurrencyGroup, active);
        _activeByHandle.Add(handle, active);
        return true;
    }

    private bool Enqueue(in PendingVoice pending, bool front = false)
    {
        if (!CanEnqueue())
            return Reject();
        if (front)
            _queue.Insert(0, pending);
        else
            _queue.Add(pending);
        return true;
    }

    private bool CanEnqueue() => _queue.Count < _settings.MaximumQueuedVoices;

    private bool Interrupt(ActiveVoice active)
    {
        active.Interrupted = true;
        if (_runtime.StopVoice(active.Handle, AudioStopMode.AllowFadeOut))
            return true;

        active.Interrupted = false;
        return false;
    }

    private void DrainNotifications()
    {
        int count;
        do
        {
            count = _runtime.DrainVoiceNotifications(_notificationScratch);
            for (int index = 0; index < count; index++)
                HandleNotification(_notificationScratch[index]);
        }
        while (count == _notificationScratch.Length);
    }

    private void HandleNotification(in VoiceRuntimeNotification notification)
    {
        if (!_activeByHandle.TryGetValue(notification.Handle, out ActiveVoice active)
            || notification.LineId != new VoiceLineId(active.Pending.Line.LineId))
        {
            _ignoredNotifications++;
            return;
        }

        switch (notification.Kind)
        {
            case VoiceRuntimeNotificationKind.Started:
                active.Started = true;
                _startedVoices++;
                LineStarted?.Invoke(new VoiceLineStarted(
                    notification.LineId,
                    new VoiceSpeakerId(active.Pending.Line.SpeakerId),
                    active.Pending.Request.ContainerCueId,
                    active.Pending.Line.SubtitleKey,
                    active.Pending.Line.VisualCueId,
                    active.Pending.Line.Criticality));
                UpdateSubtitle(active, force: true);
                break;
            case VoiceRuntimeNotificationKind.Completed:
                Finish(active, VoiceEndReason.Completed);
                break;
            case VoiceRuntimeNotificationKind.Stopped:
                Finish(active, active.Interrupted ? VoiceEndReason.Interrupted : VoiceEndReason.Stopped);
                break;
            case VoiceRuntimeNotificationKind.Failed:
                Finish(active, VoiceEndReason.Failed);
                break;
        }
    }

    private void ReconcileLostHandles()
    {
        int lostCount = 0;
        foreach ((AudioHandle handle, ActiveVoice _) in _activeByHandle)
        {
            if (!_runtime.IsVoiceHandleValid(handle))
                _lostHandleScratch[lostCount++] = handle;
        }

        for (int index = 0; index < lostCount; index++)
        {
            AudioHandle handle = _lostHandleScratch[index];
            if (_activeByHandle.TryGetValue(handle, out ActiveVoice active))
                Finish(active, VoiceEndReason.Failed);
            _lostHandleScratch[index] = AudioHandle.Invalid;
        }
    }

    private void UpdateActiveVoices(double deltaSeconds)
    {
        foreach (ActiveVoice active in _activeByHandle.Values)
        {
            if (active.Pending.Container.IsSpatial
                && active.Pending.Request.SourceId.IsValid
                && _world.TryGetSpatialAttributes(active.Pending.Request.SourceId, out AudioSpatialAttributes spatial))
                _runtime.SetVoiceSpatialAttributes(active.Handle, spatial);

            if (!active.Started)
                continue;
            active.ElapsedSeconds += deltaSeconds;
            UpdateSubtitle(active, force: false);
        }
    }

    private void UpdateSubtitle(ActiveVoice active, bool force)
    {
        VoiceLineDefinition line = active.Pending.Line;
        if (line.SubtitleSegments.Count == 0)
        {
            if (!force || string.IsNullOrWhiteSpace(line.SubtitleKey))
                return;
            active.SubtitleSegmentIndex = -1;
            SubtitleChanged?.Invoke(new VoiceSubtitleChanged(
                new VoiceLineId(line.LineId),
                new VoiceSpeakerId(line.SpeakerId),
                line.SubtitleKey,
                -1));
            return;
        }

        int segmentIndex = -1;
        for (int index = 0; index < line.SubtitleSegments.Count; index++)
        {
            VoiceSubtitleSegment segment = line.SubtitleSegments[index];
            if (segment != null
                && active.ElapsedSeconds >= segment.StartSeconds
                && active.ElapsedSeconds < segment.EndSeconds)
            {
                segmentIndex = index;
                break;
            }
        }
        if (!force && segmentIndex == active.SubtitleSegmentIndex)
            return;

        active.SubtitleSegmentIndex = segmentIndex;
        string subtitleKey = segmentIndex >= 0 ? line.SubtitleSegments[segmentIndex].SubtitleKey : string.Empty;
        SubtitleChanged?.Invoke(new VoiceSubtitleChanged(
            new VoiceLineId(line.LineId),
            new VoiceSpeakerId(line.SpeakerId),
            subtitleKey,
            segmentIndex));
    }

    private void Finish(ActiveVoice active, VoiceEndReason reason)
    {
        _activeByHandle.Remove(active.Handle);
        _activeByGroup.Remove(active.Pending.Line.ConcurrencyGroup);
        ReleaseBanks(active);
        var lineId = new VoiceLineId(active.Pending.Line.LineId);
        _lastFinishedAt[lineId] = _clockSeconds;
        if (reason == VoiceEndReason.Completed)
            _completedVoices++;
        if (reason == VoiceEndReason.Interrupted)
            _interruptedVoices++;
        LineEnded?.Invoke(new VoiceLineEnded(
            lineId,
            new VoiceSpeakerId(active.Pending.Line.SpeakerId),
            reason));
    }

    private void ReleaseBanks(ActiveVoice active)
    {
        if (active.PerformanceBankAcquired)
            _world.ReleaseBank(new AudioBankId(active.Pending.Performance.BankId));
        if (active.ContainerBankAcquired)
            _world.ReleaseBank(new AudioBankId(active.Pending.Container.BankId));
        active.PerformanceBankAcquired = false;
        active.ContainerBankAcquired = false;
    }

    private void StartQueuedVoices()
    {
        if (_queue.Count == 0 || _activeByHandle.Count >= _settings.MaximumConcurrentVoices)
            return;

        for (int index = 0; index < _queue.Count && _activeByHandle.Count < _settings.MaximumConcurrentVoices;)
        {
            PendingVoice pending = _queue[index];
            if (_activeByGroup.ContainsKey(pending.Line.ConcurrencyGroup))
            {
                index++;
                continue;
            }
            _queue.RemoveAt(index);
            Start(pending);
        }
    }

    private bool Reject()
    {
        _rejectedRequests++;
        return false;
    }

    private void EnsureUsable()
    {
        if (_shutdown)
            throw new ObjectDisposedException(nameof(VoiceDirector));
    }
}
