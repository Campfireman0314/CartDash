using System.Collections.Generic;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioParameterProfile : Resource
{
    [Export] public string ParameterId { get; set; } = string.Empty;

    [Export(PropertyHint.Range, "0.0,10.0,0.001,suffix:s")]
    public float AttackSeconds { get; set; } = 0.08f;

    [Export(PropertyHint.Range, "0.0,10.0,0.001,suffix:s")]
    public float ReleaseSeconds { get; set; } = 0.18f;

    [Export(PropertyHint.Range, "0.0,0.25,0.0001")]
    public float DeadBand { get; set; } = 0.005f;

    public IReadOnlyList<string> ValidateParameter()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(ParameterId))
            errors.Add("ParameterId is required.");
        if (!float.IsFinite(AttackSeconds) || AttackSeconds < 0.0f)
            errors.Add("AttackSeconds must be finite and non-negative.");
        if (!float.IsFinite(ReleaseSeconds) || ReleaseSeconds < 0.0f)
            errors.Add("ReleaseSeconds must be finite and non-negative.");
        if (!float.IsFinite(DeadBand) || DeadBand is < 0.0f or > 0.25f)
            errors.Add("DeadBand must be finite and between zero and 0.25.");
        return errors;
    }
}

