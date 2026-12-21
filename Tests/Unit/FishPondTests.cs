namespace Markwardt.TownSim;

/// <summary>Tests of fish ponds, their roe and the dishes made of it.</summary>
internal sealed class FishPondTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Every fish but the boot has roe worth something, and a pond that gives it.</summary>
    [Test]
    public void EveryFishHasRoe()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (FishInfo fish in catalog.Fish.Where(fish => fish.Id != "old_boot"))
        {
            ItemInfo roe = catalog.Items["roe_" + fish.Id];
            roe.Name.ShouldBe(catalog.Items[fish.Id].Name + " Roe");
            roe.Price.ShouldBe((catalog.Items[fish.Id].Price / 2) + 20);
            MachineRecipe recipe = catalog.Machines.Single(known => known.Machine == "fish_pond" && known.Input == fish.Id);
            recipe.Output.ShouldBe(roe.Id);
            recipe.Days.ShouldBe(fish.Difficulty >= 60 ? 3 : 2);
        }

        catalog.Items.ShouldNotContainKey("roe_old_boot");
    }

    /// <summary>A pond keeps its fish and spawns again each time it is emptied.</summary>
    [Test]
    public void APondGoesOnSpawning()
    {
        MapObject pond = Stocked("carp", 2);
        player.Inventory.CountOf("carp").ShouldBe(1);
        pond.Making.ShouldBe("roe_carp");
        pond.Age.ShouldBe(2);

        Interact();
        game.Messages.ShouldContain("The fish pond needs 2 more days.");

        for (int round = 1; round <= 3; round++)
        {
            Night(2);
            pond.Age.ShouldBe(0);
            Interact();

            player.Inventory.CountOf("roe_carp").ShouldBe(round);
            pond.Making.ShouldBe("roe_carp");
            pond.Age.ShouldBe(2);
        }

        player.Inventory.CountOf("carp").ShouldBe(1);
        game.World.Total("artisan").ShouldBe(3);
    }

    /// <summary>An empty pond asks for a fish and waits through the nights.</summary>
    [Test]
    public void AnEmptyPondAsksForAFish()
    {
        MapObject pond = Place();
        game.Hold(player, "wood");

        Interact();
        Night(2);

        game.Messages.ShouldContain("Hold a fish to put in the fish pond.");
        pond.Making.ShouldBeNull();
    }

    /// <summary>Taking up a pond returns both it and its fish, but not before ready roe is taken.</summary>
    [Test]
    public void TakingUpAPondReturnsTheFish()
    {
        MapObject pond = Stocked("carp", 1);
        Night(2);

        Chop();
        game.Farm.ObjectAt(spot).ShouldBeSameAs(pond);
        game.Messages.ShouldContain("Take what it has made first.");

        game.Hold(player, null);
        Interact();
        game.Services.Machines.IsBusy(game.Context, pond).ShouldBeFalse();
        game.State.Drops.Clear();

        Chop();

        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.State.Drops.Select(drop => (drop.Item, drop.Count)).ShouldBe([("carp", 1), ("fish_pond", 1)], ignoreOrder: true);
    }

    /// <summary>A pond with nothing in it gives back only itself.</summary>
    [Test]
    public void TakingUpAnEmptyPondGivesNoFish()
    {
        Place();

        Chop();

        game.State.Drops.ShouldHaveSingleItem().Item.ShouldBe("fish_pond");
    }

    /// <summary>A preserves jar cures sturgeon roe into caviar.</summary>
    [Test]
    public void SturgeonRoeBecomesCaviar()
    {
        MapObject jar = Put("preserves_jar");
        game.Hold(player, "roe_sturgeon");

        Interact();

        jar.Making.ShouldBe("caviar");
        jar.Age.ShouldBe(2);
        Night(2);
        Interact();
        player.Inventory.CountOf("caviar").ShouldBe(1);
    }

    /// <summary>Finn teaches the pond and sushi, and Juniper caviar toast, which are made by hand.</summary>
    [Test]
    public void ThePondAndItsDishesAreCrafted()
    {
        game.Arrive("finn", "juniper");
        Put("workbench");
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire" };
        player.Practice[SkillKind.Cooking] = 1100;
        Give("stone", 30);
        Give("wood", 20);
        Give("tuna", 1);
        Give("wheat", 1);
        Give("seaweed", 1);
        Give("caviar", 1);
        Give("bread", 1);

        foreach (string output in (string[])["fish_pond", "sushi", "caviar_toast"])
        {
            game.Send(player, CommandKind.Craft, text: output);
            player.Inventory.CountOf(output).ShouldBeGreaterThanOrEqualTo(1, output);
        }
    }

    private void Give(string item, int count)
        => player.Inventory.Add(game.Services.Catalog.Items[item], count);

    private MapObject Put(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private MapObject Place()
    {
        game.Hold(player, "fish_pond");
        game.Send(player, CommandKind.Use, spot);
        MapObject pond = game.Farm.ObjectAt(spot).ShouldNotBeNull();
        pond.Item.ShouldBe("fish_pond");
        return pond;
    }

    private MapObject Stocked(string fish, int count)
    {
        MapObject pond = Place();
        game.Hold(player, fish, count);
        Interact();
        return pond;
    }

    private void Night(int nights)
    {
        for (int night = 0; night < nights; night++)
        {
            game.Services.Machines.NewDay(game.Context);
        }
    }

    private void Chop()
    {
        // No time passes after the swing, so what it knocks loose is still on the ground to be seen.
        game.Hold(player, "axe");
        game.Send(player, CommandKind.Use, spot);
        player.Activity = PlayerActivity.Idle;
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);
}
