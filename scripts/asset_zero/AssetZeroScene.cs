using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CartDash.AssetZero;

public partial class AssetZeroScene : Node3D
{
    private readonly Vector3 _focus = new(5.25f, 1.28f, 3.65f);
    private Camera3D _camera = null!;
    private DirectionalLight3D _sun = null!;
    private Godot.Environment _environment = null!;
    private ProceduralSkyMaterial _skyMaterial = null!;
    private OmniLight3D _cartBulb = null!;
    private AssetZeroAmbience _ambience = null!;
    private Label _modeLabel = null!;
    private float _yaw = -1.23f;
    private float _pitch = 0.08f;
    private float _distance = 9.3f;
    private bool _night;

    public override void _Ready()
    {
        Shader shader = ResourceLoader.Load<Shader>("res://assets/art/asset_zero/shaders/coarse_lowpoly.gdshader")
            ?? throw new InvalidOperationException("Asset Zero shader could not be loaded.");

        Node3D geometry = AssetZeroGeometry.Build(shader, out _cartBulb);
        AddChild(geometry);
        AddLighting();
        AddCamera();
        AddOverlay();

        _ambience = new AssetZeroAmbience { Name = "TemporaryAmbience" };
        AddChild(_ambience);
        ApplyTimeOfDay(false);

        string[] args = OS.GetCmdlineUserArgs();
        if (args.Contains("--capture-evidence"))
        {
            _ = CaptureEvidenceAsync();
        }

        GD.Print("ASSET_ZERO_READY dependencies=procedural-only main-scene=isolated");
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseMotion mouse && (mouse.ButtonMask & MouseButtonMask.Right) != 0)
        {
            _yaw -= mouse.Relative.X * 0.006f;
            _pitch = Mathf.Clamp(_pitch - mouse.Relative.Y * 0.004f, -0.02f, 0.68f);
            UpdateCamera();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent is InputEventMouseButton wheel && wheel.Pressed)
        {
            if (wheel.ButtonIndex == MouseButton.WheelUp)
            {
                _distance = Mathf.Max(6.5f, _distance - 0.8f);
            }
            else if (wheel.ButtonIndex == MouseButton.WheelDown)
            {
                _distance = Mathf.Min(25.0f, _distance + 0.8f);
            }
            UpdateCamera();
            return;
        }

