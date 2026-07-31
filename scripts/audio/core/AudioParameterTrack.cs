using System;

namespace CartDash.Audio;

internal sealed class AudioParameterTrack
{
    private readonly float _attackSeconds;
    private readonly float _releaseSeconds;
    private readonly float _deadBand;
    private bool _sent;
    private float _lastSent;

    public AudioParameterTrack(float initialValue, float attackSeconds, float releaseSeconds, float deadBand)
    {
        Current = Target = Math.Clamp(initialValue, 0.0f, 1.0f);
        _attackSeconds = Math.Max(0.0f, attackSeconds);
        _releaseSeconds = Math.Max(0.0f, releaseSeconds);
        _deadBand = Math.Clamp(deadBand, 0.0f, 0.25f);
    }

    public float Current { get; private set; }
    public float Target { get; private set; }

    public void SetTarget(float target)
    {
        Target = Math.Clamp(target, 0.0f, 1.0f);
    }

    public bool Step(double deltaSeconds, out float value)
    {
        float duration = Target >= Current ? _attackSeconds : _releaseSeconds;
        if (duration <= 0.0f)
        {
            Current = Target;
        }
        else
        {
            float alpha = 1.0f - MathF.Exp(-(float)Math.Max(0.0, deltaSeconds) / duration);
            Current += (Target - Current) * alpha;
            if (MathF.Abs(Target - Current) < 0.0001f)
                Current = Target;
        }

        bool reachedTarget = Current == Target;
        bool changedEnough = !_sent || MathF.Abs(Current - _lastSent) >= _deadBand;
        if (changedEnough || (reachedTarget && Current != _lastSent))
        {
            _sent = true;
            _lastSent = Current;
            value = Current;
            return true;
        }

        value = Current;
        return false;
    }

    public void MarkForResend()
    {
        _sent = false;
    }
}

