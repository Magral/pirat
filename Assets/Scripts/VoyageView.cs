using UnityEngine;
using UnityEngine.Rendering;

// Keep one complete frame for IMGUI, independent of the Android swapchain.
public sealed class VoyageView : MonoBehaviour
{
    private Camera scene;
    private RenderTexture frame;
    private int lastFrame = -100;
    private bool chart;
    private Transform[] obstacles;
    private Transform treasure;
    private Transform player;
    private int width, height;

    public bool ShowingChart => chart || !frame || !frame.IsCreated() || Time.frameCount - lastFrame > 2;

    private void Awake()
    {
        scene = GetComponent<Camera>();
        player = transform.parent.GetComponentInChildren<ShipMotor>().transform;
        var land = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in transform.parent)
        {
            if (child.gameObject.layer == ShipMotor.ObstacleLayer) land.Add(child);
            if (child.name.StartsWith("Treasure Chest")) treasure = child;
        }
        obstacles = land.ToArray();
        Resize();
    }

    private void OnEnable() => RenderPipelineManager.endCameraRendering += Rendered;
    private void OnDisable()
    {
        RenderPipelineManager.endCameraRendering -= Rendered;
        Release();
    }

    private void Rendered(ScriptableRenderContext context, Camera camera)
    {
        if (camera == scene) lastFrame = Time.frameCount;
    }

    private void Update()
    {
        if (!chart && (width != Screen.width || height != Screen.height || !frame || !frame.IsCreated()))
            Resize();
    }

    private void Release()
    {
        if (scene) scene.targetTexture = null;
        if (!frame) return;
        frame.Release();
        Destroy(frame);
        frame = null;
    }

    private void Resize()
    {
        Release();
        width = Screen.width;
        height = Screen.height;
        lastFrame = -100;
        float scale = Mathf.Min(1, 1600f / Mathf.Max(width, height, 1));
        frame = new RenderTexture(Mathf.Max(1, Mathf.RoundToInt(width * scale)),
            Mathf.Max(1, Mathf.RoundToInt(height * scale)), 24, RenderTextureFormat.ARGB32);
        if (!frame.Create()) { chart = true; return; }
        scene.targetTexture = frame;
    }

    public void Toggle()
    {
        chart = !ShowingChart;
        if (!chart) Resize();
    }

    private static void Fill(Rect area, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
    }

    public void Paint()
    {
        if (Event.current.type != EventType.Repaint) return;
        var screen = new Rect(0, 0, Screen.width, Screen.height);
        if (!ShowingChart)
        {
            GUI.DrawTexture(screen, frame, ScaleMode.StretchToFill, false);
            return;
        }

        // North-up chart uses the actual world positions and live voyage state.
        Color previous = GUI.color;
        Fill(screen, new Color(.035f,.18f,.25f));
        float unit = Screen.height / 52f;
        Vector2 Project(Vector3 p) => screen.center + new Vector2(p.x-player.position.x, player.position.z-p.z)*unit;
        void Mark(Vector2 center, float w, float h, Color color)
        {
            Vector2 size = new Vector2(w,h)*unit;
            Fill(new Rect(center-size*.5f, size), color);
        }
        Mark(Project(Vector3.zero),60,60,new Color(.05f,.37f,.46f));
        for (int i = -30; i <= 30; i += 5)
        {
            Color line = new Color(.55f,.89f,.9f,.17f);
            Mark(Project(new Vector3(i,0,0)),.08f,60,line);
            Mark(Project(new Vector3(0,0,i)),60,.08f,line);
        }
        var gold = new Color(1,.74f,.22f);
        foreach (var item in obstacles)
        {
            Vector3 size = item.localScale;
            Vector2 p = Project(item.position);
            bool dock = size.y < .5f;
            Mark(p,size.x,size.z,dock ? new Color(.58f,.32f,.15f) : new Color(.94f,.82f,.54f));
            if (!dock) Mark(p,size.x*.8f,size.z*.8f,new Color(.13f,.46f,.28f));
        }
        GUI.color = Color.white;
        GUI.Label(new Rect(Project(Vector3.zero)+new Vector2(-34,24),new Vector2(98,28)),"Гавань");
        if (treasure && treasure.gameObject.activeSelf)
        {
            Vector2 p = Project(treasure.position);
            Mark(p,2.4f,1.9f,gold);
            Mark(p,1.7f,.45f,Color.black);
        }
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(player.eulerAngles.y, screen.center);
        Mark(screen.center,1.8f,3.3f,new Color(.27f,.12f,.06f));
        Mark(screen.center,1.2f,2.5f,Color.white);
        Mark(screen.center-Vector2.up*unit*1.9f,.7f,1.25f,gold);
        GUI.matrix = matrix;
        GUI.color = previous;
    }
}
