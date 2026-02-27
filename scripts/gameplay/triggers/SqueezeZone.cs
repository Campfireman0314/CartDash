using Godot;
using Gameplay.Camera;

namespace Gameplay.Triggers;

public partial class SqueezeZone : Area3D
{
    [Export] public NodePath CameraDirectorPath;
    [Export] public float SqueezeArmLength = 3.5f;
    [Export] public float SqueezeFov = 55.0f;
    [Export] public float SqueezeHeightOffset = 1.0f;
    [Export] public float BlendSpeed = 8.0f;
    [Export] public bool OnlyPlayer = true;
    [Export] public string PlayerGroup = "player";
    [Export] public bool AutoFindDirector = true;
    [Export] public string DirectorGroup = "camera_director";

    private CameraDirector _director;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

        ResolveDirector();
    }

    private void ResolveDirector()
    {
        if (CameraDirectorPath != null && !CameraDirectorPath.IsEmpty)
            _director = GetNodeOrNull<CameraDirector>(CameraDirectorPath);

        if (_director == null && AutoFindDirector)
        {
            var found = GetTree().GetFirstNodeInGroup(DirectorGroup);
            if (found is CameraDirector cd)
                _director = cd;
        }
    }

    private void OnBodyEntered(Node3D body)
    {
        if (OnlyPlayer && !body.IsInGroup(PlayerGroup))
            return;

        if (_director == null)
            ResolveDirector();

        _director?.PushSqueeze(this);
    }

    private void OnBodyExited(Node3D body)
    {
        if (OnlyPlayer && !body.IsInGroup(PlayerGroup))
            return;

        if (_director == null)
            ResolveDirector();

        _director?.PopSqueeze(this);
    }
}
