using UnityEngine;

public sealed class PrototypeHud : MonoBehaviour
{
    private ShipMotor ship;
    private VoyageView view;
    private FirstVoyageLoop voyage;
    private int finger = -1;
    private Vector2 input;
    private bool started;
    private GUIStyle text, button;
    private readonly Rect stick = new Rect(24, 344, 172, 172);
    private float Scale => Mathf.Min(Screen.safeArea.height / 540f, Screen.safeArea.width / 820f);
    private Vector2 Origin => new Vector2(Screen.safeArea.x, Screen.height - Screen.safeArea.yMax);

    private void Start()
    {
        ship = transform.parent.Find("Player Ship").GetComponent<ShipMotor>();
        voyage = transform.parent.GetComponent<FirstVoyageLoop>();
        view = transform.parent.GetComponentInChildren<VoyageView>();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused || !ship) return;
        finger = -1;
        input = Vector2.zero;
        ship.SetInput(0, 0);
        if (!ship.IsAnchored) ship.ToggleAnchor();
    }

    private void Anchor()
    {
        ship.ToggleAnchor();
        voyage.Click();
    }

    private void Update()
    {
        if (!started || Scale <= 0) return;
        if (Input.GetKeyDown(KeyCode.Space)) Anchor();
        if (Input.touchCount == 0) finger = -1;
        if (finger < 0) input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            Vector2 point = (new Vector2(t.position.x, Screen.height - t.position.y) - Origin) / Scale;
            if (finger < 0 && t.phase == TouchPhase.Began && stick.Contains(point)) finger = t.fingerId;
            if (t.fingerId != finger) continue;
            input = Vector2.ClampMagnitude((point - stick.center) / 64f, 1);
            input.y *= -1;
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                finger = -1;
                input = Vector2.zero;
            }
        }
        ship.SetInput(Mathf.Abs(input.y) < .15f ? 0 : input.y, input.x);
    }

    private void OnGUI()
    {
        if (!ship || Scale <= 0) return;
        text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 19, normal = { textColor = Color.white } };
        button ??= new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold };
        var old = GUI.matrix;
        view.Paint();
        GUI.matrix = Matrix4x4.TRS(Origin, Quaternion.identity, Vector3.one * Scale);
        float w = Screen.safeArea.width / Scale;
        if (!started)
        {
            GUI.Box(new Rect(w/2-300, 118, 600, 304), "");
            GUI.Label(new Rect(w/2-250, 145, 500, 60), "Ч Ё Р Н А Я   К А Р Т А   ·   0.1.1", text);
            GUI.Label(new Rect(w/2-290, 210, 580, 94), "Веди корабль к сундуку и вернись за наградой.\nВверх и вниз — ход, в стороны — поворот.\nЯкорь остановит корабль.", text);
            if (GUI.Button(new Rect(w/2-122, 325, 244, 64), "Выйти в море", button))
            {
                started = true;
                voyage.Click();
                if (ship.IsAnchored) ship.ToggleAnchor();
            }
        }
        else
        {
            Voyage v = voyage.State;
            Vector3 course = voyage.Course;
            float angle = Vector3.SignedAngle(ship.transform.forward, course, Vector3.up);
            string helm = Mathf.Abs(angle) < 9 ? "прямо" : (angle > 0 ? "вправо " : "влево ") + $"{Mathf.Abs(angle):0}°";
            string goal = v.Cargo ? "В гавань" : "К сундуку";
            GUI.Box(new Rect(12, 12, w-24, 78), "");
            GUI.Label(new Rect(14, 14, 210, 72), $"Золото {v.Coins} • Паруса {v.Level}/3\nХод  {Mathf.Abs(ship.Speed):0.0}", text);
            GUI.Label(new Rect(225, 14, w-460, 72), $"{goal}  {course.magnitude:0} м  •  {helm}\n" +
                (v.CanUpgrade ? "Гавань • доступно улучшение" : ship.IsAnchored ? "Корабль на якоре" :
                v.Level == 3 ? "Все паруса улучшены" : v.Cargo ? "Сундук на борту" : "Подойди к сундуку"), text);
            if (v.CanUpgrade && GUI.Button(new Rect(w-230, 20, 208, 60), "Паруса +1,5 м/с\n1 золото", button)) voyage.BuyUpgrade();
            if (GUI.Button(new Rect(w-160, 102, 144, 52), view.ShowingChart ? "Вид 3D" : "Карта", button)) view.Toggle();
            GUI.Box(stick, "");
            GUI.Box(new Rect(stick.center.x + input.x*60-26, stick.center.y - input.y*60-26, 52, 52), "");
            if (GUI.Button(new Rect(w-208, 436, 184, 80), ship.IsAnchored ? "Снять якорь" : "Якорь", button)) Anchor();
        }
        GUI.matrix = old;
    }
}
