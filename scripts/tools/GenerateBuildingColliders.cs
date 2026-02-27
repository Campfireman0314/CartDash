using Godot;
using System.Collections.Generic;

namespace Tools;

[Tool]
public partial class GenerateBuildingColliders : EditorScript
{
    [Export] public NodePath BuildingsPath { get; set; } = "Buildings";
    [Export] public uint CollisionLayer { get; set; } = 1;
    [Export] public uint CollisionMask { get; set; } = 1;

    public override void _Run()
    {
        var editorInterface = GetEditorInterface();
        if (editorInterface == null)
        {
            GD.PrintErr("[GenerateBuildingColliders] EditorInterface is null.");
            return;
        }

        var sceneRoot = editorInterface.GetEditedSceneRoot();
        if (sceneRoot == null)
        {
            GD.PrintErr("[GenerateBuildingColliders] No scene is currently opened in the editor.");
            return;
        }

        var buildingsNode = FindBuildingsNode(sceneRoot);
        if (buildingsNode == null)
        {
            GD.PrintErr($"[GenerateBuildingColliders] Buildings node not found. Path: '{BuildingsPath}'.");
            return;
        }

        int processed = 0;
        int skipped = 0;
        int failed = 0;

        var meshes = new List<MeshInstance3D>();
        CollectMeshes(buildingsNode, meshes);

        foreach (var meshInstance in meshes)
        {
            if (HasColliderNearby(meshInstance))
            {
                skipped++;
                continue;
            }

            var mesh = meshInstance.Mesh;
            if (mesh == null)
            {
                failed++;
                GD.PrintErr($"[GenerateBuildingColliders] Mesh is null: {meshInstance.GetPath()}");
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
                GD.PrintErr($"[GenerateBuildingColliders] Failed to create trimesh: {meshInstance.GetPath()}");
                continue;
            }

            var body = new StaticBody3D
            {
                Name = "AutoColliderBody",
                CollisionLayer = CollisionLayer,
                CollisionMask = CollisionMask,
                Owner = sceneRoot
            };

            var collider = new CollisionShape3D
            {
                Name = "AutoColliderShape",
                Shape = shape,
                Owner = sceneRoot
            };

            meshInstance.AddChild(body);
            body.AddChild(collider);

            processed++;
        }

        GD.Print($"[GenerateBuildingColliders] Done. Processed: {processed}, Skipped: {skipped}, Failed: {failed}.");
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

    private static bool HasColliderNearby(Node node)
    {
        if (HasStaticBodyWithCollision(node))
        {
            return true;
        }

        var current = node.GetParent();
        while (current != null)
        {
            if (HasStaticBodyWithCollision(current))
            {
                return true;
            }

            current = current.GetParent();
        }

        return false;
    }

    private static bool HasStaticBodyWithCollision(Node node)
    {
        if (node is StaticBody3D body)
        {
            foreach (var child in body.GetChildren())
            {
                if (child is CollisionShape3D)
                {
                    return true;
                }
            }
        }

        foreach (var child in node.GetChildren())
        {
            if (HasStaticBodyWithCollision(child))
            {
                return true;
            }
        }

        return false;
    }
}
