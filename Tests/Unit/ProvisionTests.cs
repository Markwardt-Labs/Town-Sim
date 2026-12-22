namespace Markwardt.TownSim;

/// <summary>Tests of meals that linger, fertilizer, dig spots and gems.</summary>
internal sealed class ProvisionTests(Node testScene) : TestClass(testScene)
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
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A good meal lasts the rest of the day, and is worth eating even when full.</summary>
    [Test]
    public void AMealLingers()
    {
        game.Hold(player, "bread", 2);
        game.Send(player, CommandKind.Use, spot);
        game.Messages.ShouldContain("You are already full.");
        player.Inventory.CountOf("bread").ShouldBeGreaterThanOrEqualTo(2);

        game.Hold(player, "berry_tart");
        game.Send(player, CommandKind.Use, spot);

        player.Potency(BuffKind.Speed).ShouldBe(1);
        player.Speed(game.State.Minutes).ShouldBe(6.5f);
        player.Fullness = 0;
        player.Speed(game.State.Minutes).ShouldBe(5.3f, 0.001f);
        game.Messages.ShouldContain("You feel light on your feet.");
    }

    /// <summary>Every kind of meal says what it does, and sleep ends it.</summary>
    [Test]
    public void EachMealSaysWhatItDoes()
    {
        foreach ((string food, string message) in (ReadOnlySpan<(string, string)>)[("pumpkin_pie", "You feel strong."), ("fish_stew", "The fish seem less wily."), ("mushroom_soup", "Your eyes catch every glint of ore.")])
        {
            game.Hold(player, food);
            game.Send(player, CommandKind.Eat, number: 11);
            game.Messages.ShouldContain(message);
        }

        game.Sleep();

        player.ActiveBuffs().ShouldBeEmpty();
    }

    /// <summary>A keen eye breaks rock faster.</summary>
    [Test]
    public void AMinerBreaksRockFaster()
    {
        game.Hold(player, "pickaxe");
        MapObject rock = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 5 };
        game.Farm.Objects[game.Farm.Index(spot)] = rock;
        game.Send(player, CommandKind.Use, spot);
        rock.Health.ShouldBe(4);

        player.Feed(BuffKind.Miner, 1);
        player.Activity = PlayerActivity.Idle;
        game.Send(player, CommandKind.Use, spot);
        rock.Health.ShouldBe(2);
    }

    /// <summary>Fertilizer goes on tilled soil once, speeds growth and is spent with the crop.</summary>
    [Test]
    public void FertilizerHurriesCrops()
    {
        game.Hold(player, "fertilizer", 3);
        game.Send(player, CommandKind.Use, spot);
        player.Inventory.CountOf("fertilizer").ShouldBe(3, "there is no soil");

        SoilState soil = new() { Crop = "strawberry" };
        game.Farm.Soil[game.Farm.Index(spot)] = soil;
        game.Send(player, CommandKind.Use, spot);
        game.Send(player, CommandKind.Use, spot);
        soil.Fertilized.ShouldBeTrue();
        player.Inventory.CountOf("fertilizer").ShouldBe(2);

        // Crows and voles are a matter of luck, which this is not about.
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X, spot.Y - 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "scarecrow", Health = 1 };
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 2, spot.Y - 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "owl_box", Health = 1 };

        for (int night = 0; night < 15; night++)
        {
            soil.Watered = true;
            game.Sleep();
        }

        soil.Days.ShouldBeInRange(16, 30);

        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, spot);
        soil.Fertilized.ShouldBeTrue("a plant that bears again keeps it");

        soil.Crop = "parsnip";
        soil.Harvested = false;
        soil.Days = 3;
        game.Send(player, CommandKind.Interact, spot);
        soil.Fertilized.ShouldBeFalse();

        soil.Fertilized = true;
        soil.Crop = "parsnip";
        game.World.Day = 28;
        game.Sleep();
        soil.Crop.ShouldBe("parsnip", "a plant out of season rests where it stands");
        soil.Fertilized.ShouldBeTrue();
    }

    /// <summary>A hoe turns up relics, gems and ore where the ground is disturbed.</summary>
    [Test]
    public void DigSpotsHoldFinds()
    {
        game.Hold(player, "hoe");

        for (int dig = 0; dig < 60; dig++)
        {
            game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 };
            player.Activity = PlayerActivity.Idle;
            player.Fullness = player.MaxFullness;
            game.Send(player, CommandKind.Use, spot);
            game.Farm.ObjectAt(spot).ShouldBeNull();
            game.Farm.SoilAt(spot).ShouldBeNull();
        }

        game.State.Drops.Count.ShouldBe(60);
        List<ItemKind> kinds = [.. game.State.Drops.Select(drop => game.Services.Catalog.Items[drop.Item].Kind)];
        kinds.ShouldContain(ItemKind.Artifact);
        kinds.ShouldContain(ItemKind.Gem);
        kinds.ShouldContain(ItemKind.Resource);
        player.Practice[SkillKind.Foraging].ShouldBe(600);
        game.Messages.ShouldContain(message => message.StartsWith("You dug something up:", StringComparison.Ordinal));
    }

    /// <summary>Rocks hide gems, finer ones the deeper they lie.</summary>
    [Test]
    public void RocksHideGems()
    {
        HashSet<string> deep = Break("mine12", 600);
        HashSet<string> shallow = Break("settlement", 600);

        deep.ShouldContain("diamond");
        deep.ShouldContain("ruby");
        shallow.ShouldContain(item => item == "amethyst" || item == "topaz");
        shallow.ShouldNotContain("emerald");
        shallow.ShouldNotContain("ruby");
        shallow.ShouldNotContain("diamond");
    }

    private HashSet<string> Break(string id, int rocks)
    {
        MapState map = id == "settlement" ? game.Farm : game.Services.Actions.Map(game.Context, id);
        Cell rock = id == "settlement" ? spot : new Cell(15, 12);
        map.Objects.Clear();
        game.State.Enemies.Clear();
        game.State.Drops.Clear();
        game.Stand(player, new Cell(rock.X - 1, rock.Y), id);
        game.Hold(player, "pickaxe_2");

        for (int number = 0; number < rocks; number++)
        {
            map.Objects.Clear();
            map.Objects[map.Index(rock)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
            player.Activity = PlayerActivity.Idle;
            player.Fullness = player.MaxFullness;
            game.Send(player, CommandKind.Use, rock);
        }

        return [.. game.State.Drops.Select(drop => drop.Item)];
    }
}
