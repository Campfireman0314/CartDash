using Godot;
using System.Collections.Generic;

namespace Addons.BuildingColliders;

[Tool]
public partial class BuildingCollidersPlugin : EditorPlugin
{
    [Export] public NodePath BuildingsPath { get; set; } = "Buildings";
    [Export] public uint CollisionLayer { get; set; } = 1;
    [Export] public uint CollisionMask { get; set; } = 1;

    private const string MenuItemName = "Generate Building Colliders";

    public override void _EnterTree()
    {
        AddToolMenuItem(MenuItemName, Callable.From(GenerateColliders));
    }

    public override void _ExitTree()
    {
        RemoveToolMenuItem(MenuItemName);
    }

    private void GenerateColliders()
    {
        var editorInterface = GetEditorInterface();
        if (editorInterface == null)
        {
            GD.PrintErr("[BuildingColliders] EditorInterface is null.");
            return;
        }

        var sceneRoot = editorInterface.GetEditedSceneRoot();
        if (sceneRoot == null)
        {
            GD.PrintErr("[BuildingColliders] No scene is currently opened in the editor.");
            return;
        }

        var buildingsNode = FindBuildingsNode(sceneRoot);
        if (buildingsNode == null)
        {
            GD.PrintErr($"[BuildingColliders] Buildings node not found. Path: '{BuildingsPath}'.");
            return;
        }

        int processed = 0;
        int skipped = 0;
        int failed = 0;

        var meshes = new List<MeshInstance3D>();
        CollectMeshes(buildingsNode, meshes);

        var collidersRoot = EnsureCollidersRoot(buildingsNode, sceneRoot);

        foreach (var meshInstance in meshes)
        {
            if (TryFindExistingCollider(meshInstance, out var existingColliderOwner))
            {
                if (IsAutoCollider(existingColliderOwner) && !collidersRoot.IsAncestorOf(existingColliderOwner))
                {
                    GD.Print($"[BuildingColliders] Removing stale auto collider: {existingColliderOwner.GetPath()}");
                    existingColliderOwner.QueueFree();
                }
                else
                {
                    GD.Print($"[BuildingColliders] Skipped (existing collider): {meshInstance.GetPath()} -> {existingColliderOwner.GetPath()}");
                    skipped++;
                    continue;
                }
            }

            if (HasAutoColliderForMesh(collidersRoot, meshInstance))
            {
                GD.Print($"[BuildingColliders] Skipped (auto collider exists): {meshInstance.GetPath()}");
                skipped++;
                continue;
            }

            var mesh = meshInstance.Mesh;
            if (mesh == null)
            {
                failed++;
                GD.PrintErr($"[BuildingColliders] Mesh is null: {meshInstance.GetPath()}");
                continue;
            }

            Shape3D shape;
            try
            {
                shape = mesh.CreateTrimeshShape();
            }
            catch
            {
                failed++;
                GD.PrintErr($"[BuildingColliders] Failed to create trimesh: {meshInstance.GetPath()}");
                continue;
            }

            var body = new StaticBody3D
            {
                Name = MakeUniqueName(collidersRoot, $"AutoColliderBody_{meshInstance.Name}"),
                CollisionLayer = CollisionLayer,
                CollisionMask = CollisionMask
            };
            body.SetMeta("source_path", meshInstance.GetPath());
            body.GlobalTransform = meshInstance.GlobalTransform;

            var collider = new CollisionShape3D
            {
                Name = "AutoColliderShape",
                Shape = shape
            };

            collidersRoot.AddChild(body);
            body.AddChild(collider);
            body.Owner = sceneRoot;
            collider.Owner = sceneRoot;

            processed++;
        }

        GD.Print($"[BuildingColliders] Done. Processed: {processed}, Skipped: {skipped}, Failed: {failed}.");
    }

    private Node? FindBuildingsNode(Node sceneRoot)
    {
        if (BuildingsPath != null && !BuildingsPath.IsEmpty)
        {
            var byPath = sceneRoot.GetNodeOrNull<Node>(BuildingsPath);
            if (byPath != null)
            {
                return byPath;
            }
        }

        return sceneRoot.FindChild("Buildings", true, false);
    }

    private static void CollectMeshes(Node root, List<MeshInstance3D> result)
    {
        foreach (var child in root.GetChildren())
        {
            if (child is MeshInstance3D meshInstance)
            {
                result.Add(meshInstance);
            }

            CollectMeshes(child, result);
        }
    }

    private static bool TryFindExistingCollider(Node node, out Node colliderOwner)
    {
        if (TryFindColliderInDescendants(node, out colliderOwner))
        {
            return true;
        }

        var current = node.GetParent();
        while (current != null)
        {
            if (current is StaticBody3D body && HasCollisionShapeChild(body))
            {
                colliderOwner = body;
                return true;
            }

            current = current.GetParent();
        }

        colliderOwner = null!;
        return false;
    }

    private static bool TryFindColliderInDescendants(Node node, out Node colliderOwner)
    {
        if (node is StaticBody3D body && HasCollisionShapeChild(body))
        {
            colliderOwner = body;
            return true;
        }

        foreach (var child in node.GetChildren())
        {
            if (TryFindColliderInDescendants(child, out colliderOwner))
            {
                return true;
            }
        }

        colliderOwner = null!;
        return false;
    }

    private static bool HasCollisionShapeChild(StaticBody3D body)
    {
        foreach (var child in body.GetChildren())
        {
            if (child is CollisionShape3D)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsAutoCollider(Node node)
    {
        return node is StaticBody3D && node.Name.ToString().StartsWith("AutoColliderBody");
    }

    private static Node3D EnsureCollidersRoot(Node buildingsNode, Node sceneRoot)
    {
        var existing = buildingsNode.GetNodeOrNull<Node3D>("AutoColliders");
        if (existing != null)
        {
            return existing;
        }

        var created = new Node3D
        {
            Name = "AutoColliders"
        };
        buildingsNode.AddChild(created);
        created.Owner = sceneRoot;
        return created;
    }

    private static bool HasAutoColliderForMesh(Node collidersRoot, MeshInstance3D meshInstance)
    {
        var meshPath = meshInstance.GetPath();
        foreach (var child in collidersRoot.GetChildren())
        {
            if (child is StaticBody3D body)
            {
                if (body.HasMeta("source_path") && body.GetMeta("source_path").AsString() == meshPath)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static string MakeUniqueName(Node parent, string baseName)
    {
        var used = new HashSet<string>();
        foreach (var child in parent.GetChildren())
        {
            used.Add(child.Name);
        }

        if (!used.Contains(baseName))
        {
            return baseName;
        }

        int suffix = 2;
        while (true)
        {
            var candidate = $"{baseName}_{suffix}";
            if (!used.Contains(candidate))
            {
                return candidate;
            }

            suffix++;
        }
    }
}
