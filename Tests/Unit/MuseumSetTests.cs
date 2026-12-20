namespace Markwardt.TownSim;

/// <summary>Tests of the sets the scholar pays for.</summary>
internal sealed class MuseumSetTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Handing over the last piece of a set pays it once, with a reward and a counter.</summary>
    [Test]
    public void ACompletedSetPaysOnce()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Arrive("cassius");
        CollectionSet set = game.Services.Catalog.CollectionSets[0];
        long money = game.World.Money;
        int slot = 20;

        foreach (string item in set.Items)
        {
            player.Inventory[slot] = new ItemStack { Item = item, Count = 1 };
            game.Send(player, CommandKind.Donate, number: slot);
            slot++;
        }

        game.World.Total("set_" + set.Id).ShouldBe(1);
        game.World.Total("sets").ShouldBe(1);
        (game.World.Money - money).ShouldBeGreaterThanOrEqualTo(set.Money);
        game.Messages.ShouldContain(message => message.Contains(set.Name));
    }
}
