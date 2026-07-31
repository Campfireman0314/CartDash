using System;

namespace CartDash.Audio.Voice;

public readonly record struct VoiceLineId
{
    public VoiceLineId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Voice line IDs cannot be empty.", nameof(value));
        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public readonly record struct VoiceSpeakerId
{
    public VoiceSpeakerId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Voice speaker IDs cannot be empty.", nameof(value));
        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public enum VoiceInterruptPolicy
{
    Queue,
    InterruptLowerPriority,
    InterruptAny,
    RejectWhileBusy,
}

public enum VoiceRuntimeNotificationKind
{
    Started,
    Completed,
    Stopped,
    Failed,
}

public enum VoiceEndReason
{
    Completed,
    Interrupted,
    Stopped,
    Failed,
    Shutdown,
}

public readonly record struct VoiceLineRequest(
    VoiceLineId LineId,
    AudioCueId ContainerCueId,
    AudioSourceId SourceId,
    AudioSpatialAttributes Spatial,
    string PerformanceLocale = null);

public readonly record struct VoiceRuntimeRequest(
    VoiceLineId LineId,
    VoiceSpeakerId SpeakerId,
    AudioCueId ContainerCueId,
    AudioBankId ContainerBankId,
    AudioBankId PerformanceBankId,
    string ProgrammerSoundKey,
    AudioSourceId SourceId,
    AudioSpatialAttributes Spatial,
    bool IsSpatial,
    AudioPriority Priority,
    float ExpectedDurationSeconds);

public readonly record struct VoiceRuntimeNotification(
    AudioHandle Handle,
    VoiceLineId LineId,
    VoiceRuntimeNotificationKind Kind);

public readonly record struct VoiceLineStarted(
    VoiceLineId LineId,
    VoiceSpeakerId SpeakerId,
    AudioCueId ContainerCueId,
    string SubtitleKey,
    string VisualCueId,
    AudioInformationCriticality Criticality);

public readonly record struct VoiceSubtitleChanged(
    VoiceLineId LineId,
    VoiceSpeakerId SpeakerId,
    string SubtitleKey,
    int SegmentIndex);

public readonly record struct VoiceLineEnded(
    VoiceLineId LineId,
    VoiceSpeakerId SpeakerId,
    VoiceEndReason Reason);

public readonly record struct VoiceDirectorDiagnostics(
    int ActiveVoices,
    int QueuedVoices,
    int StartedVoices,
    int CompletedVoices,
    int InterruptedVoices,
    int RejectedRequests,
    int IgnoredNotifications);
