using System.Collections.Generic;
using Gameplay.Actions;
using Gameplay.Directors;
using Godot;
namespace Gameplay.Pawns;
public partial class Player3D : CharacterBody3D
{
    [Export] public float MoveSpeed = 6.5f;
    [Export] public float Accel = 18f;
    [Export] public float DashSpeed = 14f;
    [Export] public float DashTime = 0.12f;
    [Export] public float DashCooldown = 0.7f;
    [Export] public float MaxPower = 2f;
    /// <summary>
    /// How many officers can be knocked down in one attack
    /// Will decrease after each knockdown and recover gradually over time
    /// </summary>
    [Export] public float Power = 2f;
    /// <summary>
    /// How much power can recover per second
    /// </summary>
    [Export] public float PowerRecoverSpeed = 0.75f;
    /// <summary>
    /// Cooldown time between two knockdowns
    /// </summary>
    [Export] public float KnockDownCD = 1.0f;

    [Export] public float MouseSensitivity = 0.0025f;

    [Export] public NodePath CameraPath;
    [Export] public NodePath PivotPath;
    [Export] public NodePath AttackAreaPath;
    [Export] public NodePath VisualPath;
    [Export] public NodePath HeatSystemPath;
    private Node3D _visual;
    private Camera3D _cam;
    private Node3D _pivot;
    private AttackArea3D _attackArea;
    private HeatSystem _heatSystem;

    private float _dashTimer = 0f;
    private float _dashCd = 0f;

    private Vector3 _vel;

    private float _yaw; // 累积相机 yaw（绕Y轴）

    public override void _Ready()
    {
        _cam = GetNode<Camera3D>(CameraPath);
        _pivot = GetNode<Node3D>(PivotPath);
        _attackArea = GetNode<AttackArea3D>(AttackAreaPath);
        _visual = GetNode<Node3D>(VisualPath);
        _heatSystem = GetNode<HeatSystem>(HeatSystemPath);

        _attackArea.Monitoring = true;
        Input.MouseMode = Input.MouseModeEnum.Captured;

        _yaw = _pivot.Rotation.Y;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseMotion mm)
        {
            _yaw += -mm.Relative.X * MouseSensitivity;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        Rotation = new Vector3(Rotation.X, _yaw, Rotation.Z);

        if (_dashTimer > 0) _dashTimer -= dt;
        if (_dashCd > 0) _dashCd -= dt;

        Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        input.Y = -input.Y; // make W => +1 (forward), S => -1 (back)
        Vector3 wishDir = GetCameraRelativeDirection(input);

        if (Input.IsActionJustPressed("dash") && _dashCd <= 0f && wishDir.LengthSquared() > 0.001f)
        {
            _dashTimer = DashTime;
            _dashCd = DashCooldown;
        }

        float speed = (_dashTimer > 0f) ? DashSpeed : MoveSpeed;

        Vector3 targetVel = wishDir * speed;
        _vel = _vel.MoveToward(targetVel, Accel * dt);

        if (!IsOnFloor())
            Velocity = new Vector3(_vel.X, Velocity.Y - 24f * dt, _vel.Z);
        else
            Velocity = new Vector3(_vel.X, 0f, _vel.Z);

        MoveAndSlide();

        if (Input.IsActionJustPressed("interact"))
            DoKnockdownPulse();

        // Regain power
        Power = Mathf.Min(Power + PowerRecoverSpeed * dt, MaxPower);
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (_cam == null) return Vector3.Zero;

        Vector3 forward = -_cam.GlobalTransform.Basis.Z;
        Vector3 right   =  _cam.GlobalTransform.Basis.X;

        forward.Y = 0;
        right.Y = 0;
        forward = forward.Normalized();
        right = right.Normalized();

        Vector3 dir = right * input.X + forward * input.Y;
        return dir.LengthSquared() > 1f ? dir.Normalized() : dir;
    }


    private async void DoKnockdownPulse()
    {
        // Get all officers we can attack
        var officers = _attackArea.GetOfficersCanAttack();
        if (officers.Count == 0 || Power < 1.0f) return;

        // Calculate how many officers can be knocked down
        int countKnockDown = Mathf.CeilToInt(Power);
        Power = Mathf.Max(0f, Power - countKnockDown);
        if (countKnockDown == 0) return;
        
        // Calculate officers distance to player
        Dictionary<Officer3D, float> distances = [];
        foreach (var o in officers)
        {
            distances.Add(o, o.GlobalPosition.DistanceTo(GlobalPosition));
        }

        // Sort officers by distance
        officers.Sort((a, b) => distances[a].CompareTo(distances[b]));
        
        // Knock down the closest officers
        for (int i = 0; i < countKnockDown && i < officers.Count; i++)
        {
            officers[i].KnockDown();
            GD.Print($"Knockdown {officers[i].Name}");
        }

        // Update Heat
        // _heatSystem.AddKnockdown();

        await ToSignal(GetTree().CreateTimer(KnockDownCD), SceneTreeTimer.SignalName.Timeout);

    }

    // ==================== Param Getters ======================
    public float DashCooldownRemaining => Mathf.Max(0f, _dashCd);
    public float DashCooldownTotal => DashCooldown;
    public float DashCooldownNormalized => 
        DashCooldown <= 0f ? 0f : Mathf.Clamp(1f - (_dashCd / DashCooldown), 0f, 1f);
}
