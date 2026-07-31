using System;
using Godot;

namespace CartDash.Audio;

[GlobalClass]
public partial class AudioListenerBridge3D : Node3D
{
    [Export] public NodePath ServicePath { get; set; }

    [Export(PropertyHint.Range, "1.0,100.0,0.5,suffix:m")]
    public float TeleportDistance { get; set; } = 15.0f;

    private AudioService _service;
    private AudioListenerId _listenerId;
    private Vector3 _previousPosition;
    private bool _hasPreviousPosition;
    private bool _claimed;
    private double _retrySeconds;

    public override void _Ready()
    {
        CallDeferred(MethodName.ConnectToService);
    }

    public override void _Process(double delta)
    {
        if (_service?.World == null || !_listenerId.IsValid)
            return;

        _retrySeconds -= Math.Max(0.0, delta);
        if (!_claimed && _retrySeconds > 0.0)
            return;

        Vector3 position = GlobalPosition;
        Vector3 velocity = Vector3.Zero;
        if (_hasPreviousPosition && delta > 0.0 && position.DistanceTo(_previousPosition) < TeleportDistance)
            velocity = (position - _previousPosition) / (float)delta;
        _previousPosition = position;
        _hasPreviousPosition = true;

        _claimed = _service.World.SetListener(_listenerId, new AudioListenerState(GlobalTransform, velocity));
        if (!_claimed)
            _retrySeconds = 1.0;
    }

    public override void _ExitTree()
    {
        if (_claimed && _service?.World != null)
            _service.World.ReleaseListener(_listenerId);
        _claimed = false;
        _listenerId = default;
    }

    private void ConnectToService()
    {
        _service = ServicePath != null && !ServicePath.IsEmpty
            ? GetNodeOrNull<AudioService>(ServicePath)
            : AudioService.Find(this);
        if (_service?.World == null)
        {
            GD.PushError($"AUDIO_LISTENER_SERVICE_MISSING node={GetPath()}");
            return;
        }

        _listenerId = _service.World.AllocateListenerId();
        _retrySeconds = 0.0;
    }
}

