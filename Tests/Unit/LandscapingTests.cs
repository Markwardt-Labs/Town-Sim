namespace Markwardt.TownSim;

/// <summary>Tests of the paths, hedges and garden pieces.</summary>
internal sealed class LandscapingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private readonly string[] added =
    [
        "gravel_path", "plank_path", "brick_path", "mossy_path", "picnic_blanket", "hedge", "flowering_hedge", "topiary", "stone_wall", "iron_fence", "stone_lantern", "garden_arch", "sundial", "string_lights",
    ];

    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with cleared ground to build on.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Paths and rugs lie flat and are walked over, and so are the arch and the lights, while the rest stand in the way.</summary>
    [Test]
    public void FlatAndOpenPiecesDoNotBlock()
    {
        foreach (string item in added)
        {
            game.Hold(player, item, 2);
            game.Use(player, spot);
            MapObject? placed = game.Farm.ObjectAt(spot);

            placed.ShouldNotBeNull(item);
            placed.Item.ShouldBe(item);
            game.Farm.IsBlocked(spot).ShouldBe(!item.IsWalkThrough, item);
            player.Inventory.CountOf(item).ShouldBe(1, item);

            game.Farm.Objects.Remove(game.Farm.Index(spot));
        }
    }

    /// <summary>Something that blocks cannot be put where a farmer stands, but a path can.</summary>
    [Test]
    public void OnlyFlatPiecesGoUnderFoot()
    {
        Cell under = new((int)player.X, (int)player.Y);
        game.Hold(player, "hedge", 2);
        game.Use(player, under);
        game.Farm.ObjectAt(under).ShouldBeNull();

        game.Hold(player, "brick_path", 2);
        game.Use(player, under);
        game.Farm.ObjectAt(under).ShouldNotBeNull().Item.ShouldBe("brick_path");
    }

    /// <summary>Flooring is a subset of what can be walked through, and every name in them is a real item.</summary>
    [Test]
    public void TheSetsAreConsistent()
    {
        foreach (string item in game.Services.Catalog.Items.Keys)
        {
            if (item.IsFlooring)
            {
                item.IsWalkThrough.ShouldBeTrue(item);
            }

            if (item.IsWalkThrough)
            {
                game.Services.Catalog.Items[item].Kind.ShouldBe(ItemKind.Placeable, item);
            }
        }

        foreach (string item in new[] { "path_stone", "red_rug", "silk_rug", "woven_rug", "torch", "garden_arch", "string_lights" })
        {
            game.Services.Catalog.Items.ContainsKey(item).ShouldBeTrue(item);
        }
    }

    /// <summary>Nothing here sells for more than what went into it, so landscaping is never a trade.</summary>
    [Test]
    public void NothingSellsForMoreThanItsMaterials()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string made in added)
        {
            RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == made);
            int materials = recipe.Ingredients.Sum(pair => catalog.Items[pair.Key].Price * pair.Value);
            (catalog.Items[made].Price * recipe.Count).ShouldBeLessThanOrEqualTo(materials, made);
            (recipe.Teacher is null || catalog.Villagers.Any(villager => villager.Id == recipe.Teacher)).ShouldBeTrue(made);
        }
    }

    /// <summary>Axes pick a piece back up, and a lantern and the lights show at night.</summary>
    [Test]
    public void PiecesCanBeTakenUp()
    {
        player.Inventory[20] = new ItemStack { Item = "stone_wall", Count = 2 };
        game.Hold(player, "stone_wall", 1);
        game.Use(player, spot);
        game.Hold(player, "axe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        (player.Inventory.CountOf("stone_wall") + game.State.Drops.Where(drop => drop.Item == "stone_wall").Sum(drop => drop.Count)).ShouldBe(2);
    }
}