        if (inputEvent is InputEventKey key && key.Pressed && !key.Echo)
        {
            switch (key.Keycode)
            {
                case Key.T:
                    ApplyTimeOfDay(!_night);
                    break;
                case Key.D:
                    ApplyTimeOfDay(false);
                    break;
                case Key.N:
                    ApplyTimeOfDay(true);
                    break;
                case Key.Left:
                    _yaw += 0.12f;
                    UpdateCamera();
                    break;
                case Key.Right:
                    _yaw -= 0.12f;
                    UpdateCamera();
                    break;
                case Key.Up:
                    _pitch = Mathf.Clamp(_pitch + 0.08f, -0.02f, 0.68f);
                    UpdateCamera();
                    break;
                case Key.Down:
                    _pitch = Mathf.Clamp(_pitch - 0.08f, -0.02f, 0.68f);
                    UpdateCamera();
                    break;
            }
        }
    }

    private void AddLighting()
    {
        _skyMaterial = new ProceduralSkyMaterial();
        var sky = new Sky { SkyMaterial = _skyMaterial };
        _environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = sky,
            AmbientLightSource = Godot.Environment.AmbientSource.Sky,
            AmbientLightEnergy = 0.46f,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Sky,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
        };

        AddChild(new WorldEnvironment
        {
            Name = "AssetZeroEnvironment",
            Environment = _environment,
        });

        _sun = new DirectionalLight3D
        {
            Name = "HardPollutedSun",
            RotationDegrees = new Vector3(-52.0f, -34.0f, 0.0f),
            ShadowEnabled = true,
            DirectionalShadowMaxDistance = 55.0f,
        };
        AddChild(_sun);
    }

    private void AddCamera()
    {
        _camera = new Camera3D
        {
            Name = "InspectionCamera",
            Current = true,
            Fov = 57.0f,
            Near = 0.08f,
            Far = 140.0f,
        };
        AddChild(_camera);
        UpdateCamera();
    }

    private void AddOverlay()
    {
        var layer = new CanvasLayer { Name = "EvidenceOverlay" };
        AddChild(layer);

        var strip = new ColorRect
        {
            Position = new Vector2(22.0f, 22.0f),
            Size = new Vector2(330.0f, 64.0f),
            Color = new Color(0.055f, 0.06f, 0.06f, 0.88f),
        };
        layer.AddChild(strip);

        var title = new Label
        {
            Position = new Vector2(38.0f, 31.0f),
            Text = "ASSET ZERO / STREET + CART",
            Modulate = new Color("ded8c4"),
        };
        title.AddThemeFontSizeOverride("font_size", 16);
        layer.AddChild(title);

        _modeLabel = new Label
        {
            Position = new Vector2(38.0f, 55.0f),
            Text = "DAY",
            Modulate = new Color("d1a95a"),
        };
        _modeLabel.AddThemeFontSizeOverride("font_size", 13);
        layer.AddChild(_modeLabel);

        var rule = new ColorRect
        {
            Position = new Vector2(22.0f, 86.0f),
            Size = new Vector2(330.0f, 3.0f),
            Color = new Color("a3473d"),
        };
        layer.AddChild(rule);
    }

    private void ApplyTimeOfDay(bool night)
    {
        _night = night;
        _ambience?.SetNight(night);
        _modeLabel.Text = night ? "NIGHT / CART LIGHT ACTIVE" : "DAY / HARD POLLUTED LIGHT";

        if (night)
        {
            _skyMaterial.SkyTopColor = new Color("10171b");
            _skyMaterial.SkyHorizonColor = new Color("283035");
            _skyMaterial.GroundBottomColor = new Color("080b0c");
            _skyMaterial.GroundHorizonColor = new Color("1d2224");
            _sun.LightColor = new Color("8796a1");
            _sun.LightEnergy = 0.30f;
            _environment.AmbientLightEnergy = 0.38f;
            _cartBulb.Visible = true;
            _cartBulb.LightEnergy = 3.2f;
        }
        else
        {
            _skyMaterial.SkyTopColor = new Color("7d8b91");
            _skyMaterial.SkyHorizonColor = new Color("c2bda9");
            _skyMaterial.GroundBottomColor = new Color("77786f");
            _skyMaterial.GroundHorizonColor = new Color("aaa99e");
            _sun.LightColor = new Color("fff0cf");
            _sun.LightEnergy = 0.58f;
            _environment.AmbientLightEnergy = 0.42f;
            _cartBulb.Visible = false;
        }
    }

    private void UpdateCamera()
    {
        float planar = Mathf.Cos(_pitch) * _distance;
        Vector3 offset = new(
            Mathf.Sin(_yaw) * planar,
            Mathf.Sin(_pitch) * _distance + 1.15f,
            Mathf.Cos(_yaw) * planar);
        _camera.Position = _focus + offset;
        _camera.LookAt(_focus, Vector3.Up);
    }

    private async Task CaptureEvidenceAsync()
    {
        string evidenceDirectory = ProjectSettings.GlobalizePath("res://docs/production/evidence/asset-zero");
        Error directoryError = DirAccess.MakeDirRecursiveAbsolute(evidenceDirectory);
        if (directoryError != Error.Ok && directoryError != Error.AlreadyExists)
        {
            GD.PushError($"Unable to create Asset Zero evidence directory: {directoryError}");
            GetTree().Quit(2);
            return;
        }

        await CaptureFrameAsync(false, "asset-zero-day.png");
        await CaptureFrameAsync(true, "asset-zero-night.png");
        GD.Print($"ASSET_ZERO_CAPTURE_COMPLETE directory={evidenceDirectory}");
        GetTree().Quit();
    }

    private async Task CaptureFrameAsync(bool night, string fileName)
    {
        ApplyTimeOfDay(night);
        for (int frame = 0; frame < 180; frame++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }

        Image image = GetViewport().GetTexture().GetImage();
        string path = $"res://docs/production/evidence/asset-zero/{fileName}";
        Error saveError = image.SavePng(path);
        if (saveError != Error.Ok)
        {
            GD.PushError($"Asset Zero capture failed for {path}: {saveError}");
        }
        else
        {
            GD.Print($"ASSET_ZERO_CAPTURE mode={(night ? "night" : "day")} path={path} size={image.GetWidth()}x{image.GetHeight()}");
            GD.Print($"ASSET_ZERO_PERFORMANCE mode={(night ? "night" : "day")} fps={Performance.GetMonitor(Performance.Monitor.TimeFps):0.0} objects={Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):0}");
        }
    }
}
