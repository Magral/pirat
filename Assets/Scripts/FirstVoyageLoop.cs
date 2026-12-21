using UnityEngine;

public sealed class FirstVoyageLoop : MonoBehaviour
{
    private const string CoinsKey = "black_map_coins";
    private const string UpgradeKey = "black_map_ship_upgrade";
    private ShipMotor ship;
    private Transform chest;
    private Vector3 harbor;
    private AudioSource effects;
    private AudioClip bell;
    private AudioClip click;
    private AudioSource wind;
    public Voyage State { get; private set; }
    public Vector3 Course => Vector3.ProjectOnPlane((State.Cargo ? harbor : chest.position) - ship.transform.position, Vector3.up);

    public void Initialize(ShipMotor motor, Transform treasure, Vector3 home)
    {
        ship = motor;
        chest = treasure;
        harbor = home;
        State = new Voyage(PlayerPrefs.GetInt(CoinsKey), PlayerPrefs.GetInt(UpgradeKey));
        ship.SetUpgradeLevel(State.Level);
        effects = gameObject.AddComponent<AudioSource>();
        bell = Resources.Load<AudioClip>("Bell");
        click = Resources.Load<AudioClip>("Click");
        Loop("Surf", .45f);
        wind = Loop("Wind", 0);
    }

    private AudioSource Loop(string path, float volume)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.clip = Resources.Load<AudioClip>(path);
        source.loop = true;
        source.volume = volume;
        source.Play();
        return source;
    }

    private void Update()
    {
        wind.volume = Mathf.Abs(ship.Speed) / 22f;
        Vector3 p = ship.transform.position;
        p.y = 0;
        var target = chest.position;
        target.y = 0;
        var change = State.Move(Vector3.Distance(p, harbor), Vector3.Distance(p, target));
        if (change == Voyage.Change.None) return;
        chest.gameObject.SetActive(!State.Cargo);
        effects.PlayOneShot(bell);
        if (change == Voyage.Change.Delivery)
        {
            if (!ship.IsAnchored) ship.ToggleAnchor();
            Save();
        }
    }

    public void Click() => effects.PlayOneShot(click);

    public void BuyUpgrade()
    {
        if (!State.Upgrade()) return;
        ship.SetUpgradeLevel(State.Level);
        Save();
        Click();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(CoinsKey, State.Coins);
        PlayerPrefs.SetInt(UpgradeKey, State.Level);
        PlayerPrefs.Save();
    }
}
