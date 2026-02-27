using Godot;
using Gameplay.Pawns;
using System.Collections.Generic;
namespace Gameplay.Actions;
public partial class AttackArea3D : Area3D
{
    private readonly HashSet<Officer3D> _officers_can_attack = new(20);

    public override void _Ready()
    {
        GD.Print("Attack area ready for " + GetParent().Name);
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is Officer3D officer)
        {
            GD.Print("New officer can be knocked down: " + body.Name);
            _officers_can_attack.Add(officer);
        }
    }

    private void OnBodyExited(Node3D body)
    {
        if (body is Officer3D officer)
        {
            GD.Print("Officer can't be knocked down anymore: " + body.Name);
            _officers_can_attack.Remove(officer);
        }
    }

    public List<Officer3D> GetOfficersCanAttack()
    {
        List<Officer3D> result = [.. _officers_can_attack];
        return result;
    }

    public void ClearCapturedOfficers()
    {
        _officers_can_attack.Clear();
    }
}
