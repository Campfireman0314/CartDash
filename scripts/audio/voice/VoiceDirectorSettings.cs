using System.Collections.Generic;
using Godot;

namespace CartDash.Audio.Voice;

[GlobalClass]
public partial class VoiceDirectorSettings : Resource
{
    [Export(PropertyHint.Range, "1,16,1")]
    public int MaximumConcurrentVoices { get; set; } = 4;

    [Export(PropertyHint.Range, "1,256,1")]
    public int MaximumQueuedVoices { get; set; } = 32;

    public IReadOnlyList<string> ValidateSettings()
    {
        var errors = new List<string>();
        if (MaximumConcurrentVoices <= 0)
            errors.Add("MaximumConcurrentVoices must be greater than zero.");
        if (MaximumQueuedVoices <= 0)
            errors.Add("MaximumQueuedVoices must be greater than zero.");
        return errors;
    }
}
