using UnityEngine;

/// <summary>Minimal touch controls drawn with IMGUI so the prototype has no package dependency.</summary>
public sealed class PrototypeHud : MonoBehaviour
{
    private ShipMotor ship;
    private FirstVoyageLoop voyage;
    private int steeringFinger = -1;
    private float throttle;
    private float rudder;
    private Rect stickRect;
    private Rect anchorRect;
    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;

    private void Start()
    {
        if (transform.parent == null) return;
        ship = transform.parent.Find("Player Ship")?.GetComponent<ShipMotor>();
        voyage = transform.parent.GetComponent<FirstVoyageLoop>();
    }

    private void Update()
    {
        if (ship == null) return;
        ReadKeyboard();
        ReadTouch();
        ship.SetInput(throttle, rudder);
    }

    private void ReadKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.Space)) ship.ToggleAnchor();
        if (steeringFinger < 0)
        {
            throttle = Input.GetAxisRaw("Vertical");
            rudder = Input.GetAxisRaw("Horizontal");
        }
    }

    private void ReadTouch()
    {
        stickRect = new Rect(24f, Screen.height - 185f, 150f, 150f);
        anchorRect = new Rect(Screen.width - 156f, Screen.height - 96f, 132f, 64f);
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 guiPoint = new Vector2(touch.position.x, Screen.height - touch.position.y);
            if (touch.phase == TouchPhase.Began && stickRect.Contains(guiPoint)) steeringFinger = touch.fingerId;
            if (touch.fingerId == steeringFinger)
            {
                Vector2 center = new Vector2(stickRect.center.x, stickRect.center.y);
                Vector2 offset = Vector2.ClampMagnitude((guiPoint - center) / (stickRect.width * 0.42f), 1f);
                rudder = offset.x;
                throttle = offset.y < -0.18f ? -offset.y : 0f;
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    steeringFinger = -1;
                    throttle = 0f;
                    rudder = 0f;
                }
            }
        }
    }

    private void OnGUI()
    {
        if (ship == null) return;
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
        }
        stickRect = new Rect(24f, Screen.height - 185f, 150f, 150f);
        anchorRect = new Rect(Screen.width - 156f, Screen.height - 96f, 132f, 64f);
        GUI.Label(new Rect(20f, 18f, 240f, 36f), $"СКОРОСТЬ  {Mathf.Abs(ship.Speed):0.0}", labelStyle);
        if (voyage != null)
        {
            GUI.Label(new Rect(20f, 48f, Mathf.Max(250f, Screen.width - 40f), 32f), voyage.Status, labelStyle);
            GUI.Label(new Rect(20f, 78f, 200f, 30f), $"ЗОЛОТО  {voyage.Coins}", labelStyle);
        }

        Color old = GUI.color;
        GUI.color = new Color(0.08f, 0.15f, 0.18f, 0.62f);
        GUI.Box(stickRect, "");
        GUI.color = old;
        GUI.Label(new Rect(stickRect.x + 29f, stickRect.y + 48f, 100f, 42f), "КУРС / ХОД", labelStyle);
        if (GUI.Button(anchorRect, ship.IsAnchored ? "СНЯТЬСЯ" : "ЯКОРЬ", buttonStyle)) ship.ToggleAnchor();
        if (voyage != null && voyage.CanUpgrade && GUI.Button(new Rect(Screen.width - 230f, 18f, 210f, 58f), "УЛУЧШИТЬ КОРАБЛЬ", buttonStyle))
            voyage.BuyUpgrade();
    }
}
