using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioCatalog : Resource
{
    [Export] public Array<AudioProfile> Profiles { get; set; } = new();

    private readonly System.Collections.Generic.Dictionary<AudioCueId, AudioProfile> _profiles = new();
    private bool _indexed;

    public bool TryGetProfile(AudioCueId cueId, out AudioProfile profile)
    {
        EnsureIndex();
        return _profiles.TryGetValue(cueId, out profile);
    }

    public IReadOnlyList<string> ValidateCatalog()
    {
        var errors = new List<string>();
        var cueIds = new HashSet<string>(StringComparer.Ordinal);
        for (int index = 0; index < Profiles.Count; index++)
        {
            AudioProfile profile = Profiles[index];
            if (profile == null)
            {
                errors.Add($"Profile entry {index} is null.");
                continue;
            }

            foreach (string profileError in profile.ValidateProfile())
                errors.Add($"Cue '{profile.CueId}': {profileError}");
            if (!string.IsNullOrWhiteSpace(profile.CueId) && !cueIds.Add(profile.CueId))
                errors.Add($"Cue ID '{profile.CueId}' is duplicated.");
        }
        return errors;
    }

    public void RebuildIndex()
    {
        _profiles.Clear();
        foreach (AudioProfile profile in Profiles)
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.CueId))
                continue;

            var cueId = new AudioCueId(profile.CueId);
            _profiles.TryAdd(cueId, profile);
        }
        _indexed = true;
    }

    private void EnsureIndex()
    {
        if (!_indexed)
            RebuildIndex();
    }
}

