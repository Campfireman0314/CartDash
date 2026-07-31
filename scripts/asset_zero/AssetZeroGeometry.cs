using Godot;

namespace CartDash.AssetZero;

public static class AssetZeroGeometry
{
    public static Node3D Build(Shader shader, out OmniLight3D cartBulb)
    {
        var root = new Node3D { Name = "ProceduralAssetZero" };
        BuildStreet(root, shader);
        BuildGate(root, shader);
        BuildStreetFurniture(root, shader);
        BuildVendorPitch(root, shader, out cartBulb);
        return root;
    }

    private static void BuildStreet(Node3D root, Shader shader)
    {
        ShaderMaterial asphalt = Material(shader, new Color("333638"), 0.18f, 0.018f);
        ShaderMaterial pavement = Material(shader, new Color("95968f"), 0.24f, 0.020f);
        ShaderMaterial curb = Material(shader, new Color("aaa89f"), 0.20f, 0.018f);
        ShaderMaterial seam = Material(shader, new Color("85867f"), 0.12f, 0.010f);
        ShaderMaterial paint = Material(shader, new Color("c3bda7"), 0.12f, 0.012f);
        ShaderMaterial wall = Material(shader, new Color("8f918d"), 0.28f, 0.022f);
        ShaderMaterial windows = Material(shader, new Color("536269"), 0.34f, 0.020f);

        AddBox(root, "Asphalt", new Vector3(0.0f, -0.18f, 0.0f), new Vector3(15.0f, 0.35f, 70.0f), asphalt);
        AddBox(root, "Sidewalk", new Vector3(10.7f, 0.02f, 0.0f), new Vector3(6.2f, 0.24f, 70.0f), pavement);
        AddBox(root, "Curb", new Vector3(7.67f, 0.13f, 0.0f), new Vector3(0.28f, 0.35f, 70.0f), curb);

        for (int z = -34; z <= 34; z += 2)
        {
            AddBox(root, "TileJoint", new Vector3(10.75f, 0.151f, z), new Vector3(5.75f, 0.012f, 0.035f), seam);
        }

        for (float x = 8.8f; x <= 12.8f; x += 1.35f)
        {
            AddBox(root, "TileJointLong", new Vector3(x, 0.152f, 0.0f), new Vector3(0.035f, 0.012f, 69.5f), seam);
        }

        for (int z = -28; z <= 28; z += 8)
        {
            AddBox(root, "LaneMark", new Vector3(-2.0f, 0.012f, z), new Vector3(0.16f, 0.025f, 4.2f), paint);
        }

        for (int x = -6; x <= 6; x += 2)
        {
            AddBox(root, "Crossing", new Vector3(x, 0.018f, 11.0f), new Vector3(1.15f, 0.028f, 4.6f), paint);
        }

        AddBox(root, "CampusWallNorth", new Vector3(14.25f, 1.65f, -22.0f), new Vector3(0.65f, 3.3f, 26.0f), wall);
        AddBox(root, "CampusWallSouth", new Vector3(14.25f, 1.65f, 22.0f), new Vector3(0.65f, 3.3f, 26.0f), wall);
        AddBox(root, "CampusDrive", new Vector3(22.0f, 0.01f, 0.0f), new Vector3(15.0f, 0.18f, 13.0f), asphalt);

        AddBuilding(root, shader, new Vector3(26.0f, 7.0f, -22.0f), new Vector3(17.0f, 14.0f, 22.0f), wall, windows);
        AddBuilding(root, shader, new Vector3(29.0f, 5.0f, 23.0f), new Vector3(12.0f, 10.0f, 19.0f), wall, windows);
        AddBuilding(root, shader, new Vector3(-19.0f, 4.5f, -18.0f), new Vector3(17.0f, 9.0f, 28.0f), Material(shader, new Color("858986"), 0.30f, 0.020f), windows);
    }

    private static void AddBuilding(Node3D root, Shader shader, Vector3 position, Vector3 size, Material body, Material windows)
    {
        AddBox(root, "LowPolyBuilding", position, size, body);
        float faceX = position.X - size.X * 0.505f;
        int floors = Mathf.Max(2, Mathf.FloorToInt(size.Y / 2.4f));
        int bays = Mathf.Max(2, Mathf.FloorToInt(size.Z / 3.0f));
        for (int floor = 0; floor < floors; floor++)
        {
            for (int bay = 0; bay < bays; bay++)
            {
                float y = position.Y - size.Y * 0.5f + 1.35f + floor * 2.25f;
                float z = position.Z - size.Z * 0.5f + 1.7f + bay * 3.0f;
                AddBox(root, "WindowPatch", new Vector3(faceX, y, z), new Vector3(0.06f, 1.05f, 1.65f), windows);
            }
        }
    }

