using System.Collections.Generic;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioSpatialPolicy : Resource
{
    [Export] public AudioSpatialOwner DistanceAttenuationOwner { get; set; } = AudioSpatialOwner.AuthoredFmodEvent;
    [Export] public AudioSpatialOwner DopplerOwner { get; set; } = AudioSpatialOwner.RuntimeAdapter;
    [Export] public AudioOcclusionOwner OcclusionOwner { get; set; } = AudioOcclusionOwner.None;
    [Export] public bool UseFmodSpatializerDsp { get; set; }
    [Export] public int MaximumListeners { get; set; } = 1;

    public IReadOnlyList<string> ValidatePolicy(AudioRuntimeCapabilities capabilities)
    {
        var errors = new List<string>();
        if (MaximumListeners != 1)
            errors.Add("Cart Dash currently requires exactly one authoritative listener.");
        if (UseFmodSpatializerDsp && !capabilities.SpatialFeatures.HasFlag(AudioSpatialFeature.SpatializerDsp))
            errors.Add("The selected runtime does not report FMOD spatializer DSP support.");
        if (OcclusionOwner == AudioOcclusionOwner.FmodGeometry
            && !capabilities.SpatialFeatures.HasFlag(AudioSpatialFeature.Geometry))
            errors.Add("FMOD geometry occlusion was selected but the runtime does not report geometry support.");
        if (DistanceAttenuationOwner == AudioSpatialOwner.RuntimeAdapter
            && !capabilities.SpatialFeatures.HasFlag(AudioSpatialFeature.DistanceAttenuation))
            errors.Add("Runtime-owned distance attenuation was selected but is unsupported.");
        if (DopplerOwner == AudioSpatialOwner.RuntimeAdapter
            && !capabilities.SpatialFeatures.HasFlag(AudioSpatialFeature.Doppler))
            errors.Add("Runtime-owned Doppler was selected but is unsupported.");
        return errors;
    }
}
