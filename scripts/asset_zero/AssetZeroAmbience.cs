using Godot;

namespace CartDash.AssetZero;

public partial class AssetZeroAmbience : Node
{
    private const float MixRate = 22050.0f;
    private readonly RandomNumberGenerator _random = new();
    private AudioStreamGeneratorPlayback _playback = null!;
    private double _phase;
    private bool _night;

    public override void _Ready()
    {
        var generator = new AudioStreamGenerator
        {
            MixRate = MixRate,
            BufferLength = 0.35f,
        };

        var player = new AudioStreamPlayer
        {
            Name = "TemporaryReplacementRequiredAmbience",
            Stream = generator,
            VolumeDb = -18.0f,
        };

        AddChild(player);
        player.Play();
        _playback = player.GetStreamPlayback() as AudioStreamGeneratorPlayback;
        GD.Print("ASSET_ZERO_AUDIO status=replacement-required source=procedural-generator");
    }

    public override void _Process(double delta)
    {
        if (_playback == null)
        {
            return;
        }

        int frames = _playback.GetFramesAvailable();
        for (int i = 0; i < frames; i++)
        {
            double time = _phase / MixRate;
            float cicadaGate = Mathf.Max(0.0f, Mathf.Sin((float)(time * (_night ? 8.0 : 11.0)))) > 0.72f ? 1.0f : 0.0f;
            float cicada = Mathf.Sin((float)(Mathf.Tau * (_night ? 4100.0 : 5200.0) * time)) * cicadaGate * (_night ? 0.010f : 0.016f);
            float traffic = Mathf.Sin((float)(Mathf.Tau * 74.0 * time)) * (_night ? 0.009f : 0.014f);
            float coarseNoise = _random.RandfRange(-1.0f, 1.0f) * (_night ? 0.004f : 0.006f);
            float sample = cicada + traffic + coarseNoise;
            _playback.PushFrame(new Vector2(sample * 0.94f, sample));
            _phase += 1.0;
        }
    }

    public void SetNight(bool night)
    {
        _night = night;
    }
}
