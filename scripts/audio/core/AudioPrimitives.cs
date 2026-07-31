using System;
using Godot;

namespace CartDash.Audio;

public readonly record struct AudioCueId
{
    public AudioCueId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Audio cue IDs cannot be empty.", nameof(value));

        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public readonly record struct AudioParameterId
{
    public AudioParameterId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Audio parameter IDs cannot be empty.", nameof(value));

        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public readonly record struct AudioBankId
{
    public AudioBankId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Audio bank IDs cannot be empty.", nameof(value));

        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public readonly record struct AudioMixStateId
{
    public AudioMixStateId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Audio mix-state IDs cannot be empty.", nameof(value));

        Value = value.Trim();
    }

    public string Value { get; }
    public bool IsValid => !string.IsNullOrWhiteSpace(Value);
    public override string ToString() => Value ?? string.Empty;
}

public readonly record struct AudioSourceId(ulong Value)
{
    public bool IsValid => Value != 0;
    public override string ToString() => IsValid ? $"source:{Value}" : "source:invalid";
}

public readonly record struct AudioListenerId(ulong Value)
{
    public bool IsValid => Value != 0;
    public override string ToString() => IsValid ? $"listener:{Value}" : "listener:invalid";
}

public readonly record struct AudioHandle(int Slot, uint Generation)
{
    public static readonly AudioHandle Invalid = new(-1, 0);
    public bool IsValid => Slot >= 0 && Generation != 0;
}

public enum AudioPriority
{
    Background = 0,
    Normal = 1,
    Important = 2,
    Critical = 3,
}

public enum AudioCategory
{
    Sfx,
    Ambience,
    Dialogue,
    Music,
    Interface,
}

public enum AudioInformationCriticality
{
    Decorative,
    Supporting,
    Critical,
}

public enum AudioPlaybackState
{
    Invalid,
    Prepared,
    Playing,
    Stopped,
    Completed,
}

public enum AudioStopMode
{
    AllowFadeOut,
    Immediate,
}

public enum AudioSourceLifecycle
{
    Registered,
    Virtual,
    Realized,
}

public enum AudioBankState
{
    Unloaded,
    Loading,
    Loaded,
    Failed,
}

public enum AudioSpatialOwner
{
    AuthoredFmodEvent,
    RuntimeAdapter,
    ProjectWorld,
}

public enum AudioOcclusionOwner
{
    None,
    FmodGeometry,
    ProjectQueries,
}

[Flags]
public enum AudioSpatialFeature
{
    None = 0,
    Attributes3D = 1 << 0,
    DistanceAttenuation = 1 << 1,
    Doppler = 1 << 2,
    Directivity = 1 << 3,
    Obstruction = 1 << 4,
    Geometry = 1 << 5,
    MultipleListeners = 1 << 6,
    SpatializerDsp = 1 << 7,
}

public readonly record struct AudioSpatialAttributes(Transform3D Transform, Vector3 Velocity)
{
    public static AudioSpatialAttributes At(Transform3D transform) => new(transform, Vector3.Zero);
}

public readonly record struct AudioListenerState(Transform3D Transform, Vector3 Velocity);

public readonly record struct AudioSourceRegistration(
    AudioCueId CueId,
    bool IsSpatial,
    bool IsLooping,
    AudioPriority Priority,
    AudioCategory Category = AudioCategory.Sfx,
    AudioBankId BankId = default);

public readonly record struct AudioIntent(
    AudioCueId CueId,
    AudioSourceId SourceId,
    AudioSpatialAttributes Spatial,
    bool IsSpatial,
    AudioPriority Priority);

public readonly record struct AudioEventRequest(
    AudioCueId CueId,
    AudioSourceId SourceId,
    AudioSpatialAttributes Spatial,
    bool IsSpatial,
    bool IsLooping,
    AudioPriority Priority,
    AudioCategory Category = AudioCategory.Sfx,
    AudioBankId BankId = default);

public readonly record struct AudioRuntimeConfiguration(
    int SampleRate,
    int CommandQueueCapacity,
    bool Headless);

public readonly record struct AudioRuntimeCapabilities(
    bool IsSilent,
    bool SupportsHeadless,
    bool SupportsDeviceRecovery,
    AudioSpatialFeature SpatialFeatures);

public readonly record struct AudioRuntimeDiagnostics(
    int ActiveEvents,
    int PeakActiveEvents,
    int CreatedEvents,
    int StartedEvents,
    int StoppedEvents,
    int ReleasedEvents,
    int ParameterWrites,
    int SpatialWrites,
    int UpdateCount,
    int RejectedCommands,
    int LoadedBanks,
    int BankLoads,
    int BankUnloads,
    int MixWrites,
    int GainWrites,
    int VoiceEventsCreated,
    int PlaybackQueries,
    int RecoveryAttempts);

public readonly record struct AudioWorldDiagnostics(
    int RegisteredSources,
    int VirtualSources,
    int RealizedSources,
    bool HasListener,
    int RejectedCommands,
    int ActiveMixStates,
    int AcquiredBanks,
    AudioRuntimeDiagnostics Runtime);

public readonly record struct AudioAccessibilityCue(
    AudioCueId CueId,
    AudioSourceId SourceId,
    string CaptionKey,
    string VisualCueId,
    AudioInformationCriticality Criticality);

public enum AudioTraceKind
{
    SourceRegistered,
    SourceActivated,
    SourceVirtualized,
    SourceRealized,
    SourceStopped,
    SourceUnregistered,
    ParameterWritten,
    ListenerClaimed,
    ListenerRejected,
    BankAcquired,
    BankReleased,
    MixChanged,
    OneShotSubmitted,
    CommandRejected,
    RuntimeRecovered,
}

public readonly record struct AudioTraceRecord(
    ulong Sequence,
    AudioTraceKind Kind,
    AudioSourceId SourceId,
    AudioCueId CueId,
    float Value,
    bool Succeeded);
