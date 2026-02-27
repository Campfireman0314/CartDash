using Godot;

namespace Gameplay.Pawns;

public partial class CrowdAgent3D : CharacterBody3D
{
    [Export] public float MoveSpeed = 1.6f;
    [Export] public float Accel = 6.0f;
    [Export] public float WanderRadius = 6.0f;
    [Export] public float MinWaitTime = 0.4f;
    [Export] public float MaxWaitTime = 1.2f;
    [Export] public float ArriveDistance = 0.6f;
    [Export] public float Gravity = 24.0f;
    [Export] public bool UseAvoidance = true;
    [Export] public NodePath AgentPath = new NodePath("NavigationAgent3D");
    [Export] public NodePath VisualPath = new NodePath("Visual");

    private NavigationAgent3D _agent;
    private Node3D _visual;
    private Vector3 _home;
    private Vector3 _safeVelocity;
    private float _waitTimer;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _agent = GetNode<NavigationAgent3D>(AgentPath);
        _visual = GetNodeOrNull<Node3D>(VisualPath);

        _home = GlobalPosition;

        _agent.PathDesiredDistance = ArriveDistance;
        _agent.TargetDesiredDistance = ArriveDistance;

        _agent.VelocityComputed += OnVelocityComputed;

        _rng.Randomize();
        PickNewTarget();
    }

    private void OnVelocityComputed(Vector3 safeVelocity)
    {
        _safeVelocity = safeVelocity;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        if (!IsOnFloor())
            Velocity = new Vector3(Velocity.X, Velocity.Y - Gravity * dt, Velocity.Z);
        else
            Velocity = new Vector3(Velocity.X, 0f, Velocity.Z);

        if (_waitTimer > 0f)
        {
            _waitTimer -= dt;
            Velocity = new Vector3(0f, Velocity.Y, 0f);
            MoveAndSlide();
            return;
        }

        if (_agent.IsNavigationFinished())
        {
            _waitTimer = _rng.RandfRange(MinWaitTime, MaxWaitTime);
            PickNewTarget();
        }

        Vector3 next = _agent.GetNextPathPosition();
        Vector3 toNext = next - GlobalPosition;
        toNext.Y = 0f;

        Vector3 desired = Vector3.Zero;
        if (toNext.LengthSquared() > 0.0001f)
            desired = toNext.Normalized() * MoveSpeed;

        if (UseAvoidance)
        {
            _agent.Velocity = desired;
            Velocity = new Vector3(_safeVelocity.X, Velocity.Y, _safeVelocity.Z);
        }
        else
        {
            Velocity = new Vector3(desired.X, Velocity.Y, desired.Z);
        }

        MoveAndSlide();

        if (_visual != null)
        {
            Vector3 flatVel = new Vector3(Velocity.X, 0f, Velocity.Z);
            if (flatVel.LengthSquared() > 0.001f)
                _visual.LookAt(GlobalPosition + flatVel, Vector3.Up);
        }
    }

    private void PickNewTarget()
    {
        Vector2 dir = new Vector2(_rng.RandfRange(-1f, 1f), _rng.RandfRange(-1f, 1f));
        if (dir.LengthSquared() < 0.001f)
            dir = Vector2.Right;

        dir = dir.Normalized();
        float dist = _rng.RandfRange(WanderRadius * 0.2f, WanderRadius);

        Vector3 target = _home + new Vector3(dir.X * dist, 0f, dir.Y * dist);
        _agent.TargetPosition = target;
    }
}
