using System.Collections.Generic;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioVoiceBudget : Resource
{
    [Export(PropertyHint.Range, "1,512,1")]
    public int Total { get; set; } = 64;

    [Export(PropertyHint.Range, "0,256,1")]
    public int Sfx { get; set; } = 32;

    [Export(PropertyHint.Range, "0,256,1")]
    public int Ambience { get; set; } = 16;

    [Export(PropertyHint.Range, "0,256,1")]
    public int Dialogue { get; set; } = 8;

    [Export(PropertyHint.Range, "0,256,1")]
    public int Music { get; set; } = 4;

    [Export(PropertyHint.Range, "0,256,1")]
    public int Interface { get; set; } = 8;

    public int GetLimit(AudioCategory category) => category switch
    {
        AudioCategory.Sfx => Sfx,
        AudioCategory.Ambience => Ambience,
        AudioCategory.Dialogue => Dialogue,
        AudioCategory.Music => Music,
        AudioCategory.Interface => Interface,
        _ => 0,
    };

    public IReadOnlyList<string> ValidateBudget()
    {
        var errors = new List<string>();
        if (Total <= 0)
            errors.Add("Total must be greater than zero.");
        if (Sfx < 0 || Ambience < 0 || Dialogue < 0 || Music < 0 || Interface < 0)
            errors.Add("Category limits cannot be negative.");
        if (Sfx > Total || Ambience > Total || Dialogue > Total || Music > Total || Interface > Total)
            errors.Add("A category limit cannot exceed the total limit.");
        return errors;
    }
}

