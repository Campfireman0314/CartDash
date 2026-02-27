using Godot;
namespace Gameplay.Pawns;
public partial class Officer3D : CharacterBody3D
{
    [Export] public float Speed = 5.2f;
    [Export] public float Accel = 16f;
    [Export] public float KnockdownDuration = 3.0f;
    [Export] public NodePath AgentPath;
    [Export] public NodePath PlayerPath;

    private NavigationAgent3D _agent;
    private Node3D _player;

    private float _knockTimer = 0f;
    private Vector3 _hvel;
    private Vector3 _safeVelocity = Vector3.Zero;

    /// <summary>
    /// Name tag label for debugging use
    /// </summary>
    #if DEBUG
    private Label3D _nameTag;
    #endif

    public override void _Ready()
    {
        _agent = GetNode<NavigationAgent3D>(AgentPath);

        // 追击参数（你可以按需调）
        _agent.PathDesiredDistance = 0.6f;
        _agent.TargetDesiredDistance = 1.2f;

        // Connect the avoidance output (signal name can vary; see note below)
        _agent.VelocityComputed += OnVelocityComputed;

        EnsureNameTag();
    }

    private void EnsureNameTag()
    {
        #if DEBUG
        _nameTag = GetNodeOrNull<Label3D>("DebugNameTag");
        if (_nameTag == null)
        {
            _nameTag = new Label3D();
            _nameTag.Name = "DebugNameTag";
            _nameTag.Billboard = BaseMaterial3D.BillboardModeEnum.Enabled;
            _nameTag.Position = new Vector3(0f, 2.2f, 0f); // above head
            AddChild(_nameTag);
        }

        _nameTag.Text = Name;
        #endif
    }

    public void RefreshDebugTag() 
    { 
        #if DEBUG
        if (_nameTag != null) _nameTag.Text = Name;
        #endif
    }
    
    private void OnVelocityComputed(Vector3 safeVelocity)
    {
        _safeVelocity = safeVelocity;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null) {
            GD.Print("Player is null");
            return;
        }
        
        float dt = (float)delta;

        // 1) Always apply gravity first
        if (!IsOnFloor())
            Velocity = new Vector3(Velocity.X, Velocity.Y - 24f * dt, Velocity.Z);
        else
            Velocity = new Vector3(Velocity.X, 0f, Velocity.Z);

        // 2) If knocked down, still let gravity run, but freeze horizontal
        if (_knockTimer > 0f)
        {
            _knockTimer -= dt;
            Velocity = new Vector3(0f, Velocity.Y, 0f);
            MoveAndSlide();
            return;
        }

        // 3) Navigation
        // Path target
        _agent.TargetPosition = _player.GlobalPosition;

        // Important: updates internal path logic
        Vector3 next = _agent.GetNextPathPosition();

        Vector3 toNext = next - GlobalPosition;
        toNext.Y = 0f;

        Vector3 desired = Vector3.Zero;
        if (toNext.LengthSquared() > 0.0001f)
            desired = toNext.Normalized() * Speed;

        // Submit desired velocity to avoidance sim
        _agent.Velocity = desired; // calls set_velocity() under the hood :contentReference[oaicite:9]{index=9}

        // Move using the avoidance-computed safe velocity
        Velocity = new Vector3(_safeVelocity.X, Velocity.Y, _safeVelocity.Z);
        MoveAndSlide();

        // Rotate the body to face the path
        if (toNext.LengthSquared() > 0.0001f)
            LookAt(next, new Vector3(0f, 1f, 0f));
    }

    public void KnockDown()
    {
        _knockTimer = KnockdownDuration;
        _hvel = Vector3.Zero;
        
        // TODO: 动画/音效/粒子
    }

    public void SetPlayer(Node3D player)
    {
        _player = player;
    }
}
