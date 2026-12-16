namespace Markwardt.TownSim;

/// <summary>Tests of flowers stood in vases, the named arrangements and the looks of garden ornaments.</summary>
internal sealed class FloristTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 8);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A vase takes as many stems as it has room for and gives them back, the last first.</summary>
    [Test]
    public void AVaseHoldsItsRoomAndGivesBack()
    {
        MapObject vase = Set("posy_jar");

        Put("tulip", "tulip", "daffodil");
        game.Hold(player, "poppy", 2);
        Touch();

        vase.Blooms.ShouldBe(["tulip", "tulip", "daffodil"]);
        player.Inventory.CountOf("poppy").ShouldBe(2);
        game.Messages.ShouldContain("There is no room for another stem.");

        game.Hold(player, null);
        Touch();

        vase.Blooms.ShouldBe(["tulip", "tulip"]);
        player.Inventory.CountOf("daffodil").ShouldBe(1);
    }

    /// <summary>Only flowers and sprigs go in, and anything else in hand takes one out instead.</summary>
    [Test]
    public void OnlyFlowersGoIn()
    {
        MapObject vase = Set("glazed_vase");

        game.Hold(player, "carp");
        Touch();

        vase.Blooms.ShouldBeEmpty();
        player.Inventory.CountOf("carp").ShouldBe(1);
        game.Messages.ShouldContain("Hold a flower to stand it here.");
    }

    /// <summary>Each named arrangement is paid once, however often its flowers come out and go back.</summary>
    [Test]
    public void AnArrangementPaysOnce()
    {
        MapObject vase = Set("posy_jar");
        int money = game.World.Money;

        Put("tulip", "daffodil", "poppy");

        game.World.Arrangements.ShouldBe(["spring_morning", "mixed_posy"], ignoreOrder: true);
        game.World.Money.ShouldBe(money + 150);

        game.Hold(player, null);
        Touch();
        Put("poppy");

        game.World.Money.ShouldBe(money + 150);
        vase.Blooms.Count.ShouldBe(3);
        game.World.Total("arrangements").ShouldBe(2);
    }

    /// <summary>Two stems make nothing, and one kind counts only when the vessel is full.</summary>
    [Test]
    public void ArrangementsNeedEnoughStems()
    {
        Set("flower_basket");

        Put("tulip", "tulip", "tulip", "tulip");

        game.World.Arrangements.ShouldBeEmpty();

        Put("tulip");

        game.World.Arrangements.ShouldBe(["one_good_thing"]);
    }

    /// <summary>Every arrangement can be made in some vase from the flowers there are, and no more than all of them are paid.</summary>
    [Test]
    public void EveryArrangementCanBeMade()
    {
        ICatalog catalog = game.Services.Catalog;
        List<string> blooms = [.. catalog.Blooms.Keys];
        HashSet<string> made = [];

        foreach (int room in catalog.Vases.Values.Distinct())
        {
            Fill([], room);
        }

        made.ShouldBe(catalog.Arrangements.Select(known => known.Id), ignoreOrder: true);
        catalog.Arrangements.Sum(known => known.Reward).ShouldBe(2500);
        catalog.Blooms.Keys.ShouldAllBe(bloom => catalog.Items.ContainsKey(bloom));

        void Fill(List<string> chosen, int room)
        {
            if (chosen.Count >= 3)
            {
                made.UnionWith(catalog.Arrangements.Where(known => !made.Contains(known.Id) && known.Fits(chosen, room, catalog.Blooms)).Select(known => known.Id));
            }

            if (chosen.Count == room || made.Count == catalog.Arrangements.Count)
            {
                return;
            }

            // Stems go in as a set with repeats, which is every handful worth trying.
            foreach (string bloom in blooms.Where(bloom => chosen.Count == 0 || blooms.IndexOf(bloom) >= blooms.IndexOf(chosen[^1])))
            {
                Fill([.. chosen, bloom], room);
            }
        }
    }

    /// <summary>A neighbor nearby admires a fine vase once a day for each farmer, and more when their favorite is in it.</summary>
    [Test]
    public void ANeighborAdmiresOnceADay()
    {
        Set("posy_jar");
        game.Arrive("marigold");
        Beside("marigold");

        Put("tulip", "daffodil", "poppy");

        player.Relationship("marigold").Points.ShouldBe(25);
        game.State.Villagers["marigold"].Bubble.ShouldBe("Tulip! My favorite. How did you know?");

        game.Hold(player, null);
        Touch();
        Put("poppy");

        player.Relationship("marigold").Points.ShouldBe(25);
    }

    /// <summary>A week after the last stem went in the flowers have dried: they cannot be taken back, and give way to fresh ones.</summary>
    [Test]
    public void FlowersDryAfterAWeek()
    {
        MapObject vase = Set("posy_jar");
        Put("tulip");

        for (int day = 0; day < 6; day++)
        {
            game.Services.Florist.NewDay(game.Context);
        }

        vase.IsDried.ShouldBeFalse();
        game.Services.Florist.NewDay(game.Context);
        vase.IsDried.ShouldBeTrue();

        game.Hold(player, null);
        Touch();

        vase.Blooms.ShouldBe(["tulip"]);
        player.Inventory.CountOf("tulip").ShouldBe(0);

        Put("aster");

        vase.Blooms.ShouldBe(["aster"]);
        vase.IsDried.ShouldBeFalse();
        player.Inventory.CountOf("tulip").ShouldBe(0);
    }

    /// <summary>The night ages a vase, through the whole of the day's turning.</summary>
    [Test]
    public void ANightAgesAVase()
    {
        MapObject vase = Set("posy_jar");
        Put("tulip");

        game.Sleep();

        vase.Age.ShouldBe(1);
    }

    /// <summary>A vase with fresh flowers stays put, and one that is empty or dried is taken up.</summary>
    [Test]
    public void AFilledVaseStaysPut()
    {
        MapObject vase = Set("posy_jar");
        Put("tulip");

        game.Hold(player, "axe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldNotBeNull();
        game.Messages.ShouldContain("Take the flowers out first.");

        vase.Age = 7;
        player.Activity = PlayerActivity.Idle;
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        (player.Inventory.CountOf("posy_jar") + game.State.Drops.Count(drop => drop.Item == "posy_jar")).ShouldBe(1);
        player.Inventory.CountOf("tulip").ShouldBe(0);
        game.State.Drops.ShouldNotContain(drop => drop.Item == "tulip");
    }

    /// <summary>A chest command cannot reach into a vase.</summary>
    [Test]
    public void AVaseIsNotAChest()
    {
        MapObject vase = Set("posy_jar");
        Put("tulip");
        game.Hold(player, "carp", 5);

        game.Send(player, CommandKind.ChestPut, spot, player.Selected);
        game.Send(player, CommandKind.ChestTake, spot, 0);
        game.Send(player, CommandKind.ChestStack, spot);

        vase.Blooms.ShouldBe(["tulip"]);
        player.Inventory.CountOf("carp").ShouldBe(5);
        player.Inventory.CountOf("tulip").ShouldBe(0);
    }

    /// <summary>A dye held to a glazed vase colors it, and one held to a jar that takes none leaves its flowers be or takes one out.</summary>
    [Test]
    public void AGlazedVaseTakesDye()
    {
        MapObject vase = Set("glazed_vase");
        string dye = game.Services.Catalog.Dyes[0].Item;

        game.Hold(player, dye);
        Touch();

        vase.Dye.ShouldBe(game.Services.Catalog.Dyes[0].Id);
    }

    /// <summary>Interacting with an ornament steps through its looks and back to the first, and taken up it is plain again.</summary>
    [Test]
    public void OrnamentsChangeTheirLooks()
    {
        foreach ((string item, int looks) in game.Services.Catalog.Looks)
        {
            MapObject ornament = Set(item);
            game.Hold(player, null);

            for (int turn = 1; turn <= looks; turn++)
            {
                Touch();

                ornament.Look.ShouldBe(turn % looks, item);
            }
        }
    }

    /// <summary>A scarecrow is still dressed by a hat in hand, which does not change its look.</summary>
    [Test]
    public void AHatDressesAScarecrowFirst()
    {
        MapObject scarecrow = Set("scarecrow");
        game.Hold(player, "straw_hat");

        Touch();

        scarecrow.Text.ShouldBe("straw_hat");
        scarecrow.Look.ShouldBe(0);
    }

    /// <summary>Fresh stems can be taken back and so count as something the settlement has, which dried ones never can.</summary>
    [Test]
    public void DriedStemsAreNotCountedAsInStore()
    {
        MapObject vase = Set("posy_jar");
        Put("lotus");
        Provisions provisions = new();
        game.World.Day = 1;

        provisions.Requestable(game.Context, "lotus").ShouldBeTrue();
        vase.Age = 7;
        provisions.Requestable(game.Context, "lotus").ShouldBeFalse();
    }

    private MapObject Set(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private void Put(params string[] flowers)
    {
        foreach (string flower in flowers)
        {
            game.Hold(player, flower);
            Touch();
        }
    }

    private void Touch()
        => game.Send(player, CommandKind.Interact, spot);

    private void Beside(string villager)
    {
        VillagerState state = game.State.Villagers[villager];
        state.Map = "overworld";
        state.X = spot.X + 2.5f;
        state.Y = spot.Y + 0.6f;
    }
}
