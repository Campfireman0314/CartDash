namespace CartDash.Audio;

public interface IAudioRuntime
{
    AudioRuntimeCapabilities Capabilities { get; }
    bool IsInitialized { get; }

    bool Initialize(AudioRuntimeConfiguration configuration);
    void Update(double deltaSeconds);
    void Shutdown();

    AudioHandle CreateEvent(in AudioEventRequest request);
    bool IsHandleValid(AudioHandle handle);
    bool Start(AudioHandle handle);
    bool Stop(AudioHandle handle, AudioStopMode mode);
    bool Release(AudioHandle handle);
    bool SetSpatialAttributes(AudioHandle handle, in AudioSpatialAttributes spatial);
    bool SetParameter(AudioHandle handle, AudioParameterId parameterId, float normalizedValue);

    bool SetListener(in AudioListenerState listener);
    void ClearListener();
    void SetPaused(bool paused);
    bool LoadBank(AudioBankId bankId);
    bool UnloadBank(AudioBankId bankId);
    AudioBankState GetBankState(AudioBankId bankId);
    bool SetMixState(AudioMixStateId mixStateId, float intensity);
    bool ClearMixState(AudioMixStateId mixStateId);
    bool SetMasterGain(float normalizedGain);
    bool SetCategoryGain(AudioCategory category, float normalizedGain);
    bool TryRecoverDevice();

    AudioRuntimeDiagnostics GetDiagnostics();
}
