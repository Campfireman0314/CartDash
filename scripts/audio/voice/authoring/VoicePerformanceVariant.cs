using System.Collections.Generic;
using Godot;

namespace CartDash.Audio.Voice;

[GlobalClass]
public partial class VoicePerformanceVariant : Resource
{
    [Export] public string LocaleCode { get; set; } = "zh-CN";
    [Export] public string ProgrammerSoundKey { get; set; } = string.Empty;
    [Export] public string BankId { get; set; } = string.Empty;

    [Export(PropertyHint.Range, "0.05,600.0,0.01,suffix:s")]
    public float ExpectedDurationSeconds { get; set; } = 1.0f;

    public IReadOnlyList<string> ValidateVariant()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(LocaleCode))
            errors.Add("LocaleCode is required.");
        if (string.IsNullOrWhiteSpace(ProgrammerSoundKey))
            errors.Add("ProgrammerSoundKey is required.");
        if (string.IsNullOrWhiteSpace(BankId))
            errors.Add("BankId is required.");
        if (!float.IsFinite(ExpectedDurationSeconds) || ExpectedDurationSeconds <= 0.0f)
            errors.Add("ExpectedDurationSeconds must be finite and greater than zero.");
        return errors;
    }
}

