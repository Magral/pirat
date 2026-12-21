using UnityEngine;

/// <summary>First playable loop: leave harbor, collect treasure, return, buy a ship upgrade.</summary>
public sealed class FirstVoyageLoop : MonoBehaviour
{
    private const string CoinsKey = "black_map_coins";
    private const string UpgradeKey = "black_map_ship_upgrade";
    private ShipMotor ship;
    private Transform chest;
    private Vector3 harborPosition;
    private int coins;
    private int upgradeLevel;
    private bool sailedOut;
    private bool carryingTreasure;
    private bool deliveredThisVisit;

    public int Coins => coins;
    public int UpgradeLevel => upgradeLevel;
    public bool CanUpgrade => ship != null && Vector3.Distance(ship.transform.position, harborPosition) < 5f && coins > 0 && upgradeLevel < 3;
    public string Status { get; private set; } = "ПИРАТСКАЯ ГАВАНЬ — выходи в море";

    public void Initialize(ShipMotor shipMotor, Transform treasureChest, Vector3 harbor)
    {
        ship = shipMotor;
        chest = treasureChest;
        harborPosition = harbor;
        coins = PlayerPrefs.GetInt(CoinsKey, 0);
        upgradeLevel = PlayerPrefs.GetInt(UpgradeKey, 0);
        ship.SetUpgradeLevel(upgradeLevel);
    }

    private void Update()
    {
        if (ship == null || chest == null) return;
        float fromHarbor = Vector3.Distance(ship.transform.position, harborPosition);
        if (!sailedOut && fromHarbor > 5f)
        {
            sailedOut = true;
            deliveredThisVisit = false;
            Status = "ВЫХОД В МОРЕ — найди золотой сундук";
        }

        if (sailedOut && !carryingTreasure && Vector3.Distance(ship.transform.position, chest.position) < 2.8f)
        {
            carryingTreasure = true;
            chest.gameObject.SetActive(false);
            Status = "СОКРОВИЩЕ НА БОРТУ — возвращайся в гавань";
        }

        if (carryingTreasure && fromHarbor < 5f)
        {
            carryingTreasure = false;
            sailedOut = false;
            deliveredThisVisit = true;
            coins++;
            PlayerPrefs.SetInt(CoinsKey, coins);
            PlayerPrefs.Save();
            chest.gameObject.SetActive(true);
            Status = "СОКРОВИЩЕ СДАНО — купи улучшение корабля";
        }

        if (!sailedOut && !carryingTreasure && !deliveredThisVisit && fromHarbor < 5f)
            Status = "ПИРАТСКАЯ ГАВАНЬ — выходи в море";
    }

    public void BuyUpgrade()
    {
        if (!CanUpgrade) return;
        coins--;
        upgradeLevel++;
        ship.SetUpgradeLevel(upgradeLevel);
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.SetInt(UpgradeKey, upgradeLevel);
        PlayerPrefs.Save();
        Status = "КОРАБЛЬ УЛУЧШЕН — можно отправляться снова";
    }
}