    private static void BuildGate(Node3D root, Shader shader)
    {
        ShaderMaterial concrete = Material(shader, new Color("9c9b94"), 0.25f, 0.020f);
        ShaderMaterial navy = Material(shader, new Color("31434d"), 0.30f, 0.020f);
        ShaderMaterial glass = Material(shader, new Color("627278"), 0.32f, 0.018f);
        ShaderMaterial barrier = Material(shader, new Color("c9b03c"), 0.18f, 0.016f);
        ShaderMaterial signRed = Material(shader, new Color("954438"), 0.20f, 0.016f);

        AddBox(root, "GatePillarNorth", new Vector3(14.4f, 2.9f, -7.4f), new Vector3(1.3f, 5.8f, 1.3f), concrete);
        AddBox(root, "GatePillarSouth", new Vector3(14.4f, 2.9f, 7.4f), new Vector3(1.3f, 5.8f, 1.3f), concrete);
        AddBox(root, "GateHeader", new Vector3(14.4f, 5.45f, 0.0f), new Vector3(1.25f, 0.75f, 16.0f), navy);

        AddBox(root, "GuardBooth", new Vector3(18.3f, 1.25f, -4.8f), new Vector3(3.1f, 2.5f, 3.5f), concrete);
        AddBox(root, "BoothGlassRoad", new Vector3(16.72f, 1.45f, -4.8f), new Vector3(0.08f, 1.1f, 2.0f), glass);
        AddBox(root, "BoothGlassGate", new Vector3(18.3f, 1.45f, -3.02f), new Vector3(1.9f, 1.1f, 0.08f), glass);
        AddBox(root, "BoothRoof", new Vector3(18.3f, 2.65f, -4.8f), new Vector3(3.5f, 0.22f, 3.9f), navy);

        AddBox(root, "BarrierPost", new Vector3(16.4f, 0.85f, 2.8f), new Vector3(0.55f, 1.7f, 0.55f), navy);
        Node3D arm = AddBox(root, "BarrierArm", new Vector3(16.4f, 1.55f, 0.2f), new Vector3(0.24f, 0.18f, 5.7f), barrier);
        arm.RotationDegrees = new Vector3(0.0f, 0.0f, -2.0f);
        AddBox(root, "BadgeReader", new Vector3(15.7f, 1.05f, -1.9f), new Vector3(0.45f, 1.6f, 0.45f), navy);
        AddBox(root, "BadgePatch", new Vector3(15.45f, 1.35f, -1.9f), new Vector3(0.08f, 0.38f, 0.28f), signRed);

        AddBox(root, "FictionalInfoScreen", new Vector3(13.88f, 2.15f, -12.0f), new Vector3(0.08f, 2.4f, 4.4f), navy);
        AddBox(root, "ScreenPatchA", new Vector3(13.82f, 2.35f, -12.5f), new Vector3(0.05f, 0.42f, 2.7f), barrier);
        AddBox(root, "ScreenPatchB", new Vector3(13.81f, 1.65f, -11.7f), new Vector3(0.05f, 0.26f, 2.1f), concrete);
    }

    private static void BuildStreetFurniture(Node3D root, Shader shader)
    {
        ShaderMaterial darkMetal = Material(shader, new Color("42494a"), 0.25f, 0.020f);
        ShaderMaterial plastic = Material(shader, new Color("78867a"), 0.28f, 0.022f);
        ShaderMaterial fadedBlue = Material(shader, new Color("527783"), 0.28f, 0.022f);
        ShaderMaterial cardboard = Material(shader, new Color("987a51"), 0.22f, 0.020f);
        ShaderMaterial tape = Material(shader, new Color("c9b788"), 0.18f, 0.016f);

        for (int z = -27; z <= 29; z += 8)
        {
            AddCylinder(root, "Bollard", new Vector3(7.95f, 0.52f, z), 0.12f, 1.05f, 8, darkMetal);
        }

        AddBox(root, "DeliveryLocker", new Vector3(12.5f, 1.15f, 15.8f), new Vector3(1.2f, 2.3f, 4.2f), fadedBlue);
        for (int y = 0; y < 3; y++)
        {
            for (int z = 0; z < 4; z++)
            {
                AddBox(root, "LockerDoor", new Vector3(11.88f, 0.55f + y * 0.6f, 14.45f + z * 0.87f), new Vector3(0.06f, 0.45f, 0.72f), darkMetal);
            }
        }

        AddBox(root, "TrashBin", new Vector3(11.9f, 0.55f, -17.0f), new Vector3(1.1f, 1.1f, 0.85f), plastic);
        AddBox(root, "DiscardedBox", new Vector3(9.2f, 0.28f, 18.5f), new Vector3(1.2f, 0.55f, 1.0f), cardboard, new Vector3(0.0f, 12.0f, 4.0f));
        AddBox(root, "PackingTape", new Vector3(9.2f, 0.58f, 18.5f), new Vector3(1.24f, 0.08f, 0.2f), tape, new Vector3(0.0f, 12.0f, 4.0f));
    }

