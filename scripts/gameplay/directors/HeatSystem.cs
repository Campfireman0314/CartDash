using Godot;

namespace Gameplay.Directors;
public partial class HeatSystem : Node
{
    [Export] public int Heat = 0;
    [Export] public int HeatPerKnockdown = 2;
    [Export] public int HeatPerEscape = 3;
    [Export] public int HeatDecayPerDay = 1; // 你以后可以做“天数/周目”

    public void AddKnockdown()
    {
        Heat += HeatPerKnockdown;
    }

    public void AddEscape()
    {
        Heat += HeatPerEscape;
    }

    public void Decay()
    {
        Heat = Mathf.Max(0, Heat - HeatDecayPerDay);
    }

    public int GetHeat()
    {
        return Heat;
    }
}
