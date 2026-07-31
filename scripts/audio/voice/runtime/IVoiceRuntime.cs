using System;

namespace CartDash.Audio.Voice;

public interface IVoiceRuntime
{
    AudioHandle CreateVoice(in VoiceRuntimeRequest request);
    bool StartVoice(AudioHandle handle);
    bool StopVoice(AudioHandle handle, AudioStopMode stopMode);
    bool IsVoiceHandleValid(AudioHandle handle);
    bool SetVoiceSpatialAttributes(AudioHandle handle, in AudioSpatialAttributes spatial);
    bool SetVoiceParameter(AudioHandle handle, AudioParameterId parameterId, float normalizedValue);
    int DrainVoiceNotifications(Span<VoiceRuntimeNotification> destination);
}
