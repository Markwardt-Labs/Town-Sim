namespace Markwardt.TownSim;

/// <summary>Tests of finding geodes and having them cracked.</summary>
internal sealed class GeodeTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] finds = ["amethyst", "topaz", "emerald", "ruby", "diamond", "crystal", "gold_ore", "iron_ore", "copper_ore", "coal", "fossil", "ancient_coin", "rune_tablet"];
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell orrin;

    /// <summary>Stands a player beside the stonemason with a geode in hand.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        orrin = game.Meet(player, "orrin");
        game.Hold(player, "geode", 40);
        game.World.Money = 1000;
    }

    /// <summary>The stonemason splits one geode for a fee, instead of taking it as a present.</summary>
    [Test]
    public void OrrinCracksAGeode()
    {
        game.Send(player, CommandKind.Interact, orrin);

        player.Inventory.CountOf("geode").ShouldBe(39);
        game.World.Money.ShouldBe(975);
        game.World.Total("geodes").ShouldBe(1);
        player.Relationship("orrin").Points.ShouldBe(0);
        player.Conversation.ShouldBeNull();
        player.Inventory.OfType<ItemStack>().ShouldContain(stack => finds.Contains(stack.Item));
        game.Messages.ShouldContain(message => message.StartsWith("Inside the geode: ", StringComparison.Ordinal));
    }

    /// <summary>Ores and coal come in handfuls and everything else singly.</summary>
    [Test]
    public void WhatIsInsideVaries()
    {
        HashSet<string> seen = [];

        for (int crack = 0; crack < 39; crack++)
        {
            game.World.Books.Clear();
            List<ItemStack?> pack = player.Inventory;
            player.Inventory = [new ItemStack { Item = "geode", Count = 1 }, .. Enumerable.Repeat<ItemStack?>(null, 35)];

            game.Services.Quarry.Crack(game.Context, player);

            ItemStack found = player.Inventory.OfType<ItemStack>().Single();
            finds.ShouldContain(found.Item);

            if (found.Item.EndsWith("_ore", StringComparison.Ordinal) || found.Item == "coal")
            {
                found.Count.ShouldBeInRange(3, 7);
            }
            else
            {
                found.Count.ShouldBe(1);
            }

            seen.Add(found.Item);
            player.Inventory = pack;
        }

        seen.Count.ShouldBeGreaterThan(4);
    }

    /// <summary>Without the fee the geode stays whole.</summary>
    [Test]
    public void NoMoneyNoCracking()
    {
        game.World.Money = 24;

        game.Send(player, CommandKind.Interact, orrin);

        player.Inventory.CountOf("geode").ShouldBe(40);
        game.World.Money.ShouldBe(24);
        game.World.Total("geodes").ShouldBe(0);
        player.Relationship("orrin").Points.ShouldBe(0);
        game.Messages.ShouldContain("Cracking a geode costs 25g.");
    }

    /// <summary>Rocks in the high country and deep in the mine hide geodes, and those on the farm do not.</summary>
    [Test]
    public void RocksHideGeodes()
    {
        Geodes("settlement").ShouldBe(0);
        Geodes("highlands").ShouldBeGreaterThan(0);
        Geodes("mine6").ShouldBeGreaterThan(0);
        Geodes("mine5").ShouldBe(0);
    }

    private int Geodes(string id)
    {
        MapState map = game.State.MapOf(id) ?? game.Services.Actions.Map(game.Context, id);
        game.State.Drops.Clear();
        Cell cell = map.At(id, 5, 5);

        for (int rock = 0; rock < 200; rock++)
        {
            game.Services.Quarry.Break(game.Context, null, map, cell, new MapObject { Kind = ObjectKind.Rock, Item = "rock" });
            map.Objects.Remove(map.Index(cell));
        }

        return game.State.Drops.Count(drop => drop.Item == "geode");
    }
}