    private static void BuildVendorPitch(Node3D root, Shader shader, out OmniLight3D cartBulb)
    {
        ShaderMaterial rustRed = Material(shader, new Color("8b493b"), 0.42f, 0.030f);
        ShaderMaterial wornTeal = Material(shader, new Color("47706e"), 0.38f, 0.028f);
        ShaderMaterial darkMetal = Material(shader, new Color("303638"), 0.28f, 0.020f);
        ShaderMaterial rubber = Material(shader, new Color("202223"), 0.20f, 0.015f);
        ShaderMaterial steel = Material(shader, new Color("8b8e87"), 0.22f, 0.018f);
        ShaderMaterial mustard = Material(shader, new Color("ba8a36"), 0.30f, 0.022f);
        ShaderMaterial cardboard = Material(shader, new Color("95744c"), 0.26f, 0.020f);
        ShaderMaterial egg = Material(shader, new Color("d4c7a0"), 0.18f, 0.016f);
        ShaderMaterial bulb = Material(shader, new Color("f1c776"), 0.12f, 0.010f, new Color("ffb94f"), 2.3f);

        var cart = new Node3D
        {
            Name = "ProjectOwnedVendingTricycle",
            Position = new Vector3(5.65f, 0.36f, 3.7f),
            RotationDegrees = new Vector3(0.0f, -16.0f, 0.0f),
        };
        root.AddChild(cart);

        AddBox(cart, "Chassis", new Vector3(0.0f, 0.38f, 0.2f), new Vector3(1.25f, 0.16f, 2.65f), darkMetal);
        AddBox(cart, "CargoBody", new Vector3(0.0f, 0.82f, 0.45f), new Vector3(1.65f, 0.78f, 1.75f), rustRed);
        AddBox(cart, "Counter", new Vector3(0.0f, 1.28f, 0.42f), new Vector3(1.9f, 0.16f, 1.95f), steel);
        AddBox(cart, "Battery", new Vector3(0.0f, 0.42f, 0.55f), new Vector3(0.78f, 0.48f, 0.85f), darkMetal);
        AddBox(cart, "BatteryTape", new Vector3(0.0f, 0.67f, 0.55f), new Vector3(0.82f, 0.07f, 0.17f), mustard);

        AddCylinder(cart, "RearWheelLeft", new Vector3(-0.91f, 0.35f, 0.55f), 0.42f, 0.18f, 10, rubber, new Vector3(0.0f, 0.0f, 90.0f));
        AddCylinder(cart, "RearHubLeft", new Vector3(-1.01f, 0.35f, 0.55f), 0.16f, 0.20f, 8, steel, new Vector3(0.0f, 0.0f, 90.0f));
        AddCylinder(cart, "RearWheelRight", new Vector3(0.91f, 0.35f, 0.55f), 0.42f, 0.18f, 10, rubber, new Vector3(0.0f, 0.0f, 90.0f));
        AddCylinder(cart, "RearHubRight", new Vector3(1.01f, 0.35f, 0.55f), 0.16f, 0.20f, 8, steel, new Vector3(0.0f, 0.0f, 90.0f));
        AddCylinder(cart, "FrontWheel", new Vector3(0.0f, 0.34f, -1.35f), 0.39f, 0.15f, 10, rubber, new Vector3(0.0f, 0.0f, 90.0f));
        AddCylinder(cart, "FrontFork", new Vector3(0.0f, 0.78f, -1.28f), 0.055f, 0.95f, 6, darkMetal, new Vector3(12.0f, 0.0f, 0.0f));
        AddBox(cart, "Handlebar", new Vector3(0.0f, 1.28f, -1.42f), new Vector3(1.0f, 0.07f, 0.07f), darkMetal);

        AddCylinder(cart, "Burner", new Vector3(-0.42f, 1.42f, 0.30f), 0.38f, 0.16f, 10, darkMetal);
        AddCylinder(cart, "Pan", new Vector3(-0.42f, 1.53f, 0.30f), 0.34f, 0.08f, 12, steel);
        AddCylinder(cart, "SaucePot", new Vector3(0.44f, 1.48f, 0.58f), 0.23f, 0.28f, 8, wornTeal);
        AddBox(cart, "ChoppingBoard", new Vector3(0.42f, 1.40f, -0.10f), new Vector3(0.58f, 0.07f, 0.48f), mustard);

        for (int i = 0; i < 3; i++)
        {
            AddBox(cart, "EggTray", new Vector3(-0.55f + i * 0.22f, 1.42f, 0.86f), new Vector3(0.18f, 0.08f, 0.34f), cardboard);
            AddSphere(cart, "Egg", new Vector3(-0.55f + i * 0.22f, 1.51f, 0.80f), 0.105f, egg);
        }

        AddBox(cart, "Canopy", new Vector3(0.0f, 2.72f, 0.25f), new Vector3(2.18f, 0.10f, 2.35f), wornTeal, new Vector3(0.0f, 0.0f, 2.0f));
        foreach (float x in new[] { -0.88f, 0.88f })
        {
            foreach (float z in new[] { -0.55f, 1.02f })
            {
                AddCylinder(cart, "CanopyPole", new Vector3(x, 2.02f, z), 0.026f, 1.45f, 6, darkMetal);
            }
        }

        AddSphere(cart, "BulbGlobe", new Vector3(-0.18f, 2.42f, -0.05f), 0.14f, bulb);
        AddCylinder(cart, "BulbWire", new Vector3(-0.18f, 2.58f, -0.05f), 0.012f, 0.30f, 5, darkMetal);
        cartBulb = new OmniLight3D
        {
            Name = "WarmWorkingLight",
            Position = new Vector3(-0.18f, 2.39f, -0.05f),
            LightColor = new Color("ffb65c"),
            LightEnergy = 4.2f,
            OmniRange = 8.0f,
            ShadowEnabled = true,
        };
        cart.AddChild(cartBulb);

        AddBox(cart, "LooseFlourBox", new Vector3(0.48f, 0.91f, 0.48f), new Vector3(0.48f, 0.42f, 0.52f), cardboard, new Vector3(1.5f, 8.0f, -4.0f));
        AddCylinder(cart, "GasBottle", new Vector3(-0.53f, 0.85f, 0.45f), 0.18f, 0.64f, 8, wornTeal, new Vector3(2.0f, 0.0f, -3.0f));
        AddBox(cart, "WornSidePatch", new Vector3(-0.84f, 0.87f, 0.55f), new Vector3(0.035f, 0.32f, 0.72f), mustard, new Vector3(5.0f, 0.0f, -2.0f));

        BuildMannequin(root, shader);
        BuildPitchProps(root, shader);
    }

