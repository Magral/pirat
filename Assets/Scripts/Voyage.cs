using System;

public sealed class Voyage
{
    public const int Limit = 3;
    public int Coins { get; private set; }
    public int Level { get; private set; }
    public bool Cargo { get; private set; }
    public bool Docked { get; private set; } = true;
    public bool CanUpgrade => Docked && Coins > 0 && Level < Limit;

    public Voyage(int coins, int level)
    {
        Coins = Math.Max(0, coins);
        Level = Math.Max(0, Math.Min(level, Limit));
    }

    public enum Change { None, Pickup, Delivery }

    public Change Move(float harborDistance, float chestDistance)
    {
        Docked = harborDistance <= 4;
        if (!Docked && !Cargo && chestDistance <= 2.5f)
        {
            Cargo = true;
            return Change.Pickup;
        }
        if (Docked && Cargo)
        {
            Cargo = false;
            if (Coins < int.MaxValue) Coins++;
            return Change.Delivery;
        }
        return Change.None;
    }

    public bool Upgrade()
    {
        if (!CanUpgrade) return false;
        Coins--;
        Level++;
        return true;
    }
}
