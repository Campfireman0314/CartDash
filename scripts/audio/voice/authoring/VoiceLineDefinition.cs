using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace CartDash.Audio.Voice;

[GlobalClass]
public partial class VoiceLineDefinition : Resource
{
    [Export] public string LineId { get; set; } = string.Empty;
    [Export] public string SpeakerId { get; set; } = string.Empty;
    [Export] public string ConcurrencyGroup { get; set; } = "dialogue";
    [Export] public string SubtitleKey { get; set; } = string.Empty;
    [Export] public string VisualCueId { get; set; } = string.Empty;
    [Export] public AudioInformationCriticality Criticality { get; set; } = AudioInformationCriticality.Supporting;
    [Export] public AudioPriority Priority { get; set; } = AudioPriority.Important;
    [Export] public VoiceInterruptPolicy InterruptPolicy { get; set; } = VoiceInterruptPolicy.Queue;

    [Export(PropertyHint.Range, "0.0,60.0,0.01,suffix:s")]
    public float CooldownSeconds { get; set; }

    [Export] public Array<VoicePerformanceVariant> Performances { get; set; } = new();
    [Export] public Array<VoiceSubtitleSegment> SubtitleSegments { get; set; } = new();

    public IReadOnlyList<string> ValidateDefinition()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(LineId))
            errors.Add("LineId is required.");
        if (string.IsNullOrWhiteSpace(SpeakerId))
            errors.Add("SpeakerId is required.");
        if (string.IsNullOrWhiteSpace(ConcurrencyGroup))
            errors.Add("ConcurrencyGroup is required.");
        if (string.IsNullOrWhiteSpace(SubtitleKey) && SubtitleSegments.Count == 0)
            errors.Add("SubtitleKey or at least one subtitle segment is required.");
        if (Criticality == AudioInformationCriticality.Critical && string.IsNullOrWhiteSpace(VisualCueId))
            errors.Add("Critical spoken lines require a VisualCueId.");
        if (!float.IsFinite(CooldownSeconds) || CooldownSeconds < 0.0f)
            errors.Add("CooldownSeconds must be finite and non-negative.");
        if (Performances.Count == 0)
            errors.Add("At least one performance variant is required.");

        var locales = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (VoicePerformanceVariant performance in Performances)
        {
            if (performance == null)
            {
                errors.Add("Performance entries cannot be null.");
                continue;
            }
            foreach (string error in performance.ValidateVariant())
                errors.Add($"Performance '{performance.LocaleCode}': {error}");
            if (!string.IsNullOrWhiteSpace(performance.LocaleCode) && !locales.Add(performance.LocaleCode))
                errors.Add($"Performance locale '{performance.LocaleCode}' is duplicated.");
        }

        float previousStart = -1.0f;
        foreach (VoiceSubtitleSegment segment in SubtitleSegments)
        {
            if (segment == null)
            {
                errors.Add("Subtitle segment entries cannot be null.");
                continue;
            }
            foreach (string error in segment.ValidateSegment())
                errors.Add($"Subtitle segment '{segment.SubtitleKey}': {error}");
            if (segment.StartSeconds < previousStart)
                errors.Add("Subtitle segments must be ordered by StartSeconds.");
            previousStart = segment.StartSeconds;
        }
        return errors;
    }

    public bool TryGetPerformance(string localeCode, string fallbackLocale, out VoicePerformanceVariant performance)
    {
        performance = FindPerformance(localeCode);
        if (performance != null)
            return true;
        performance = FindPerformance(fallbackLocale);
        return performance != null;
    }

    private VoicePerformanceVariant FindPerformance(string localeCode)
    {
        if (string.IsNullOrWhiteSpace(localeCode))
            return null;
        foreach (VoicePerformanceVariant performance in Performances)
        {
            if (performance != null
                && string.Equals(performance.LocaleCode, localeCode, StringComparison.OrdinalIgnoreCase))
                return performance;
        }
        return null;
    }
}
