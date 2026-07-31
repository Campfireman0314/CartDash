using System;
using CartDash.Audio.Voice;
using Godot;

namespace CartDash.Audio;

/// <summary>
/// Godot lifecycle owner for AudioWorld. It uses a silent backend until the FMOD
/// integration canary selects and installs one production runtime adapter.
/// </summary>
public partial class AudioService : Node
{
    public const string ServiceGroup = "cartdash_audio_service";

    private IAudioRuntime _runtime;

    [Export] public AudioCatalog Catalog { get; set; }
    [Export] public AudioVoiceBudget VoiceBudget { get; set; }
    [Export] public AudioSpatialPolicy SpatialPolicy { get; set; }
    [Export] public AudioMixSettings InitialMixSettings { get; set; }
    [Export] public VoiceCatalog VoiceCatalog { get; set; }
    [Export] public VoiceDirectorSettings VoiceSettings { get; set; }

    public AudioWorld World { get; private set; }
    public VoiceDirector Voices { get; private set; }
    public bool IsReady => World != null;

    public void InstallRuntime(IAudioRuntime runtime)
    {
        if (World != null)
            throw new InvalidOperationException("The audio runtime must be installed before AudioService enters the scene tree.");

        _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
    }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        AddToGroup(ServiceGroup);

        _runtime ??= new NullAudioRuntime();
        var configuration = new AudioRuntimeConfiguration(
            SampleRate: 48_000,
            CommandQueueCapacity: 2_048,
            Headless: DisplayServer.GetName() == "headless");

        if (!_runtime.Initialize(configuration))
        {
            SetProcess(false);
            GD.PushError("AUDIO_SERVICE_INIT_FAILED runtime=" + _runtime.GetType().Name);
            return;
        }

        IVoiceRuntime voiceRuntime = _runtime as IVoiceRuntime;
        if (VoiceCatalog != null && (Catalog == null || voiceRuntime == null))
        {
            SetProcess(false);
            GD.PushError(Catalog == null
                ? "AUDIO_VOICE_CATALOG_REQUIRES_AUDIO_CATALOG"
                : "AUDIO_VOICE_RUNTIME_UNAVAILABLE runtime=" + _runtime.GetType().Name);
            _runtime.Shutdown();
            return;
        }

        if (Catalog != null)
        {
            var catalogErrors = Catalog.ValidateCatalog();
            if (catalogErrors.Count > 0)
            {
                SetProcess(false);
                GD.PushError("AUDIO_CATALOG_INVALID " + string.Join(" ", catalogErrors));
                _runtime.Shutdown();
                return;
            }
            Catalog.RebuildIndex();
        }

        if (SpatialPolicy != null)
        {
            var policyErrors = SpatialPolicy.ValidatePolicy(_runtime.Capabilities);
            if (policyErrors.Count > 0)
            {
                SetProcess(false);
                GD.PushError("AUDIO_SPATIAL_POLICY_INVALID " + string.Join(" ", policyErrors));
                _runtime.Shutdown();
                return;
            }
        }

        if (VoiceCatalog != null)
        {
            var voiceErrors = VoiceCatalog.ValidateCatalog();
            if (voiceErrors.Count > 0)
            {
                SetProcess(false);
                GD.PushError("AUDIO_VOICE_CATALOG_INVALID " + string.Join(" ", voiceErrors));
                _runtime.Shutdown();
                return;
            }
            VoiceCatalog.RebuildIndex();
        }

        if (VoiceSettings != null)
        {
            var voiceSettingsErrors = VoiceSettings.ValidateSettings();
            if (voiceSettingsErrors.Count > 0)
            {
                SetProcess(false);
                GD.PushError("AUDIO_VOICE_SETTINGS_INVALID " + string.Join(" ", voiceSettingsErrors));
                _runtime.Shutdown();
                return;
            }
        }

        World = new AudioWorld(_runtime, Catalog, VoiceBudget);
        World.AccessibilityCueRaised += OnAccessibilityCueRaised;
        if (VoiceCatalog != null)
        {
            Voices = new VoiceDirector(World, voiceRuntime, VoiceCatalog, VoiceSettings);
            Voices.LineStarted += OnVoiceLineStarted;
            Voices.SubtitleChanged += OnVoiceSubtitleChanged;
            Voices.LineEnded += OnVoiceLineEnded;
        }
        if (InitialMixSettings != null && !InitialMixSettings.Apply(World))
        {
            GD.PushError("AUDIO_MIX_SETTINGS_INVALID " + string.Join(" ", InitialMixSettings.ValidateSettings()));
            DisconnectVoices();
            Voices?.Shutdown();
            Voices = null;
            World.AccessibilityCueRaised -= OnAccessibilityCueRaised;
            World.Shutdown();
            World = null;
            SetProcess(false);
            return;
        }
        GD.Print($"AUDIO_SERVICE_READY runtime={_runtime.GetType().Name} silent={_runtime.Capabilities.IsSilent}");
    }

    public override void _Process(double delta)
    {
        World?.Tick(delta);
        Voices?.Tick(delta);
    }

    public override void _ExitTree()
    {
        DisconnectVoices();
        Voices?.Shutdown();
        Voices = null;
        if (World != null)
            World.AccessibilityCueRaised -= OnAccessibilityCueRaised;
        World?.Shutdown();
        World = null;
    }

    public static AudioService Find(Node context)
    {
        return context?.GetTree()?.GetFirstNodeInGroup(ServiceGroup) as AudioService;
    }

    [Signal]
    public delegate void AccessibilityCueRaisedEventHandler(
        string cueId,
        ulong sourceId,
        string captionKey,
        string visualCueId,
        int criticality);

    private void OnAccessibilityCueRaised(AudioAccessibilityCue cue)
    {
        EmitSignal(
            SignalName.AccessibilityCueRaised,
            cue.CueId.Value,
            cue.SourceId.Value,
            cue.CaptionKey,
            cue.VisualCueId,
            (int)cue.Criticality);
    }

    [Signal]
    public delegate void VoiceLineStartedEventHandler(
        string lineId,
        string speakerId,
        string containerCueId,
        string subtitleKey,
        string visualCueId,
        int criticality);

    [Signal]
    public delegate void VoiceSubtitleChangedEventHandler(
        string lineId,
        string speakerId,
        string subtitleKey,
        int segmentIndex);

    [Signal]
    public delegate void VoiceLineEndedEventHandler(
        string lineId,
        string speakerId,
        int reason);

    private void OnVoiceLineStarted(VoiceLineStarted started)
    {
        EmitSignal(
            SignalName.VoiceLineStarted,
            started.LineId.Value,
            started.SpeakerId.Value,
            started.ContainerCueId.Value,
            started.SubtitleKey,
            started.VisualCueId,
            (int)started.Criticality);
    }

    private void OnVoiceSubtitleChanged(VoiceSubtitleChanged changed)
    {
        EmitSignal(
            SignalName.VoiceSubtitleChanged,
            changed.LineId.Value,
            changed.SpeakerId.Value,
            changed.SubtitleKey,
            changed.SegmentIndex);
    }

    private void OnVoiceLineEnded(VoiceLineEnded ended)
    {
        EmitSignal(
            SignalName.VoiceLineEnded,
            ended.LineId.Value,
            ended.SpeakerId.Value,
            (int)ended.Reason);
    }

    private void DisconnectVoices()
    {
        if (Voices == null)
            return;
        Voices.LineStarted -= OnVoiceLineStarted;
        Voices.SubtitleChanged -= OnVoiceSubtitleChanged;
        Voices.LineEnded -= OnVoiceLineEnded;
    }
}
