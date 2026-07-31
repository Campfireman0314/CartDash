using System.Collections.Generic;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioMixSettings : Resource
{
    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Master { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Dialogue { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Sfx { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Ambience { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Music { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float Interface { get; set; } = 1.0f;

    public IReadOnlyList<string> ValidateSettings()
    {
        var errors = new List<string>();
        ValidateGain(nameof(Master), Master, errors);
        ValidateGain(nameof(Dialogue), Dialogue, errors);
        ValidateGain(nameof(Sfx), Sfx, errors);
        ValidateGain(nameof(Ambience), Ambience, errors);
        ValidateGain(nameof(Music), Music, errors);
        ValidateGain(nameof(Interface), Interface, errors);
        return errors;
    }

    public bool Apply(AudioWorld world)
    {
        if (world == null || ValidateSettings().Count > 0)
            return false;

        return world.SetMasterGain(Master)
            && world.SetCategoryGain(AudioCategory.Dialogue, Dialogue)
            && world.SetCategoryGain(AudioCategory.Sfx, Sfx)
            && world.SetCategoryGain(AudioCategory.Ambience, Ambience)
            && world.SetCategoryGain(AudioCategory.Music, Music)
            && world.SetCategoryGain(AudioCategory.Interface, Interface);
    }

    private static void ValidateGain(string name, float value, List<string> errors)
    {
        if (!float.IsFinite(value) || value is < 0.0f or > 1.0f)
            errors.Add($"{name} must be finite and between zero and one.");
    }
}
