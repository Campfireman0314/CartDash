using Gameplay.Directors;
using Godot;
using System.Collections.Generic;
using System.Linq;

namespace Gameplay.Pawns;

public partial class OfficerSpawner : Node3D
{
    [Export] public PackedScene OfficerScene;
    [Export] public NodePath SpawnPointsPath;
    [Export] public NodePath OfficersRootPath;
    [Export] public NodePath PlayerPath;
    [Export] public NodePath HeatSystemPath;

    [ExportGroup("Spawn Rules")]
    [Export] public int InitialCount = 3;
    [Export] public float SupportDelay = 12f;      // 第一波支援延迟
    [Export] public int SupportCount = 2;          // 每波支援数量
    [Export] public float MinSpawnDistanceToPlayer = 10f; // 防止刷脸

    [ExportGroup("Wave Rules")]
    [Export] public bool RepeatSupport = true;
    [Export] public float SupportInterval = 18f;   // 后续支援间隔
    [Export] public int SupportIncrementPerHeat = 4;   

    [ExportGroup("Overlap Prevention")]
    [Export] public float OfficerCapsuleRadius = 0.35f;
    [Export] public float OfficerCapsuleHeight = 1.6f;
    [Export] public float SpawnPadding = 0.15f;
    [Export] public int MaxTriesPerSpawn = 12;
    [Export] public float JitterRadius = 1.2f; // how far around the marker we can try

    private Node3D _spawnPoints;
    private Node3D _officersRoot;
    private Node3D _player;
    private HeatSystem _heatSystem;
    private List<Marker3D> _points = [];

    private void GetSpawnSizeData()
    {
        // Get Officer capsule radius and height from OfficersRootPath
        var officers = _officersRoot.GetChildren().OfType<CollisionShape3D>();
        if (!officers.Any())
        {
            GD.PushWarning("OfficerSpawner: No officers found under OfficersRoot.");
            return;
        }
        // Just get the first capsule data
        if (officers.First().GetShape() is not CapsuleShape3D capsule)
        {
            GD.PushWarning("OfficerSpawner: First officer does not have a capsule shape.");
            return;
        }
        OfficerCapsuleRadius = capsule.Radius;
        OfficerCapsuleHeight = capsule.Height;
    }
    public override void _Ready()
    {
        _spawnPoints = GetNode<Node3D>(SpawnPointsPath);
        _officersRoot = GetNode<Node3D>(OfficersRootPath);
        _player = GetNode<Node3D>(PlayerPath);

        GetSpawnSizeData();

        CacheSpawnPoints();

        SpawnBatch(InitialCount);

        _ = RunSupportWaves();

        if (HeatSystemPath != null) _heatSystem = GetNode<HeatSystem>(HeatSystemPath);
    }

    private void CacheSpawnPoints()
    {
        _points = _spawnPoints.GetChildren()
            .OfType<Marker3D>()
            .ToList();

        if (_points.Count == 0)
            GD.PushWarning("OfficerSpawner: No Marker3D spawn points found under SpawnPoints.");
    }

    private async System.Threading.Tasks.Task RunSupportWaves()
    {
        await ToSignal(GetTree().CreateTimer(SupportDelay), SceneTreeTimer.SignalName.Timeout);
        SpawnBatch(SupportCount);

        if (!RepeatSupport) return;

        while (IsInsideTree())
        {
            await ToSignal(GetTree().CreateTimer(SupportInterval), SceneTreeTimer.SignalName.Timeout);
            SpawnBatch(SupportCount);
        }
    }

    public void SpawnBatch(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var sp = _points[GD.RandRange(0, _points.Count - 1)];
            if (TryFindFreeSpawn(sp.GlobalPosition, out Vector3 pos))
                SpawnOne(pos, sp.GlobalTransform.Basis);
            else
                GD.PushWarning($"Spawn failed: no free spot near {sp.Name}");
        }
    }

    private void SpawnOne(Vector3 worldPos, Basis basis)
    {
        var officer = OfficerScene.Instantiate<Node3D>();
        officer.GlobalTransform = new Transform3D(basis, worldPos);
        _officersRoot.AddChild(officer);
        // 如果你的 Officer3D 需要 PlayerPath，可以在这里注入（推荐）
        if (officer is Officer3D o)
        {
            o.SetPlayer(_player); // 你在 Officer3D 里实现这个方法
            o.Name = "Officer" + _officersRoot.GetChildren().Count;
            o.RefreshDebugTag();
        }
    }

    private bool TryFindFreeSpawn(Vector3 center, out Vector3 freePos)
    {
        // Build a capsule shape for overlap test
        var capsule = new CapsuleShape3D
        {
            Radius = OfficerCapsuleRadius + SpawnPadding,
            Height = OfficerCapsuleHeight
        };

        var spaceState = GetWorld3D().DirectSpaceState;

        for (int i = 0; i < MaxTriesPerSpawn; i++)
        {
            // random offset on XZ plane
            Vector2 r = RandomInCircle(JitterRadius);
            Vector3 candidate = center + new Vector3(r.X, 0f, r.Y);

            // Slightly lift it so capsule doesn't clip floor depending on setup
            candidate.Y += (OfficerCapsuleHeight * 0.5f);

            var query = new PhysicsShapeQueryParameters3D
            {
                Shape = capsule,
                Transform = new Transform3D(Basis.Identity, candidate),
                CollideWithBodies = true,
                CollideWithAreas = false,
            };

            // Important: ignore already spawned officers? (optional)
            // query.Exclude = _officersRoot.GetChildren().Select(n => ((Node3D)n).GetRid()).ToArray();

            var hits = spaceState.IntersectShape(query, maxResults: 1);
            if (hits.Count == 0)
            {
                // candidate is free
                freePos = candidate;
                return true;
            }
        }

        freePos = Vector3.Zero;
        return false;
    }

    private Vector2 RandomInCircle(float radius)
    {
        // uniform distribution in circle
        float t = (float)GD.Randf() * Mathf.Tau;
        float u = (float)GD.Randf();
        float r = Mathf.Sqrt(u) * radius;
        return new Vector2(Mathf.Cos(t) * r, Mathf.Sin(t) * r);
    }
}
