using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioProfile : Resource
{
    [Export] public string CueId { get; set; } = string.Empty;
    [Export] public bool IsSpatial { get; set; } = true;
    [Export] public bool IsLooping { get; set; } = true;
    [Export] public AudioPriority Priority { get; set; } = AudioPriority.Normal;
    [Export] public AudioCategory Category { get; set; } = AudioCategory.Sfx;
    [Export] public string BankId { get; set; } = string.Empty;
    [Export] public AudioInformationCriticality Criticality { get; set; } = AudioInformationCriticality.Decorative;
    [Export] public string CaptionKey { get; set; } = string.Empty;
    [Export] public string VisualCueId { get; set; } = string.Empty;
    [Export] public bool IsVoiceContainer { get; set; }
    [Export] public Array<AudioParameterProfile> Parameters { get; set; } = new();

    [Export(PropertyHint.Range, "0.016,1.0,0.001,suffix:s")]
    public float UpdateIntervalSeconds { get; set; } = 0.05f;

    [Export(PropertyHint.Range, "0.0,1.0,0.01")]
    public float DefaultImportance { get; set; } = 0.5f;

    public AudioSourceRegistration BuildRegistration()
    {
        IReadOnlyList<string> errors = ValidateProfile();
        if (errors.Count > 0)
            throw new InvalidOperationException(string.Join(" ", errors));

        return new AudioSourceRegistration(
            new AudioCueId(CueId),
            IsSpatial,
            IsLooping,
            Priority,
            Category,
            string.IsNullOrWhiteSpace(BankId) ? default : new AudioBankId(BankId));
    }

    public IReadOnlyList<string> ValidateProfile()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(CueId))
            errors.Add("CueId is required.");
        if (string.IsNullOrWhiteSpace(BankId))
            errors.Add("BankId is required.");
        if (UpdateIntervalSeconds <= 0.0f || !float.IsFinite(UpdateIntervalSeconds))
            errors.Add("UpdateIntervalSeconds must be finite and greater than zero.");
        if (!float.IsFinite(DefaultImportance) || DefaultImportance is < 0.0f or > 1.0f)
            errors.Add("DefaultImportance must be between zero and one.");
        if (Criticality == AudioInformationCriticality.Critical)
        {
            if (string.IsNullOrWhiteSpace(CaptionKey))
                errors.Add("Critical cues require a CaptionKey.");
            if (string.IsNullOrWhiteSpace(VisualCueId))
                errors.Add("Critical cues require a VisualCueId.");
        }
        if (IsVoiceContainer)
        {
            if (Category != AudioCategory.Dialogue)
                errors.Add("Voice containers must use the Dialogue category.");
            if (IsLooping)
                errors.Add("Voice containers cannot be authored as looping events.");
        }

        var parameterIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (AudioParameterProfile parameter in Parameters)
        {
            if (parameter == null)
            {
                errors.Add("Parameter entries cannot be null.");
                continue;
            }

            foreach (string parameterError in parameter.ValidateParameter())
                errors.Add($"Parameter '{parameter.ParameterId}': {parameterError}");
            if (!string.IsNullOrWhiteSpace(parameter.ParameterId) && !parameterIds.Add(parameter.ParameterId))
                errors.Add($"Parameter ID '{parameter.ParameterId}' is duplicated.");
        }
        return errors;
    }
}
