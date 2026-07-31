using System;
using System.Threading.Tasks;
using CartDash.Audio;
using CartDash.Audio.Voice;
using Godot;

namespace CartDash.Tests.Audio;

public partial class AudioScaffoldingTests : Node
{
    private int _assertions;

    public override async void _Ready()
    {
        try
        {
            RunLifecycleContract();
            RunAuthoringAndBudgetContract();
            RunDialogueDirectorContract();
            RunSpatialPolicyContract();
            RunSteadyStateAllocationContract();
            await RunComponentContract();
            GD.Print($"AUDIO_SCAFFOLD_TEST_PASS assertions={_assertions}");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError("AUDIO_SCAFFOLD_TEST_FAIL " + exception);
            GetTree().Quit(1);
        }
    }

    private void RunLifecycleContract()
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 256, Headless: true)), "null runtime initializes");

        var world = new AudioWorld(runtime);
        var registration = new AudioSourceRegistration(
            new AudioCueId("canary.cart_motion"),
            IsSpatial: true,
            IsLooping: true,
            AudioPriority.Important);

        AudioSourceId sourceId = world.RegisterSource(registration);
        Assert(sourceId.IsValid, "source identity is valid");
        Assert(world.SetSpatialAttributes(sourceId, AudioSpatialAttributes.At(new Transform3D(Basis.Identity, new Vector3(2, 0, 4)))), "source accepts spatial state while virtual");
        Assert(world.SetParameter(sourceId, new AudioParameterId("cart.speed"), 0.65f), "source accepts semantic parameter state");
        Assert(world.ActivateSource(sourceId), "source realizes");
        Assert(world.TryGetRuntimeHandle(sourceId, out AudioHandle firstHandle), "realized source owns a runtime handle");
        Assert(runtime.IsHandleValid(firstHandle), "first handle is valid");

        Assert(world.DeactivateSource(sourceId), "source deactivates");
        Assert(!runtime.IsHandleValid(firstHandle), "released handle becomes stale");
        Assert(!runtime.SetParameter(firstHandle, new AudioParameterId("cart.speed"), 0.2f), "stale handle command is rejected");

        Assert(world.ActivateSource(sourceId), "source can realize again");
        Assert(world.TryGetRuntimeHandle(sourceId, out AudioHandle secondHandle), "second realization owns a handle");
        Assert(secondHandle != firstHandle, "reused slot has a new generation");

        AudioListenerId listenerA = world.AllocateListenerId();
        AudioListenerId listenerB = world.AllocateListenerId();
        var listenerState = new AudioListenerState(Transform3D.Identity, Vector3.Zero);
        Assert(world.SetListener(listenerA, listenerState), "first listener claims ownership");
        Assert(!world.SetListener(listenerB, listenerState), "second listener cannot replace the owner");
        Assert(!world.ReleaseListener(listenerB), "non-owner cannot release listener");
        Assert(world.ReleaseListener(listenerA), "owner releases listener");
        Assert(world.SetListener(listenerB, listenerState), "new listener claims released ownership");

        var impact = new AudioIntent(
            new AudioCueId("canary.cart_impact"),
            sourceId,
            AudioSpatialAttributes.At(Transform3D.Identity),
            IsSpatial: true,
            AudioPriority.Critical);
        Assert(world.PlayOneShot(impact), "attached one-shot completes its submission lifecycle");

        world.Tick(1.0 / 60.0);
        AudioWorldDiagnostics diagnostics = world.GetDiagnostics();
        Assert(diagnostics.RegisteredSources == 1, "diagnostics count registered sources");
        Assert(diagnostics.RealizedSources == 1, "diagnostics count realized sources");
        Assert(diagnostics.VirtualSources == 0, "diagnostics count virtual sources");
        Assert(diagnostics.Runtime.ActiveEvents == 1, "one persistent runtime event remains active");
        Assert(diagnostics.Runtime.RejectedCommands == 1, "runtime reports the intentional stale-handle rejection");
        Assert(diagnostics.RejectedCommands == 2, "world reports listener ownership rejections");

        var trace = new AudioTraceRecord[32];
        int traceCount = world.CopyTrace(trace);
        Assert(traceCount > 0, "world exposes bounded trace evidence");
        Assert(trace[traceCount - 1].Sequence > trace[0].Sequence, "trace records are ordered");

        Assert(world.UnregisterSource(sourceId), "source unregisters");
        world.Shutdown();
        Assert(!runtime.IsInitialized, "world shutdown owns runtime shutdown");
    }

    private void RunAuthoringAndBudgetContract()
    {
        AudioProfile lowProfile = CreateProfile("street.low", AudioPriority.Background, AudioInformationCriticality.Supporting);
        AudioProfile highProfile = CreateProfile("enforcement.critical", AudioPriority.Critical, AudioInformationCriticality.Critical);
        var catalog = new AudioCatalog();
        catalog.Profiles.Add(lowProfile);
        catalog.Profiles.Add(highProfile);
        Assert(catalog.ValidateCatalog().Count == 0, "valid catalog passes authoring checks");
        catalog.RebuildIndex();
        Assert(catalog.TryGetProfile(new AudioCueId("street.low"), out _), "catalog resolves semantic cue IDs");

        AudioProfile invalidCritical = CreateProfile("invalid.critical", AudioPriority.Critical, AudioInformationCriticality.Critical);
        invalidCritical.CaptionKey = string.Empty;
        invalidCritical.VisualCueId = string.Empty;
        Assert(invalidCritical.ValidateProfile().Count >= 2, "critical cue requires caption and visual equivalents");

        var duplicateCatalog = new AudioCatalog();
        duplicateCatalog.Profiles.Add(lowProfile);
        duplicateCatalog.Profiles.Add(lowProfile);
        Assert(duplicateCatalog.ValidateCatalog().Count > 0, "catalog rejects duplicate cue IDs");

        var budget = new AudioVoiceBudget
        {
            Total = 1,
            Sfx = 1,
            Ambience = 1,
            Dialogue = 1,
            Music = 1,
            Interface = 1,
        };
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 128, Headless: true)), "budget runtime initializes");
        var world = new AudioWorld(runtime, catalog, budget, traceCapacity: 16);
        var bankId = new AudioBankId("canary.street");
        Assert(world.AcquireBank(bankId), "first bank lease loads bank");
        Assert(world.AcquireBank(bankId), "second bank lease increments reference count");
        Assert(runtime.GetDiagnostics().BankLoads == 1, "bank loads only once for multiple leases");

        AudioSourceId low = world.RegisterSource(new AudioCueId("street.low"));
        AudioSourceId high = world.RegisterSource(new AudioCueId("enforcement.critical"));
        AudioAccessibilityCue accessibilityCue = default;
        int accessibilityCount = 0;
        world.AccessibilityCueRaised += cue =>
        {
            accessibilityCue = cue;
            accessibilityCount++;
        };

        Assert(world.ActivateSource(low), "low-priority source activates");
        Assert(world.TryGetRuntimeHandle(low, out _), "low-priority source initially realizes");
        Assert(world.ActivateSource(high), "critical source activates");
        Assert(!world.TryGetRuntimeHandle(low, out _), "lower-priority source virtualizes under budget pressure");
        Assert(world.TryGetRuntimeHandle(high, out _), "critical source takes the available voice");
        Assert(accessibilityCount == 2, "activation routes authored accessibility metadata");
        Assert(accessibilityCue.CueId == new AudioCueId("enforcement.critical"), "latest accessibility cue identifies critical event");
        Assert(accessibilityCue.CaptionKey == "caption.enforcement.critical", "critical cue preserves caption key");
        Assert(accessibilityCue.VisualCueId == "visual.enforcement.direction", "critical cue preserves visual equivalent");
        Assert(runtime.GetDiagnostics().PeakActiveEvents <= 1, "voice cap is never exceeded during priority replacement");

        Assert(world.SetSourceAudibility(high, 0.0f), "critical source audibility can fall to zero");
        Assert(!world.TryGetRuntimeHandle(high, out _), "inaudible critical source virtualizes");
        Assert(world.TryGetRuntimeHandle(low, out _), "audible source realizes when voice is released");

        var translator = new CartAudioTranslator(new CartAudioTranslatorSettings
        {
            ReferenceSpeedMetersPerSecond = 12.0f,
            AttackSeconds = 0.1f,
            ReleaseSeconds = 0.2f,
            DeadBand = 0.001f,
        });
        Assert(translator.Apply(world, low, new CartAudioFactSample(0.0f, 0.2f, 0.8f, 0.3f)), "cart translator accepts grounded facts");
        world.Tick(0.1);
        Assert(translator.Apply(world, low, new CartAudioFactSample(12.0f, 0.8f, 0.4f, 0.9f)), "cart translator accepts changed facts");
        world.Tick(0.05);
        Assert(world.TryGetCurrentParameter(low, CartAudioTranslator.SpeedParameter, out float smoothedSpeed), "translated speed is observable");
        Assert(smoothedSpeed > 0.0f && smoothedSpeed < 1.0f, "speed parameter interpolates instead of jumping");

        var focusMix = new AudioMixStateId("mix.dialogue_focus");
        Assert(world.SetMixState(focusMix, 0.75f), "mix state enters with bounded intensity");
        var mixSettings = new AudioMixSettings
        {
            Master = 0.9f,
            Dialogue = 1.0f,
            Sfx = 0.8f,
            Ambience = 0.7f,
            Music = 0.6f,
            Interface = 0.85f,
        };
        Assert(mixSettings.ValidateSettings().Count == 0, "independent mix settings validate");
        Assert(mixSettings.Apply(world), "master and category gains apply through runtime boundary");
        Assert(runtime.GetDiagnostics().GainWrites == 6, "all required gain categories are written");
        Assert(world.TryRecoverRuntimeDevice(), "runtime recovery reapplies owned state");
        Assert(runtime.GetDiagnostics().GainWrites == 12, "runtime recovery reapplies master and category gains");
        Assert(world.ClearMixState(focusMix), "mix state clears explicitly");

        Assert(world.ReleaseBank(bankId), "first bank release retains shared bank");
        Assert(runtime.GetBankState(bankId) == AudioBankState.Loaded, "referenced bank remains loaded");
        Assert(world.ReleaseBank(bankId), "final bank release unloads bank");
        Assert(runtime.GetBankState(bankId) == AudioBankState.Unloaded, "unreferenced bank unloads");
        Assert(world.GetDiagnostics().VirtualSources == 2, "active sources remain logically virtual after bank unload");

        var shortTrace = new AudioTraceRecord[8];
        Assert(world.CopyTrace(shortTrace) == shortTrace.Length, "trace buffer returns its newest bounded window");
        for (int index = 1; index < shortTrace.Length; index++)
            Assert(shortTrace[index].Sequence > shortTrace[index - 1].Sequence, "rolled trace remains ordered");

        world.Shutdown();
    }

    private void RunSpatialPolicyContract()
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 64, Headless: true)), "spatial-policy runtime initializes");

        var unsupported = new AudioSpatialPolicy
        {
            DopplerOwner = AudioSpatialOwner.RuntimeAdapter,
            OcclusionOwner = AudioOcclusionOwner.FmodGeometry,
            UseFmodSpatializerDsp = true,
        };
        Assert(unsupported.ValidatePolicy(runtime.Capabilities).Count >= 3, "spatial policy rejects unsupported FMOD-native claims");

        var attributesOnly = new AudioSpatialPolicy
        {
            DistanceAttenuationOwner = AudioSpatialOwner.AuthoredFmodEvent,
            DopplerOwner = AudioSpatialOwner.AuthoredFmodEvent,
            OcclusionOwner = AudioOcclusionOwner.None,
            UseFmodSpatializerDsp = false,
            MaximumListeners = 1,
        };
        Assert(attributesOnly.ValidatePolicy(runtime.Capabilities).Count == 0, "attributes-only degraded policy remains valid");
        runtime.Shutdown();
    }

    private void RunDialogueDirectorContract()
    {
        AudioProfile spatialCue = CreateVoiceContainer("dialogue.container.spatial", "dialogue.containers", isSpatial: true);
        AudioProfile flatCue = CreateVoiceContainer("dialogue.container.flat", "dialogue.containers", isSpatial: false);
        var audioCatalog = new AudioCatalog();
        audioCatalog.Profiles.Add(spatialCue);
        audioCatalog.Profiles.Add(flatCue);
        audioCatalog.Profiles.Add(CreateProfile(
            "dialogue.not_a_container",
            AudioPriority.Normal,
            AudioInformationCriticality.Decorative));
        Assert(audioCatalog.ValidateCatalog().Count == 0, "dialogue container cues validate in the semantic audio catalog");
        audioCatalog.RebuildIndex();

        VoiceCatalog catalog = CreateDialogueCatalog();
        Assert(catalog.ValidateCatalog().Count == 0, "authored dialogue catalog validates");
        catalog.RebuildIndex();
        Assert(catalog.TryGetLine(new VoiceLineId("vendor.segmented"), out VoiceLineDefinition segmented), "dialogue catalog resolves a semantic line ID");
        Assert(segmented.TryGetPerformance("ja-JP", catalog.DefaultPerformanceLocale, out VoicePerformanceVariant japanese), "requested performance locale resolves");
        Assert(japanese.ProgrammerSoundKey == "voice/vendor_segmented_ja", "performance locale selects its authored programmer-sound key");
        Assert(segmented.TryGetPerformance("ru-RU", catalog.DefaultPerformanceLocale, out VoicePerformanceVariant fallback), "missing performance locale falls back to catalog default");
        Assert(fallback.LocaleCode == "zh-CN", "performance fallback remains independent from subtitle localization");

        VoiceCatalog invalidCatalog = CreateDialogueCatalog();
        invalidCatalog.Lines[0].Criticality = AudioInformationCriticality.Critical;
        invalidCatalog.Lines[0].VisualCueId = string.Empty;
        Assert(invalidCatalog.ValidateCatalog().Count > 0, "critical dialogue rejects missing visual-equivalent metadata");
        VoiceCatalog duplicateCatalog = CreateDialogueCatalog();
        duplicateCatalog.Lines.Add(duplicateCatalog.Lines[0]);
        Assert(duplicateCatalog.ValidateCatalog().Count > 0, "dialogue catalog rejects duplicate semantic line IDs");

        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 256, Headless: true)), "dialogue runtime initializes");
        var world = new AudioWorld(runtime, audioCatalog);
        AudioSourceId speakerSource = world.RegisterSource(new AudioSourceRegistration(
            new AudioCueId("speaker.anchor"),
            IsSpatial: true,
            IsLooping: false,
            AudioPriority.Important));
        var initialSpeakerSpatial = AudioSpatialAttributes.At(new Transform3D(Basis.Identity, new Vector3(2.0f, 0.0f, 3.0f)));
        Assert(world.SetSpatialAttributes(speakerSource, initialSpeakerSpatial), "dialogue speaker source accepts its initial transform");

        var director = new VoiceDirector(world, runtime, catalog, new VoiceDirectorSettings
        {
            MaximumConcurrentVoices = 2,
            MaximumQueuedVoices = 8,
        });
        int startedCount = 0;
        int subtitleCount = 0;
        int endedCount = 0;
        VoiceLineStarted lastStarted = default;
        VoiceSubtitleChanged lastSubtitle = default;
        VoiceLineEnded lastEnded = default;
        director.LineStarted += value =>
        {
            lastStarted = value;
            startedCount++;
        };
        director.SubtitleChanged += value =>
        {
            lastSubtitle = value;
            subtitleCount++;
        };
        director.LineEnded += value =>
        {
            lastEnded = value;
            endedCount++;
        };

        var segmentedRequest = new VoiceLineRequest(
            new VoiceLineId("vendor.segmented"),
            new AudioCueId("dialogue.container.spatial"),
            speakerSource,
            AudioSpatialAttributes.At(Transform3D.Identity));
        Assert(director.RequestLine(segmentedRequest), "dialogue request accepts the user-selected spatial container");
        Assert(director.TryGetActiveHandle("speaker.vendor", out AudioHandle segmentedHandle), "started request receives an internal runtime handle");
        Assert(runtime.TryGetVoiceRequest(segmentedHandle, out VoiceRuntimeRequest segmentedRuntimeRequest), "runtime records the programmer-sound request");
        Assert(segmentedRuntimeRequest.ContainerCueId == new AudioCueId("dialogue.container.spatial"), "runtime preserves the user-selected semantic container cue");
        Assert(segmentedRuntimeRequest.ProgrammerSoundKey == "voice/vendor_segmented_zh", "default zh-CN performance resolves without a fixed event path");
        Assert(segmentedRuntimeRequest.Spatial.Transform == initialSpeakerSpatial.Transform, "speaker attachment overrides stale request-time spatial data");
        Assert(world.GetDiagnostics().AcquiredBanks == 2, "dialogue acquires distinct container and performance bank leases");

        world.Tick(0.01);
        director.Tick(0.01);
        Assert(startedCount == 1, "runtime start notification reaches the main-thread dialogue director once");
        Assert(lastStarted.ContainerCueId == new AudioCueId("dialogue.container.spatial"), "line-start presentation exposes the selected authored container");
        Assert(lastStarted.VisualCueId == "visual.vendor.speaking", "line-start presentation preserves its visual equivalent");
        Assert(subtitleCount == 1 && lastSubtitle.SegmentIndex == 0, "first subtitle segment appears when playback starts");
        int spatialWritesBeforeMove = runtime.GetDiagnostics().SpatialWrites;
        var movedSpeakerSpatial = AudioSpatialAttributes.At(new Transform3D(Basis.Identity, new Vector3(5.0f, 0.0f, 8.0f)));
        Assert(world.SetSpatialAttributes(speakerSource, movedSpeakerSpatial), "speaker source can move during dialogue");
        director.Tick(0.30);
        Assert(runtime.GetDiagnostics().SpatialWrites > spatialWritesBeforeMove, "spatial dialogue follows the authoritative speaker source");
        Assert(subtitleCount == 2 && lastSubtitle.SegmentIndex == 1, "subtitle timing advances through authored segments");

        world.Tick(1.0);
        director.Tick(1.0);
        Assert(endedCount == 1 && lastEnded.Reason == VoiceEndReason.Completed, "natural runtime completion closes the dialogue line");
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "natural completion releases every dialogue bank lease");

        var flatContainerRequest = new VoiceLineRequest(
            new VoiceLineId("vendor.segmented"),
            new AudioCueId("dialogue.container.flat"),
            speakerSource,
            AudioSpatialAttributes.At(Transform3D.Identity),
            "ja-JP");
        Assert(director.RequestLine(flatContainerRequest), "the same line accepts a different user-selected container");
        Assert(director.TryGetActiveHandle("speaker.vendor", out AudioHandle flatHandle), "flat-container line starts");
        Assert(runtime.TryGetVoiceRequest(flatHandle, out VoiceRuntimeRequest flatRuntimeRequest), "flat-container request reaches runtime");
        Assert(flatRuntimeRequest.ContainerCueId == new AudioCueId("dialogue.container.flat") && !flatRuntimeRequest.IsSpatial, "selected container profile controls spatial mode");
        Assert(flatRuntimeRequest.ProgrammerSoundKey == "voice/vendor_segmented_ja", "container selection does not disturb locale resolution");
        int parameterWritesBefore = runtime.GetDiagnostics().ParameterWrites;
        Assert(director.SetGroupParameter("speaker.vendor", new AudioParameterId("dialogue.pressure"), 0.4f), "active voice container parameters remain controllable");
        Assert(runtime.GetDiagnostics().ParameterWrites == parameterWritesBefore + 1, "voice parameter reaches the runtime once");
        Assert(!director.RequestLine(new VoiceLineRequest(
            new VoiceLineId("vendor.segmented"),
            new AudioCueId("dialogue.container.missing"),
            speakerSource,
            AudioSpatialAttributes.At(Transform3D.Identity))), "unregistered container cues are rejected");
        Assert(!director.RequestLine(new VoiceLineRequest(
            new VoiceLineId("vendor.segmented"),
            new AudioCueId("dialogue.not_a_container"),
            speakerSource,
            AudioSpatialAttributes.At(Transform3D.Identity))), "ordinary audio cues cannot masquerade as voice containers");
        Assert(!director.RequestLine(new VoiceLineRequest(
            new VoiceLineId("vendor.segmented"),
            default,
            speakerSource,
            AudioSpatialAttributes.At(Transform3D.Identity))), "an omitted or empty container selection is rejected");

        Assert(director.StopGroup("speaker.vendor", AudioStopMode.Immediate), "active dialogue group stops explicitly");
        director.Tick(0.0);
        Assert(lastEnded.Reason == VoiceEndReason.Interrupted, "explicit group stop reports interruption");
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "interruption releases dialogue bank leases");

        Assert(director.RequestLine(CreateDialogueRequest("vendor.queued")), "overflow recovery fixture starts a short voice");
        director.Tick(0.0);
        Assert(director.TryGetActiveHandle("speaker.shared", out _), "overflow recovery fixture becomes active before saturation");
        int ignoredBefore = director.GetDiagnostics().IgnoredNotifications;
        var staleNotification = new VoiceRuntimeNotification(
            segmentedHandle,
            new VoiceLineId("vendor.segmented"),
            VoiceRuntimeNotificationKind.Completed);
        for (int index = 0; index < 128; index++)
            Assert(runtime.InjectVoiceNotificationForTesting(staleNotification), "bounded callback buffer accepts in-capacity notifications");
        Assert(!runtime.InjectVoiceNotificationForTesting(staleNotification), "bounded callback buffer rejects overflow instead of allocating");
        world.Tick(0.2);
        director.Tick(0.2);
        Assert(director.GetDiagnostics().IgnoredNotifications == ignoredBefore + 128, "stale callback notifications are drained and ignored safely");
        Assert(lastEnded.Reason == VoiceEndReason.Failed, "lost terminal notifications reconcile through invalid runtime handles");
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "overflow reconciliation releases every voice bank lease");
        Assert(runtime.GetDiagnostics().VoiceEventsCreated >= 2, "runtime diagnostics distinguish programmer-sound voice instances");

        director.Shutdown();
        world.Shutdown();

        RunDialogueConcurrencyContract(audioCatalog, catalog);
        RunDialogueQueueCapacityContract(audioCatalog, catalog);
        RunDialogueShutdownContract(audioCatalog, catalog);
    }

    private void RunDialogueConcurrencyContract(AudioCatalog audioCatalog, VoiceCatalog catalog)
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 256, Headless: true)), "dialogue concurrency runtime initializes");
        var world = new AudioWorld(runtime, audioCatalog);
        var director = new VoiceDirector(world, runtime, catalog, new VoiceDirectorSettings
        {
            MaximumConcurrentVoices = 1,
            MaximumQueuedVoices = 8,
        });
        int interruptedCount = 0;
        director.LineEnded += ended =>
        {
            if (ended.Reason == VoiceEndReason.Interrupted)
                interruptedCount++;
        };

        Assert(director.RequestLine(CreateDialogueRequest("vendor.slow")), "first group line starts");
        Assert(director.RequestLine(CreateDialogueRequest("vendor.queued")), "same-group queue policy accepts a pending line");
        Assert(director.GetDiagnostics().QueuedVoices == 1, "queue retains the second line while its group is occupied");
        Assert(director.RequestLine(CreateDialogueRequest("vendor.interrupt_high")), "higher-priority line interrupts a lower-priority group member");
        director.Tick(0.0);
        Assert(interruptedCount == 1, "lower-priority interruption closes the displaced line once");
        Assert(director.TryGetActiveHandle("speaker.shared", out AudioHandle highHandle), "higher-priority replacement becomes active");
        Assert(runtime.TryGetVoiceRequest(highHandle, out VoiceRuntimeRequest highRequest) && highRequest.LineId == new VoiceLineId("vendor.interrupt_high"), "front-queued interruption starts before ordinary queued work");

        Assert(director.RequestLine(CreateDialogueRequest("vendor.interrupt_any")), "interrupt-any policy displaces the active group member");
        director.Tick(0.0);
        Assert(interruptedCount == 2, "interrupt-any reports the second displaced line");
        Assert(!director.RequestLine(CreateDialogueRequest("vendor.reject_busy")), "reject-while-busy refuses a conflicting line");

        world.Tick(0.2);
        director.Tick(0.2);
        Assert(director.TryGetActiveHandle("speaker.shared", out AudioHandle queuedHandle), "ordinary queued line starts after interrupt-any completes");
        Assert(runtime.TryGetVoiceRequest(queuedHandle, out VoiceRuntimeRequest queuedRequest) && queuedRequest.LineId == new VoiceLineId("vendor.queued"), "same-group queue preserves request order after priority replacements");
        world.Tick(0.2);
        director.Tick(0.2);
        Assert(director.GetDiagnostics().ActiveVoices == 0 && director.GetDiagnostics().QueuedVoices == 0, "concurrency queue drains completely");
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "queue and interruption paths balance bank leases");
        director.Shutdown();
        world.Shutdown();
    }

    private void RunDialogueShutdownContract(AudioCatalog audioCatalog, VoiceCatalog catalog)
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 64, Headless: true)), "dialogue shutdown runtime initializes");
        var world = new AudioWorld(runtime, audioCatalog);
        var director = new VoiceDirector(world, runtime, catalog);
        VoiceEndReason endReason = default;
        director.LineEnded += ended => endReason = ended.Reason;
        Assert(director.RequestLine(CreateDialogueRequest("vendor.slow")), "shutdown fixture starts an active line");
        Assert(world.GetDiagnostics().AcquiredBanks == 2, "shutdown fixture owns both bank leases");
        director.Shutdown();
        Assert(endReason == VoiceEndReason.Shutdown, "director shutdown reports a presentation-only shutdown reason");
        Assert(director.GetDiagnostics().ActiveVoices == 0 && director.GetDiagnostics().QueuedVoices == 0, "director shutdown clears active and queued state");
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "director shutdown releases every bank lease before world shutdown");
        world.Shutdown();
    }

    private void RunDialogueQueueCapacityContract(AudioCatalog audioCatalog, VoiceCatalog catalog)
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 64, Headless: true)), "queue-capacity runtime initializes");
        var world = new AudioWorld(runtime, audioCatalog);
        var director = new VoiceDirector(world, runtime, catalog, new VoiceDirectorSettings
        {
            MaximumConcurrentVoices = 1,
            MaximumQueuedVoices = 1,
        });
        Assert(director.RequestLine(CreateDialogueRequest("vendor.slow")), "queue-capacity fixture starts its active line");
        Assert(director.RequestLine(CreateDialogueRequest("vendor.queued")), "queue-capacity fixture fills its bounded queue");
        Assert(!director.RequestLine(CreateDialogueRequest("vendor.interrupt_any")), "full queue rejects an interrupt before displacing active dialogue");
        Assert(director.TryGetActiveHandle("speaker.shared", out AudioHandle activeHandle), "rejected interrupt preserves the active group member");
        Assert(runtime.TryGetVoiceRequest(activeHandle, out VoiceRuntimeRequest activeRequest)
            && activeRequest.LineId == new VoiceLineId("vendor.slow"), "rejected interrupt leaves the original runtime voice intact");
        director.Shutdown();
        Assert(world.GetDiagnostics().AcquiredBanks == 0, "queue-capacity shutdown balances bank leases");
        world.Shutdown();
    }

    private void RunSteadyStateAllocationContract()
    {
        var runtime = new NullAudioRuntime();
        Assert(runtime.Initialize(new AudioRuntimeConfiguration(48_000, 64, Headless: true)), "allocation runtime initializes");
        var world = new AudioWorld(runtime, traceCapacity: 32);
        AudioSourceId source = world.RegisterSource(new AudioSourceRegistration(
            new AudioCueId("allocation.loop"),
            IsSpatial: true,
            IsLooping: true,
            AudioPriority.Normal));
        Assert(world.ActivateSource(source), "allocation source realizes");
        Assert(world.SetParameterTarget(source, new AudioParameterId("allocation.value"), 1.0f, 0.1f, 0.2f, 0.001f), "allocation parameter track initializes");

        for (int index = 0; index < 256; index++)
            world.Tick(1.0 / 60.0);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int index = 0; index < 5_000; index++)
            world.Tick(1.0 / 60.0);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert(allocated == 0, $"steady-state audio tick allocates zero managed bytes (observed {allocated})");
        world.Shutdown();
    }

    private async Task RunComponentContract()
    {
        var service = new AudioService
        {
            Name = "AudioServiceUnderTest",
            Catalog = CreateDialogueAudioCatalog(),
            VoiceCatalog = CreateDialogueCatalog(),
            VoiceSettings = new VoiceDirectorSettings
            {
                MaximumConcurrentVoices = 2,
                MaximumQueuedVoices = 8,
            },
        };
        AddChild(service);
        Assert(service.IsReady, "service creates a world with degraded runtime");
        Assert(service.Voices != null, "service creates the authored dialogue director when a catalog is assigned");
        Assert(service.World.RuntimeCapabilities.IsSilent, "default service runtime is explicitly silent");
        Assert(AudioService.Find(this) == service, "service is discoverable without an autoload");

        int dialogueStarted = 0;
        service.Voices.LineStarted += _ => dialogueStarted++;
        Assert(service.Voices.RequestLine(CreateDialogueRequest("vendor.queued")), "service dialogue facade accepts semantic line requests");

        AudioProfile profile = CreateProfile("component.cart", AudioPriority.Normal, AudioInformationCriticality.Supporting);
        var emitter = new AudioEmitter3D
        {
            Name = "EmitterUnderTest",
            Profile = profile,
            AutoActivate = true,
            AutoAcquireBank = true,
        };
        AddChild(emitter);

        var listener = new AudioListenerBridge3D { Name = "ListenerUnderTest" };
        AddChild(listener);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Assert(dialogueStarted == 1, "service ticks dialogue notifications after the shared audio world");
        Assert(emitter.IsRegistered, "emitter component registers through discovered service");
        Assert(service.World.GetDiagnostics().RealizedSources == 1, "emitter component realizes its source");
        Assert(service.World.GetDiagnostics().HasListener, "listener bridge claims authoritative listener");

        emitter.GlobalPosition = new Vector3(1.0f, 0.0f, 0.0f);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Assert(emitter.SetParameter("cart.load", 0.5f), "emitter exposes semantic normalized parameters");
        Assert(emitter.SetActive(false), "emitter can deactivate without unregistering");

        listener.Free();
        emitter.Free();
        Assert(service.World.GetDiagnostics().RegisteredSources == 0, "component teardown unregisters source");
        Assert(service.World.GetDiagnostics().AcquiredBanks == 0, "component teardown releases bank lease");
        service.Free();
    }

    private static AudioProfile CreateProfile(
        string cueId,
        AudioPriority priority,
        AudioInformationCriticality criticality)
    {
        return new AudioProfile
        {
            CueId = cueId,
            BankId = "canary.street",
            IsSpatial = true,
            IsLooping = true,
            Priority = priority,
            Category = AudioCategory.Sfx,
            Criticality = criticality,
            CaptionKey = criticality == AudioInformationCriticality.Critical
                ? "caption.enforcement.critical"
                : $"caption.{cueId}",
            VisualCueId = criticality == AudioInformationCriticality.Critical
                ? "visual.enforcement.direction"
                : $"visual.{cueId}",
            UpdateIntervalSeconds = 0.016f,
        };
    }

    private static AudioProfile CreateVoiceContainer(string cueId, string bankId, bool isSpatial)
    {
        return new AudioProfile
        {
            CueId = cueId,
            BankId = bankId,
            IsSpatial = isSpatial,
            IsLooping = false,
            IsVoiceContainer = true,
            Priority = AudioPriority.Important,
            Category = AudioCategory.Dialogue,
            Criticality = AudioInformationCriticality.Decorative,
            UpdateIntervalSeconds = 0.016f,
        };
    }

    private static VoiceCatalog CreateDialogueCatalog()
    {
        var catalog = new VoiceCatalog { DefaultPerformanceLocale = "zh-CN" };
        VoiceLineDefinition segmented = CreateDialogueLine(
            "vendor.segmented",
            "speaker.vendor",
            VoiceInterruptPolicy.Queue,
            AudioPriority.Important,
            durationSeconds: 0.8f);
        segmented.Performances.Add(new VoicePerformanceVariant
        {
            LocaleCode = "ja-JP",
            ProgrammerSoundKey = "voice/vendor_segmented_ja",
            BankId = "dialogue.ja-jp",
            ExpectedDurationSeconds = 0.8f,
        });
        segmented.SubtitleKey = string.Empty;
        segmented.SubtitleSegments.Add(new VoiceSubtitleSegment
        {
            SubtitleKey = "subtitle.vendor.segmented.01",
            StartSeconds = 0.0f,
            EndSeconds = 0.25f,
        });
        segmented.SubtitleSegments.Add(new VoiceSubtitleSegment
        {
            SubtitleKey = "subtitle.vendor.segmented.02",
            StartSeconds = 0.25f,
            EndSeconds = 0.8f,
        });
        catalog.Lines.Add(segmented);

        catalog.Lines.Add(CreateDialogueLine("vendor.slow", "speaker.shared", VoiceInterruptPolicy.Queue, AudioPriority.Normal, 10.0f));
        catalog.Lines.Add(CreateDialogueLine("vendor.queued", "speaker.shared", VoiceInterruptPolicy.Queue, AudioPriority.Normal, 0.1f));
        catalog.Lines.Add(CreateDialogueLine("vendor.interrupt_high", "speaker.shared", VoiceInterruptPolicy.InterruptLowerPriority, AudioPriority.Critical, 10.0f));
        catalog.Lines.Add(CreateDialogueLine("vendor.interrupt_any", "speaker.shared", VoiceInterruptPolicy.InterruptAny, AudioPriority.Normal, 0.1f));
        catalog.Lines.Add(CreateDialogueLine("vendor.reject_busy", "speaker.shared", VoiceInterruptPolicy.RejectWhileBusy, AudioPriority.Critical, 0.1f));
        return catalog;
    }

    private static VoiceLineDefinition CreateDialogueLine(
        string lineId,
        string concurrencyGroup,
        VoiceInterruptPolicy interruptPolicy,
        AudioPriority priority,
        float durationSeconds)
    {
        var line = new VoiceLineDefinition
        {
            LineId = lineId,
            SpeakerId = "vendor",
            ConcurrencyGroup = concurrencyGroup,
            SubtitleKey = $"subtitle.{lineId}",
            VisualCueId = "visual.vendor.speaking",
            Criticality = AudioInformationCriticality.Supporting,
            Priority = priority,
            InterruptPolicy = interruptPolicy,
        };
        line.Performances.Add(new VoicePerformanceVariant
        {
            LocaleCode = "zh-CN",
            ProgrammerSoundKey = $"voice/{lineId.Replace('.', '_')}_zh",
            BankId = "dialogue.zh-cn",
            ExpectedDurationSeconds = durationSeconds,
        });
        return line;
    }

    private static VoiceLineRequest CreateDialogueRequest(string lineId)
    {
        return new VoiceLineRequest(
            new VoiceLineId(lineId),
            new AudioCueId("dialogue.container.spatial"),
            default,
            AudioSpatialAttributes.At(Transform3D.Identity));
    }

    private static AudioCatalog CreateDialogueAudioCatalog()
    {
        var catalog = new AudioCatalog();
        catalog.Profiles.Add(CreateVoiceContainer("dialogue.container.spatial", "dialogue.containers", isSpatial: true));
        catalog.Profiles.Add(CreateVoiceContainer("dialogue.container.flat", "dialogue.containers", isSpatial: false));
        catalog.Profiles.Add(CreateProfile("component.cart", AudioPriority.Normal, AudioInformationCriticality.Supporting));
        return catalog;
    }

    private void Assert(bool condition, string message)
    {
        _assertions++;
        if (!condition)
            throw new InvalidOperationException($"Assertion {_assertions} failed: {message}");
    }
}