    private static void BuildMannequin(Node3D root, Shader shader)
    {
        ShaderMaterial skin = Material(shader, new Color("b98265"), 0.42f, 0.028f);
        ShaderMaterial jacket = Material(shader, new Color("6c4b46"), 0.44f, 0.030f);
        ShaderMaterial reflective = Material(shader, new Color("b6a84b"), 0.24f, 0.018f);
        ShaderMaterial trousers = Material(shader, new Color("40505b"), 0.38f, 0.026f);
        ShaderMaterial shoes = Material(shader, new Color("282b2b"), 0.25f, 0.018f);

        var person = new Node3D
        {
            Name = "NeutralFacetedProtagonist",
            Position = new Vector3(3.75f, 0.0f, 3.95f),
            RotationDegrees = new Vector3(0.0f, -82.0f, 0.0f),
        };
        root.AddChild(person);

        AddCylinder(person, "Torso", new Vector3(0.0f, 1.28f, 0.0f), 0.31f, 0.88f, 7, jacket);
        AddSphere(person, "Head", new Vector3(0.0f, 1.98f, -0.02f), 0.46f, skin);
        AddBox(person, "ReflectiveStrip", new Vector3(0.0f, 1.32f, -0.31f), new Vector3(0.55f, 0.08f, 0.035f), reflective);

        AddLimb(person, "LeftLeg", new Vector3(-0.17f, 0.60f, 0.02f), new Vector3(7.0f, 0.0f, -3.0f), 0.13f, 0.92f, trousers);
        AddLimb(person, "RightLeg", new Vector3(0.17f, 0.58f, -0.02f), new Vector3(-5.0f, 0.0f, 2.0f), 0.13f, 0.94f, trousers);
        AddBox(person, "LeftShoe", new Vector3(-0.19f, 0.10f, -0.10f), new Vector3(0.25f, 0.16f, 0.45f), shoes);
        AddBox(person, "RightShoe", new Vector3(0.19f, 0.10f, -0.08f), new Vector3(0.25f, 0.16f, 0.45f), shoes);

        AddLimb(person, "LeftArm", new Vector3(-0.38f, 1.35f, -0.20f), new Vector3(58.0f, 5.0f, -10.0f), 0.095f, 0.76f, jacket);
        AddLimb(person, "RightArm", new Vector3(0.36f, 1.34f, -0.18f), new Vector3(61.0f, -4.0f, 9.0f), 0.095f, 0.78f, jacket);
        AddSphere(person, "LeftHand", new Vector3(-0.44f, 1.04f, -0.49f), 0.17f, skin);
        AddSphere(person, "RightHand", new Vector3(0.43f, 1.02f, -0.50f), 0.17f, skin);
    }

