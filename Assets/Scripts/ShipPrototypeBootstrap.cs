using UnityEngine;

/// <summary>Creates a small playable test scene without requiring imported art assets.</summary>
public sealed class ShipPrototypeBootstrap : MonoBehaviour
{
    [SerializeField] private bool buildOnStart = true;
    [SerializeField] private Material seaMaterial;
    [SerializeField] private Material hullMaterial;
    [SerializeField] private Material deckMaterial;
    [SerializeField] private Material sailMaterial;

    private void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        if (buildOnStart) Build();
    }

    [ContextMenu("Build prototype scene")]
    public void Build()
    {
        if (transform.childCount > 0) return;
        CreateLighting();
        CreateSea();
        CreateIsland(new Vector3(12f, 0f, 9f), new Vector3(8f, 1.2f, 7f));
        CreateIsland(new Vector3(-13f, 0f, -10f), new Vector3(6f, 1f, 8f));
        CreateShip();
        CreateVoyageLoop();
        CreateCamera();
        CreateHud();
    }

    private void CreateLighting()
    {
        RenderSettings.ambientLight = new Color(0.58f, 0.67f, 0.72f);
        var lightObject = new GameObject("Sun — soft afternoon light");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.35f;
        light.shadows = LightShadows.Soft;
    }

    private void CreateSea()
    {
        var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sea.name = "Sea — prototype surface";
        sea.transform.SetParent(transform, false);
        sea.transform.localScale = new Vector3(12f, 1f, 12f);
        sea.GetComponent<Renderer>().sharedMaterial = GetMaterial(seaMaterial, new Color(0.08f, 0.38f, 0.49f), 0.25f);
    }

    private void CreateIsland(Vector3 position, Vector3 scale)
    {
        var island = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        island.name = "Island — placeholder";
        island.transform.SetParent(transform, false);
        island.transform.position = position;
        island.transform.localScale = scale;
        island.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.29f, 0.42f, 0.27f), 0.05f);

        var sand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        sand.name = "Sandy shore";
        sand.transform.SetParent(island.transform, false);
        sand.transform.localPosition = new Vector3(0f, 0.52f, 0f);
        sand.transform.localScale = new Vector3(0.78f, 0.16f, 0.78f);
        sand.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.72f, 0.61f, 0.39f), 0f);

        for (int i = 0; i < 4; i++)
        {
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Palm/rock silhouette";
            rock.transform.SetParent(island.transform, false);
            float angle = i * 1.57f + 0.3f;
            rock.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.28f, 0.72f, Mathf.Sin(angle) * 0.25f);
            rock.transform.localScale = new Vector3(0.12f, 0.24f + 0.04f * i, 0.12f);
            rock.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.13f, 0.29f, 0.2f), 0f);
            Destroy(rock.GetComponent<Collider>());
        }
    }

    private void CreateShip()
    {
        var ship = new GameObject("Player Ship");
        ship.transform.SetParent(transform, false);
        ship.transform.position = new Vector3(0f, 0.5f, 0f);
        ship.AddComponent<Rigidbody>().isKinematic = true;
        ship.AddComponent<CapsuleCollider>().radius = 0.9f;
        ship.GetComponent<CapsuleCollider>().height = 3.8f;
        ship.GetComponent<CapsuleCollider>().direction = 2;
        ship.AddComponent<ShipMotor>();

        var hull = CreatePart(PrimitiveType.Capsule, "Hull", ship.transform,
            new Vector3(0f, 0f, 0f), new Vector3(1f, 0.55f, 2.3f),
            GetMaterial(hullMaterial, new Color(0.29f, 0.15f, 0.09f), 0.05f));
        hull.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        CreatePart(PrimitiveType.Cube, "Deck", ship.transform,
            new Vector3(0f, 0.33f, 0f), new Vector3(0.78f, 0.12f, 1.5f),
            GetMaterial(deckMaterial, new Color(0.58f, 0.39f, 0.2f), 0f));
        CreatePart(PrimitiveType.Cylinder, "Mast", ship.transform,
            new Vector3(0f, 1.35f, 0.15f), new Vector3(0.07f, 1.1f, 0.07f),
            MakeMaterial(new Color(0.35f, 0.22f, 0.11f), 0f));
        CreatePart(PrimitiveType.Cube, "Sail", ship.transform,
            new Vector3(0f, 1.35f, 0.18f), new Vector3(0.05f, 0.82f, 0.78f),
            GetMaterial(sailMaterial, new Color(0.86f, 0.79f, 0.59f), 0f));
        CreatePart(PrimitiveType.Cube, "Bowsprit", ship.transform,
            new Vector3(0f, 0.1f, 1.35f), new Vector3(0.12f, 0.12f, 0.65f),
            MakeMaterial(new Color(0.38f, 0.24f, 0.12f), 0f));
    }

    private GameObject CreatePart(PrimitiveType type, string partName, Transform parent,
        Vector3 position, Vector3 scale, Material material)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Destroy(part.GetComponent<Collider>());
        return part;
    }

    private void CreateCamera()
    {
        var cameraObject = new GameObject("Isometric Camera");
        cameraObject.transform.SetParent(transform, false);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 11f;
        camera.backgroundColor = new Color(0.08f, 0.29f, 0.38f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
        var rig = cameraObject.AddComponent<IsometricFollowCamera>();
        rig.SetTarget(transform.Find("Player Ship"));
    }

    private void CreateHud()
    {
        var hud = new GameObject("Mobile Controls");
        hud.transform.SetParent(transform, false);
        hud.AddComponent<PrototypeHud>();
    }

    private void CreateVoyageLoop()
    {
        var dock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dock.name = "Pirate Harbor — dock marker";
        dock.transform.SetParent(transform, false);
        dock.transform.position = new Vector3(-0.5f, 0.08f, -0.5f);
        dock.transform.localScale = new Vector3(5f, 0.16f, 5f);
        dock.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.42f, 0.27f, 0.14f), 0f);
        Destroy(dock.GetComponent<Collider>());

        var chest = new GameObject("Treasure Chest — voyage goal");
        chest.transform.SetParent(transform, false);
        chest.transform.position = new Vector3(7.5f, 0.45f, 5.2f);
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Chest";
        box.transform.SetParent(chest.transform, false);
        box.transform.localScale = new Vector3(0.9f, 0.55f, 0.65f);
        box.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.38f, 0.19f, 0.08f), 0f);
        Destroy(box.GetComponent<Collider>());
        var gold = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        gold.name = "Treasure glint";
        gold.transform.SetParent(chest.transform, false);
        gold.transform.localPosition = new Vector3(0f, 0.48f, 0f);
        gold.transform.localScale = Vector3.one * 0.25f;
        gold.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(1f, 0.68f, 0.12f), 0.5f);
        Destroy(gold.GetComponent<Collider>());

        var voyage = gameObject.AddComponent<FirstVoyageLoop>();
        voyage.Initialize(transform.Find("Player Ship").GetComponent<ShipMotor>(), chest.transform, Vector3.zero);
    }

    private Material GetMaterial(Material material, Color color, float smoothness)
    {
        return material != null ? material : MakeMaterial(color, smoothness);
    }

    private Material MakeMaterial(Color color, float smoothness)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        return material;
    }
}
