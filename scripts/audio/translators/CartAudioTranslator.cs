using System;
using Godot;

namespace CartDash.Audio;

public readonly record struct CartAudioFactSample(
    float SpeedMetersPerSecond,
    float SurfaceRoughness,
    float Condition,
    float Load);

[GlobalClass]
public partial class CartAudioTranslatorSettings : Resource
{
    [Export(PropertyHint.Range, "1.0,30.0,0.1,suffix:m/s")]
    public float ReferenceSpeedMetersPerSecond { get; set; } = 12.0f;

    [Export(PropertyHint.Range, "0.0,2.0,0.001,suffix:s")]
    public float AttackSeconds { get; set; } = 0.08f;

    [Export(PropertyHint.Range, "0.0,2.0,0.001,suffix:s")]
    public float ReleaseSeconds { get; set; } = 0.2f;

    [Export(PropertyHint.Range, "0.0,0.1,0.0001")]
    public float DeadBand { get; set; } = 0.005f;
}

public sealed class CartAudioTranslator
{
    public static readonly AudioParameterId SpeedParameter = new("cart.speed");
    public static readonly AudioParameterId RoughnessParameter = new("cart.roughness");
    public static readonly AudioParameterId ConditionParameter = new("cart.condition");
    public static readonly AudioParameterId LoadParameter = new("cart.load");

    private readonly CartAudioTranslatorSettings _settings;

    public CartAudioTranslator(CartAudioTranslatorSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        if (!float.IsFinite(settings.ReferenceSpeedMetersPerSecond) || settings.ReferenceSpeedMetersPerSecond <= 0.0f)
            throw new ArgumentException("Reference speed must be finite and greater than zero.", nameof(settings));
    }

    public bool Apply(AudioWorld world, AudioSourceId sourceId, in CartAudioFactSample sample)
    {
        if (world == null
            || !float.IsFinite(sample.SpeedMetersPerSecond)
            || !float.IsFinite(sample.SurfaceRoughness)
            || !float.IsFinite(sample.Condition)
            || !float.IsFinite(sample.Load))
            return false;

        float speed = Math.Clamp(MathF.Abs(sample.SpeedMetersPerSecond) / _settings.ReferenceSpeedMetersPerSecond, 0.0f, 1.0f);
        return SetTarget(world, sourceId, SpeedParameter, speed)
            && SetTarget(world, sourceId, RoughnessParameter, sample.SurfaceRoughness)
            && SetTarget(world, sourceId, ConditionParameter, sample.Condition)
            && SetTarget(world, sourceId, LoadParameter, sample.Load);
    }

    private bool SetTarget(AudioWorld world, AudioSourceId sourceId, AudioParameterId parameterId, float value)
    {
        return world.SetParameterTarget(
            sourceId,
            parameterId,
            Math.Clamp(value, 0.0f, 1.0f),
            _settings.AttackSeconds,
            _settings.ReleaseSeconds,
            _settings.DeadBand);
    }
}
