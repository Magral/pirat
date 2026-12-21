using System;
void Check(bool ok, string step)
{
    if (!ok) throw new Exception(step);
}
var game = new Voyage(-1, -3);
Check(game.Level == 0 && game.Coins == 0 && !game.Upgrade(), "initial state");
for (int i = 1; i <= 4; i++)
{
    Check(game.Move(8, 3) == Voyage.Change.None, "outside pickup");
    Check(game.Move(9, 2.5f) == Voyage.Change.Pickup, "pickup");
    Check(game.Move(9, 1) == Voyage.Change.None && !game.Upgrade(), "duplicate pickup");
    Check(game.Move(4, 9) == Voyage.Change.Delivery, "delivery");
    Check(game.Move(0, 9) == Voyage.Change.None && game.Coins == 1, "duplicate payout");
    game.Move(5, 6);
    Check(!game.Upgrade(), "upgrade at sea");
    game.Move(0, 9);
    game = new Voyage(game.Coins, game.Level);
    Check(game.Upgrade() == (i <= 3), "purchase");
    Check(game.Level == Math.Min(i, 3) && game.Coins == (i > 3 ? 1 : 0), "balance");
}
Console.WriteLine("Four voyages passed");
