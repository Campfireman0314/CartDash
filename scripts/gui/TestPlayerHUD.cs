using Godot;
using Gameplay.Pawns;

namespace GUI;
public partial class TestPlayerHUD : CanvasLayer
{
    [Export] public NodePath PlayerPath;
    [Export] public NodePath PowerLabelPath;
    [Export] public NodePath DashLabelPath;

    private Player3D _player;
    private Label _powerLabel;
    private Label _dashLabel;

    public override void _Ready()
    {
        _player = GetNode<Player3D>(PlayerPath);
        _powerLabel = GetNode<Label>(PowerLabelPath);
        _dashLabel = GetNode<Label>(DashLabelPath);
    }

    public override void _Process(double delta)
    {
        if (_player == null) return;

        _powerLabel.Text = $"Power: {_player.Power:0.00} / {_player.MaxPower:0.00}";
        
        float cd = _player.DashCooldownRemaining;
        if (cd > 0f)
            _dashLabel.Text = $"Dash CD: {cd:0.00}s";
        else
            _dashLabel.Text = "Dash CD: Ready";
    }
}