    private static void BuildPitchProps(Node3D root, Shader shader)
    {
        ShaderMaterial stoolBlue = Material(shader, new Color("477783"), 0.34f, 0.025f);
        ShaderMaterial stoolRed = Material(shader, new Color("8c5146"), 0.34f, 0.025f);
        ShaderMaterial paper = Material(shader, new Color("c4bda6"), 0.20f, 0.018f);
        ShaderMaterial grease = Material(shader, new Color("5a4b3a"), 0.18f, 0.014f);

        AddCylinder(root, "PlasticStoolBlue", new Vector3(6.8f, 0.28f, 6.55f), 0.27f, 0.52f, 8, stoolBlue);
        AddCylinder(root, "PlasticStoolRed", new Vector3(7.35f, 0.25f, 6.82f), 0.25f, 0.47f, 8, stoolRed, new Vector3(0.0f, 0.0f, 8.0f));
        AddBox(root, "PriceCard", new Vector3(7.0f, 0.52f, 3.4f), new Vector3(0.08f, 0.66f, 0.92f), paper, new Vector3(0.0f, -12.0f, 0.0f));
        AddBox(root, "GreasePatch", new Vector3(6.0f, 0.162f, 4.5f), new Vector3(1.7f, 0.012f, 1.05f), grease, new Vector3(0.0f, 17.0f, 0.0f));
    }

    private static void AddLimb(Node3D parent, string name, Vector3 position, Vector3 rotation, float radius, float height, Material material)
    {
        AddCylinder(parent, name, position, radius, height, 7, material, rotation);
    }

    private static ShaderMaterial Material(Shader shader, Color color, float jitter, float dither, Color? emission = null, float emissionStrength = 0.0f)
    {
        var material = new ShaderMaterial { Shader = shader };
        material.SetShaderParameter("albedo_color", color);
        material.SetShaderParameter("vertex_jitter", jitter);
        material.SetShaderParameter("dither_strength", dither);
        material.SetShaderParameter("emission_color", emission ?? Colors.Black);
        material.SetShaderParameter("emission_strength", emissionStrength);
        return material;
    }

    private static MeshInstance3D AddBox(Node3D parent, string name, Vector3 position, Vector3 size, Material material, Vector3? rotation = null)
    {
        var mesh = new MeshInstance3D
        {
            Name = name,
            Position = position,
            RotationDegrees = rotation ?? Vector3.Zero,
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
        };
        parent.AddChild(mesh);
        return mesh;
    }

    private static MeshInstance3D AddCylinder(Node3D parent, string name, Vector3 position, float radius, float height, int segments, Material material, Vector3? rotation = null)
    {
        var mesh = new MeshInstance3D
        {
            Name = name,
            Position = position,
            RotationDegrees = rotation ?? Vector3.Zero,
            Mesh = new CylinderMesh
            {
                TopRadius = radius,
                BottomRadius = radius,
                Height = height,
                RadialSegments = segments,
                Rings = 1,
            },
            MaterialOverride = material,
        };
        parent.AddChild(mesh);
        return mesh;
    }

    private static MeshInstance3D AddSphere(Node3D parent, string name, Vector3 position, float diameter, Material material)
    {
        var mesh = new MeshInstance3D
        {
            Name = name,
            Position = position,
            Mesh = new SphereMesh
            {
                Radius = diameter * 0.5f,
                Height = diameter,
                RadialSegments = 8,
                Rings = 4,
            },
            MaterialOverride = material,
        };
        parent.AddChild(mesh);
        return mesh;
    }
}
