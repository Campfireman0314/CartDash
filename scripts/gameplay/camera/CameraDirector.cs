using Godot;
using System.Collections.Generic;
using Gameplay.Triggers;

namespace Gameplay.Camera;

public partial class CameraDirector : Node
{
    [Export] public NodePath RigPath = new NodePath("..");
    [Export] public NodePath PivotPath = new NodePath("Pivot");
    [Export] public NodePath SpringArmPath = new NodePath("Pivot/SpringArm");
    [Export] public NodePath CameraPath = new NodePath("Pivot/SpringArm/Camera3D");
    [Export] public NodePath FollowTargetPath = new NodePath("../..");
    [Export] public float FollowHeight = 1.4f;
    [Export] public float FollowLerp = 8.0f;

    [Export] public float DefaultArmLength = 6.0f;
    [Export] public float DefaultFov = 70.0f;
    [Export] public float DefaultHeightOffset = 1.2f;
    [Export] public float BlendSpeed = 6.0f;

    private Node3D _rig;
    private Node3D _pivot;
    private SpringArm3D _springArm;
    private Camera3D _camera;
    private Node3D _followTarget;

    private readonly List<SqueezeZone> _activeZones = new();

    private float _currentArm;
    private float _currentFov;
    private float _currentHeight;
    private float _targetArm;
    private float _targetFov;
    private float _targetHeight;
    private float _targetBlend;

    public override void _Ready()
    {
        _rig = GetNodeOrNull<Node3D>(RigPath);
        if (_rig == null)
            _rig = GetParent<Node3D>();

        _pivot = GetNode<Node3D>(PivotPath);
        _springArm = GetNode<SpringArm3D>(SpringArmPath);
        _camera = GetNode<Camera3D>(CameraPath);

        if (FollowTargetPath != null && !FollowTargetPath.IsEmpty)
            _followTarget = GetNodeOrNull<Node3D>(FollowTargetPath);

        _currentArm = DefaultArmLength;
        _currentFov = DefaultFov;
        _currentHeight = DefaultHeightOffset;

        _targetArm = DefaultArmLength;
        _targetFov = DefaultFov;
        _targetHeight = DefaultHeightOffset;
        _targetBlend = BlendSpeed;

        _springArm.SpringLength = _currentArm;
        _camera.Fov = _currentFov;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (_followTarget == null && FollowTargetPath != null && !FollowTargetPath.IsEmpty)
            _followTarget = GetNodeOrNull<Node3D>(FollowTargetPath);

        if (_followTarget != null && _rig != null)
        {
            Vector3 desired = _followTarget.GlobalPosition + new Vector3(0f, _currentHeight, 0f);
            _rig.GlobalPosition = _rig.GlobalPosition.Lerp(desired, Mathf.Clamp(FollowLerp * dt, 0f, 1f));
        }

        _currentArm = Mathf.Lerp(_currentArm, _targetArm, Mathf.Clamp(_targetBlend * dt, 0f, 1f));
        _currentFov = Mathf.Lerp(_currentFov, _targetFov, Mathf.Clamp(_targetBlend * dt, 0f, 1f));
        _currentHeight = Mathf.Lerp(_currentHeight, _targetHeight, Mathf.Clamp(_targetBlend * dt, 0f, 1f));

        _springArm.SpringLength = _currentArm;
        _camera.Fov = _currentFov;
    }

    public void PushSqueeze(SqueezeZone zone)
    {
        if (!_activeZones.Contains(zone))
            _activeZones.Add(zone);

        ApplyZoneSettings();
    }

    public void PopSqueeze(SqueezeZone zone)
    {
        _activeZones.Remove(zone);
        ApplyZoneSettings();
    }

    private void ApplyZoneSettings()
    {
        if (_activeZones.Count == 0)
        {
            _targetArm = DefaultArmLength;
            _targetFov = DefaultFov;
            _targetHeight = DefaultHeightOffset;
            _targetBlend = BlendSpeed;
            return;
        }

        var zone = _activeZones[^1];
        _targetArm = zone.SqueezeArmLength;
        _targetFov = zone.SqueezeFov;
        _targetHeight = zone.SqueezeHeightOffset;
        _targetBlend = zone.BlendSpeed;
    }
}
