namespace Markwardt.TownSim;

/// <summary>Tests of wearing armor, what it turns aside and where the island fruit trees, armor and hats come from.</summary>
internal sealed class ArmorTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 6);
        game.Stand(player, spot);
    }

    /// <summary>Armor is worn from the pack, swapped for another piece and taken off with its own number, leaving boots and hat alone.</summary>
    [Test]
    public void ArmorIsWornSwappedAndTakenOff()
    {
        player.Inventory[15] = new ItemStack { Item = "buccaneer_coat", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "frost_mail", Count = 1 };
        player.Boots = "leather_boots";
        player.Hat = "crown";

        Equip(15);
        player.Armor.ShouldBe("buccaneer_coat");
        player.Inventory[15].ShouldBeNull();

        Equip(16);
        player.Armor.ShouldBe("frost_mail");
        player.Inventory[16]!.Item.ShouldBe("buccaneer_coat");

        Equip(-5);
        player.Armor.ShouldBeNull();
        player.Inventory.CountOf("frost_mail").ShouldBe(1);
        player.Boots.ShouldBe("leather_boots");
        player.Hat.ShouldBe("crown");
    }

    /// <summary>Armor stacks with boots, never turning aside more than sixty hundredths, and is saved.</summary>
    [Test]
    public void ArmorAddsToTheBootsAndIsSaved()
    {
        player.Armor = "cinder_plate";
        player.Guard.ShouldBe(28);
        player.Boots = "ember_boots";
        player.Guard.ShouldBe(53);
        player.Armor = "mythril_hauberk";
        player.Boots = "wyrmscale_boots";
        player.Guard.ShouldBe(60);

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        read.Players[player.Id].Armor.ShouldBe("mythril_hauberk");
    }

    /// <summary>A monster's blow is softened by what is worn on the back.</summary>
    [Test]
    public void ArmorSoftensMonsters()
    {
        int bare = Struck(null);
        Struck("crocskin_vest").ShouldBe(bare * 80 / 100);
    }

    /// <summary>Every piece is made by Bram from an island's goods and its boss's trophy, and every island sells its own sapling and hat.</summary>
    [Test]
    public void IslandGoodsCanBeHad()
    {
        ICatalog catalog = game.Services.Catalog;
        IEnumerable<ItemInfo> armor = catalog.Items.Values.Where(item => item.Kind == ItemKind.Armor && !catalog.Gear.ContainsKey(item.Id));
        armor.Count().ShouldBe(6);
        armor.Select(item => item.Id).Except(catalog.Recipes.Where(recipe => recipe.Teacher == "bram").Select(recipe => recipe.Output)).ShouldBeEmpty();

        string[] fruits = ["lime", "mango", "dragonfruit", "ice_pear"];
        fruits.All(catalog.Fruits.ContainsKey).ShouldBeTrue();
        fruits.Select(fruit => catalog.Fruits[fruit].Seasons.Single()).Distinct().Count().ShouldBe(4);
        fruits.Select(fruit => fruit + "_sapling").Except(catalog.Villagers.Where(villager => villager.Island is not null).SelectMany(villager => villager.Stock).Select(ware => ware.Item)).ShouldBeEmpty();

        foreach (IslandInfo island in catalog.Islands)
        {
            catalog.Villagers.Where(villager => villager.Island == island.Id).SelectMany(villager => villager.Stock).Select(ware => catalog.Items[ware.Item].Kind).ShouldContain(ItemKind.Sapling, island.Id);
            catalog.Villagers.Where(villager => villager.Island == island.Id).SelectMany(villager => villager.Stock).Select(ware => catalog.Items[ware.Item].Kind).ShouldContain(ItemKind.Hat, island.Id);
        }
    }

    /// <summary>An island sapling is planted at home like any other and bears in its own season.</summary>
    [Test]
    public void AnIslandSaplingBears()
    {
        player.Inventory.Add(game.Services.Catalog.Items["mango_sapling"], 1);
        Cell tree = new(spot.X + 3, spot.Y);
        game.Services.Orchard.Plant(game.Context, player, game.Farm, tree, "mango_sapling");

        MapObject planted = game.Farm.ObjectAt(tree)!;
        planted.Kind.ShouldBe(ObjectKind.FruitTree);
        planted.Item.ShouldBe("mango");
        game.Services.Catalog.Fruits["mango"].Seasons.ShouldBe([Season.Summer]);
    }

    private void Equip(int slot)
        => game.Send(player, CommandKind.Equip, number: slot);

    private int Struck(string? armor)
    {
        player.Armor = armor;
        player.Boots = null;
        player.Ring = null;
        player.Health = 100;
        player.Invulnerable = 0;
        game.State.Enemies.Add(new EnemyState { Id = 500, Kind = "golem", Map = game.Farm.Id, X = player.X + 0.3f, Y = player.Y, Health = 360, Rest = 5 });
        game.Services.Combat.Update(game.Context, 0.05f);
        game.State.Enemies.Clear();
        return 100 - player.Health;
    }
}
