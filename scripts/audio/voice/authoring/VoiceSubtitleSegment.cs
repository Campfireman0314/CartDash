using System.Collections.Generic;
using Godot;

namespace CartDash.Audio.Voice;

[GlobalClass]
public partial class VoiceSubtitleSegment : Resource
{
    [Export] public string SubtitleKey { get; set; } = string.Empty;

    [Export(PropertyHint.Range, "0.0,600.0,0.01,suffix:s")]
    public float StartSeconds { get; set; }

    [Export(PropertyHint.Range, "0.01,600.0,0.01,suffix:s")]
    public float EndSeconds { get; set; } = 1.0f;

    public IReadOnlyList<string> ValidateSegment()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(SubtitleKey))
            errors.Add("SubtitleKey is required.");
        if (!float.IsFinite(StartSeconds) || StartSeconds < 0.0f)
            errors.Add("StartSeconds must be finite and non-negative.");
        if (!float.IsFinite(EndSeconds) || EndSeconds <= StartSeconds)
            errors.Add("EndSeconds must be finite and greater than StartSeconds.");
        return errors;
    }
}

