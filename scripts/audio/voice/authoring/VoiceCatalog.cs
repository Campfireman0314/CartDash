using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace CartDash.Audio.Voice;

[GlobalClass]
public partial class VoiceCatalog : Resource
{
    [Export] public string DefaultPerformanceLocale { get; set; } = "zh-CN";
    [Export] public Array<VoiceLineDefinition> Lines { get; set; } = new();

    private readonly System.Collections.Generic.Dictionary<VoiceLineId, VoiceLineDefinition> _lines = new();
    private bool _indexed;

    public IReadOnlyList<string> ValidateCatalog()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(DefaultPerformanceLocale))
            errors.Add("DefaultPerformanceLocale is required.");

        var lineIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (VoiceLineDefinition line in Lines)
        {
            if (line == null)
            {
                errors.Add("Line entries cannot be null.");
                continue;
            }
            foreach (string error in line.ValidateDefinition())
                errors.Add($"Line '{line.LineId}': {error}");
            if (!string.IsNullOrWhiteSpace(line.LineId) && !lineIds.Add(line.LineId))
                errors.Add($"Line ID '{line.LineId}' is duplicated.");
            if (!line.TryGetPerformance(DefaultPerformanceLocale, DefaultPerformanceLocale, out _))
                errors.Add($"Line '{line.LineId}' has no performance for default locale '{DefaultPerformanceLocale}'.");
        }
        return errors;
    }

    public void RebuildIndex()
    {
        _lines.Clear();
        foreach (VoiceLineDefinition line in Lines)
        {
            if (line != null && !string.IsNullOrWhiteSpace(line.LineId))
                _lines.TryAdd(new VoiceLineId(line.LineId), line);
        }
        _indexed = true;
    }

    public bool TryGetLine(VoiceLineId lineId, out VoiceLineDefinition line)
    {
        EnsureIndex();
        return _lines.TryGetValue(lineId, out line);
    }

    private void EnsureIndex()
    {
        if (!_indexed)
            RebuildIndex();
    }
}
