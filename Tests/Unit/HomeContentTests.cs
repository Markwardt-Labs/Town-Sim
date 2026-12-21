namespace Markwardt.TownSim;

/// <summary>Tests of what the home, farm, fishing and cooking content is made of.</summary>
internal sealed class HomeContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>There are eight furniture sets of six placeable pieces each, every one with a bonus.</summary>
    [Test]
    public void FurnitureSetsAreWhole()
    {
        catalog.FurnitureSets.Count.ShouldBeGreaterThanOrEqualTo(8);

        foreach (FurnitureSet set in catalog.FurnitureSets)
        {
            set.Pieces.Count.ShouldBe(6, set.Id);
            set.Pieces.ShouldAllBe(piece => catalog.Items.ContainsKey(piece) && catalog.Items[piece].Kind == ItemKind.Placeable, set.Id);
            catalog.Bonuses.ContainsKey("set:" + set.Id).ShouldBeTrue(set.Id);
            set.Needed.ShouldBeInRange(2, 6);
        }
    }

    /// <summary>There are at least twenty floors and twenty walls to choose from, each with its own picture.</summary>
    [Test]
    public async Task FloorsAndWallsAreMany()
    {
        IArt art = (await TestScreens.Load()).Art;

        catalog.Floors.Count.ShouldBeGreaterThanOrEqualTo(20);
        catalog.Walls.Count.ShouldBeGreaterThanOrEqualTo(20);
        catalog.Floors.Select(style => style.Id).Distinct().Count().ShouldBe(catalog.Floors.Count);
        catalog.Walls.Select(style => style.Id).Distinct().Count().ShouldBe(catalog.Walls.Count);
        catalog.Floors.Concat(catalog.Walls).Where(style => style.Id is not ("wood_floor" or "wall") && !art.Has(style.Id)).ShouldBeEmpty();
    }

    /// <summary>Every room has two levels, a fixture that is an item, and costs made of items.</summary>
    [Test]
    public void RoomsAreSound()
    {
        catalog.Rooms.Select(room => room.Room).Distinct().Count().ShouldBeGreaterThanOrEqualTo(6);

        foreach (RoomInfo room in catalog.Rooms)
        {
            catalog.Items.ContainsKey(room.Fixture).ShouldBeTrue(room.Id);
            catalog.Fixtures.ShouldContain(room.Fixture);
            room.Materials.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), room.Id);
            room.Telling.ShouldNotBeEmpty();
        }

        catalog.Rooms.GroupBy(room => room.Room).ShouldAllBe(group => group.Count() == 2);
    }

    /// <summary>Everything a recipe asks for exists.</summary>
    [Test]
    public void RecipesUseRealItems()
    {
        catalog.Recipes.Where(recipe => !catalog.Items.ContainsKey(recipe.Output) || recipe.Ingredients.Keys.Any(item => !catalog.Items.ContainsKey(item)))
            .Select(recipe => recipe.Output)
            .ShouldBeEmpty();
    }

    /// <summary>Every found dish has a card, a book or a secret that gives it, and every card names a real dish.</summary>
    [Test]
    public void FoundDishesCanBeFound()
    {
        List<RecipeInfo> found = [.. catalog.Recipes.Where(recipe => recipe.Found)];
        found.Count.ShouldBeGreaterThanOrEqualTo(12);
        catalog.Cards.Values.ShouldAllBe(dish => found.Any(recipe => recipe.Output == dish));

        foreach (RecipeInfo recipe in found)
        {
            bool card = catalog.Cards.Values.Contains(recipe.Output);
            bool book = catalog.Books.Any(info => info.Recipes.Contains(recipe.Output));
            (card || book).ShouldBeTrue(recipe.Output);
        }

        catalog.Cards.Keys.ShouldAllBe(card => catalog.Villagers.Any(villager => villager.Stock.Any(stock => stock.Item == card)) || catalog.Secrets.Any(secret => secret.Item == card) || catalog.Caravan.Any(stock => stock.Item == card));
    }

    /// <summary>The legendary pieces ask for a favor that exists.</summary>
    [Test]
    public void QuestsAreFavorsThatExist()
    {
        List<RecipeInfo> locked = [.. catalog.Recipes.Where(recipe => recipe.Quest is not null)];

        locked.Count.ShouldBeGreaterThanOrEqualTo(8);
        locked.ShouldAllBe(recipe => catalog.Task(recipe.Quest!) != null);
    }

    /// <summary>Every new placeable can be had, every tank decor goes with a tank, and every farm helper stands for something.</summary>
    [Test]
    public void FarmAndDecorPiecesExist()
    {
        string[] farm = ["crop_sign", "label_chest", "sorting_chest", "sorting_vault", "misting_pipe", "cistern", "well_house", "grow_lamp", "cold_frame", "feed_trough", "hay_loft", "salt_lick", "water_mill", "smoke_shed", "apiary", "orchard_shed", "stable_stall"];
        string[] outdoors = ["picket_fence", "rail_fence", "wicker_fence", "cobble_path", "flagstone_path", "shell_path", "sand_path", "cinder_path", "tile_path", "iron_lamp", "paper_lamp", "crystal_lamp", "mushroom_lamp", "bamboo_lamp", "copper_lamp", "tiered_fountain", "lion_fountain", "pond_basin", "wall_fountain", "hare_statue", "heron_statue", "knight_statue", "angel_statue", "farmer_statue", "dragon_statue"];
        string[] displays = ["trophy_shelf", "curio_case", "fish_mount", "achievement_plaque", "large_aquarium", "reef_tank", "cat_tree", "dog_house", "bird_perch", "hedgehog_burrow", "turtle_pond", "pet_gate"];

        foreach (string item in farm.Concat(outdoors).Concat(displays))
        {
            catalog.Items.ContainsKey(item).ShouldBeTrue(item);
            catalog.Recipes.Any(recipe => recipe.Output == item).ShouldBeTrue(item);
        }

        catalog.Items.Keys.Count(item => item.StartsWith("tank_", StringComparison.Ordinal)).ShouldBeGreaterThanOrEqualTo(8);
        catalog.Machines.Select(machine => machine.Machine).ShouldContain("water_mill");
        catalog.Machines.Select(machine => machine.Machine).ShouldContain("smoke_shed");
        catalog.Machines.Select(machine => machine.Machine).ShouldContain("apiary");
        catalog.Machines.Select(machine => machine.Machine).ShouldContain("orchard_shed");
    }

    /// <summary>The new fixed fences and paths behave as fences and flooring do.</summary>
    [Test]
    public void FencesJoinAndPathsAreWalkedOn()
    {
        "picket_fence".IsFence.ShouldBeTrue();
        "picket_fence".IsJoined.ShouldBeTrue();
        "cobble_path".IsFlooring.ShouldBeTrue();
        "rustic_rug".IsWalkThrough.ShouldBeTrue();
        "iron_lamp".IsHomeLight.ShouldBeTrue();
        "trophy_shelf".IsPedestal.ShouldBeTrue();
        "large_aquarium".HoldsWater.ShouldBeTrue();
    }

    /// <summary>Every workshop has frames for the moment it is at work, and so do the new machines.</summary>
    [Test]
    public async Task MachinesAtWorkAreDrawn()
    {
        IArt art = (await TestScreens.Load()).Art;
        string[] machines = ["smokehouse", "spice_rack", "eel_trap", "creel_pot", "trawl_net", "water_mill", "smoke_shed", "apiary", "orchard_shed"];

        machines.Where(machine => !art.Has(machine + "_work0") || !art.Has(machine + "_work2")).ShouldBeEmpty();
        catalog.Animals.Keys.Count().ShouldBeGreaterThan(10);
    }

    /// <summary>The pictures of the new pieces show something, not a speck or a filled square, and no two of them are the same picture.</summary>
    [Test]
    public async Task NewPicturesAreReadableAndDistinct()
    {
        IArt art = (await TestScreens.Load()).Art;
        Image sheet = art.Sheet.GetImage();
        Dictionary<string, string> seen = [];
        List<string> poor = [];
        IEnumerable<string> pieces = catalog.FurnitureSets.SelectMany(set => set.Pieces).Concat(catalog.Fixtures).Concat(catalog.Cards.Keys).Concat(catalog.Rods.Skip(5).Select(rod => rod.Item)).Concat(catalog.Items.Keys.Where(id => id.StartsWith("tank_", StringComparison.Ordinal)));

        foreach (string id in pieces)
        {
            Rect2I region = (Rect2I)art.Region("item_" + id);
            int solid = 0;
            StringBuilder shape = new();

            for (int y = 0; y < region.Size.Y; y++)
            {
                for (int x = 0; x < region.Size.X; x++)
                {
                    Color pixel = sheet.GetPixel(region.Position.X + x, region.Position.Y + y);
                    solid += pixel.A > 0.6f ? 1 : 0;
                    shape.Append(pixel.ToHtml());
                }
            }

            if (solid is < 40 or > 255)
            {
                poor.Add($"{id} {solid}");
            }

            if (!seen.TryAdd(shape.ToString(), id))
            {
                poor.Add($"{id} same as {seen[shape.ToString()]}");
            }
        }

        string.Join(", ", poor).ShouldBeEmpty();
    }
}
