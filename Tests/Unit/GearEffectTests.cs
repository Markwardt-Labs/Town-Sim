namespace Markwardt.TownSim;

/// <summary>Tests that every effect of the new rings, boots, armor and pieces of tackle does what it says, in the rule file that owns it.</summary>
internal sealed class GearEffectTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on a clear patch of the farm in the morning of a spring day.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.State.Minutes = 480;
    }

    /// <summary>Every piece is a real item of its slot with a telling, and every kind of effect is carried by some piece.</summary>
    [Test]
    public void EveryPieceIsDescribed()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Gear.Count.ShouldBeGreaterThanOrEqualTo(15);
        catalog.Gear.Values.Select(gear => gear.Effect).Distinct().Count().ShouldBe(Enum.GetValues<GearEffect>().Length);

        foreach (GearInfo gear in catalog.Gear.Values)
        {
            catalog.Items[gear.Item].Kind.ShouldBeOneOf(ItemKind.Ring, ItemKind.Boots, ItemKind.Armor, ItemKind.Tackle);
            gear.Amount.ShouldBePositive(gear.Item);
            gear.Telling.Length.ShouldBeGreaterThan(10);
            gear.Telling.ShouldNotContain('\u2014');
            catalog.Recipes.ShouldContain(recipe => recipe.Output == gear.Item, gear.Item);
        }
    }

    /// <summary>What is worn adds up by effect across the slots, and what is not worn counts for nothing.</summary>
    [Test]
    public void WornPiecesAreSummedByEffect()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Worn(player, GearEffect.Guard).ShouldBe(0);

        player.Boots = "slag_boots";
        player.Armor = "plated_vest";
        player.Ring = "duelist_ring";
        catalog.Worn(player, GearEffect.Guard).ShouldBe(22 + 32);
        catalog.Worn(player, GearEffect.Might).ShouldBe(6);
        catalog.Worn(player, GearEffect.DarkEase).ShouldBe(0);
    }

    /// <summary>The spoon charm makes a hearty meal last half again as long.</summary>
    [Test]
    public void SpoonCharmLengthensHeartyMeals()
    {
        ItemInfo food = Meal(BuffKind.Hearty);
        float plain = Ends(food, BuffKind.Hearty);

        Wear("spoon_charm");
        float charmed = Ends(food, BuffKind.Hearty);

        charmed.ShouldBeGreaterThan(plain);
        charmed.ShouldBeLessThanOrEqualTo(1560);
    }

    /// <summary>The thermos charm makes a meal against the weather last longer, and leaves other effects alone.</summary>
    [Test]
    public void ThermosCharmLengthensWardMeals()
    {
        ItemInfo food = Meal(BuffKind.Warmth);
        float plain = Ends(food, BuffKind.Warmth);

        Wear("thermos_charm");
        Ends(food, BuffKind.Warmth).ShouldBeGreaterThan(plain);

        ItemInfo hearty = Meal(BuffKind.Might);
        player.Buffs.Clear();
        game.Services.Eating.Swallow(game.Context, player, hearty);
        float might = player.BuffEnds(BuffKind.Might);
        Unwear("thermos_charm");
        player.Buffs.Clear();
        game.Services.Eating.Swallow(game.Context, player, hearty);
        player.BuffEnds(BuffKind.Might).ShouldBe(might);
    }

    /// <summary>The cook's apron makes the first effect of a meal a strength stronger, never above the third.</summary>
    [Test]
    public void ApronSharpensTheFirstEffect()
    {
        ItemInfo food = Meal(BuffKind.Warmth);
        game.Services.Eating.Swallow(game.Context, player, food);
        int plain = player.Potency(food.Buff, game.State.Minutes);

        player.Buffs.Clear();
        Wear("cooks_apron");
        game.Services.Eating.Swallow(game.Context, player, food);
        player.Potency(food.Buff, game.State.Minutes).ShouldBe(Math.Min(3, plain + 1));

        player.Buffs.Clear();
        game.Services.Eating.Swallow(game.Context, player, game.Services.Catalog.Items.Values.First(item => item.Buffs.Any(buff => buff.Potency == 3)));
        player.Buffs.Values.Max(buff => buff.Potency).ShouldBe(3);
    }

    /// <summary>The ladle ring fills more of the stomach from the same food.</summary>
    [Test]
    public void LadleRingFillsMore()
    {
        ItemInfo food = game.Services.Catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill >= 300);
        player.Fullness = 0;
        game.Services.Eating.Swallow(game.Context, player, food);
        int plain = player.Fullness;

        player.Fullness = 0;
        Wear("ladle_ring");
        game.Services.Eating.Swallow(game.Context, player, food);

        player.Fullness.ShouldBeGreaterThan(plain);
    }

    /// <summary>The lunch pail eats the best meal in the pack the moment the stomach is empty, and only then.</summary>
    [Test]
    public void LunchPailOpensWhenEmpty()
    {
        ItemInfo food = Meal(BuffKind.Warmth);
        player.Inventory.Add(food, 2);
        player.Fullness = 0;

        game.Services.Eating.Pack(game.Context, player).ShouldBeFalse("nothing worn");

        Wear("lunch_pail");
        player.Fullness = 500;
        game.Services.Eating.Pack(game.Context, player).ShouldBeFalse("not empty");

        player.Fullness = 0;
        game.Services.Eating.Pack(game.Context, player).ShouldBeTrue();
        player.Fullness.ShouldBeGreaterThan(0);
        player.Inventory.CountOf(food.Id).ShouldBe(1);
        game.Messages.ShouldContain("The lunch pail is opened.");
    }

    /// <summary>Boots and armor from the delves turn aside a share of a monster's blow, and the whole never passes sixty hundredths.</summary>
    [Test]
    public void GuardGearSoftensBlows()
    {
        int bare = Struck();

        player.Armor = "plated_vest";
        Math.Abs(Struck() - bare * 68 / 100).ShouldBeLessThanOrEqualTo(1);

        player.Armor = "gilded_cuirass";
        player.Boots = "slag_boots";
        Math.Abs(Struck() - bare * 42 / 100).ShouldBeLessThanOrEqualTo(1);

        player.Perks.Add("ironclad");
        Math.Abs(Struck() - bare * 40 / 100).ShouldBeLessThanOrEqualTo(1);
    }

    /// <summary>The miner's lantern eases the dark and nothing else.</summary>
    [Test]
    public void LanternEasesTheDark()
    {
        float plain = game.Services.Wards.Strain(player, "mine40", game.State.Minutes);
        float heat = game.Services.Wards.Strain(player, "mine20", game.State.Minutes);
        plain.ShouldBeGreaterThan(0);

        Wear("miners_lantern");
        game.Services.Wards.Strain(player, "mine40", game.State.Minutes).ShouldBe(plain * 0.7f, 0.001f);
        game.Services.Wards.Strain(player, "mine20", game.State.Minutes).ShouldBe(heat);
    }

    /// <summary>The wardkeeper's ring makes a ward hold harder against the element, never below sixty hundredths.</summary>
    [Test]
    public void WardkeeperRingHardensWards()
    {
        player.Feed(BuffKind.Warmth, 1, 1560, game.State.Minutes);
        int plain = game.Services.Wards.Bane(player, "heat", game.State.Minutes);

        Wear("wardkeep_ring");
        int ringed = game.Services.Wards.Bane(player, "heat", game.State.Minutes);

        ringed.ShouldBe(Math.Max(60, plain - 15));
        game.Services.Wards.Bane(player, "", game.State.Minutes).ShouldBe(100);

        player.Feed(BuffKind.Warmth, 3, 1560, game.State.Minutes);
        game.Services.Wards.Bane(player, "heat", game.State.Minutes).ShouldBeGreaterThanOrEqualTo(60);
    }

    /// <summary>The duelist's ring makes the sword hit harder.</summary>
    [Test]
    public void DuelistRingAddsToTheSword()
    {
        game.Hold(player, "sword");
        int plain = Hit();

        Wear("duelist_ring");
        game.Hold(player, "sword");
        Hit().ShouldBeGreaterThan(plain);
    }

    /// <summary>The prospector's ring now and then gives an extra piece from an ore seam.</summary>
    [Test]
    public void ProspectorRingFindsMoreOre()
    {
        int plain = Ore();

        Wear("prospector_ring");
        Ore().ShouldBeGreaterThan(plain + 10);
    }

    /// <summary>The scavenger's ring makes a beast leave its wares more often.</summary>
    [Test]
    public void ScavengerRingDropsMore()
    {
        int plain = Dropped();

        Wear("scavenger_ring");
        Dropped().ShouldBeGreaterThan(plain + 20);
    }

    /// <summary>The trailblazer's boots quicken the stride, and taking them off slows it again.</summary>
    [Test]
    public void TrailblazerBootsQuickenTheStride()
    {
        float plain = player.Stride;

        Wear("trailblazer_boots");
        player.Stride.ShouldBe(plain + 0.8f, 0.001f);

        game.Send(player, CommandKind.Equip, number: -4);
        player.Stride.ShouldBe(plain, 0.001f);
    }

    /// <summary>Tremor boots, slag boots and the harnesses are all pieces of Guard.</summary>
    [Test]
    public void GuardPiecesAreOfTheirSlots()
    {
        foreach ((string item, ItemKind kind) in (ReadOnlySpan<(string, ItemKind)>)[("tremor_boots", ItemKind.Boots), ("slag_boots", ItemKind.Boots), ("plated_vest", ItemKind.Armor), ("gilded_cuirass", ItemKind.Armor), ("vault_harness", ItemKind.Armor)])
        {
            game.Services.Catalog.Gear[item].Effect.ShouldBe(GearEffect.Guard);
            game.Services.Catalog.Items[item].Kind.ShouldBe(kind);
        }
    }

    private ItemInfo Meal(BuffKind kind)
        => game.Services.Catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Buffs.Count > 0 && item.Buffs[0].Kind == kind && item.Buffs[0].Potency == 1);

    private float Ends(ItemInfo food, BuffKind kind)
    {
        player.Buffs.Clear();
        game.Services.Eating.Swallow(game.Context, player, food);
        return player.BuffEnds(kind);
    }

    private void Wear(string item)
    {
        player.Inventory[15] = new ItemStack { Item = item, Count = 1 };
        game.Send(player, CommandKind.Equip, number: 15);
    }

    private void Unwear(string item)
    {
        player.Ring = player.Ring == item ? null : player.Ring;
        player.Armor = player.Armor == item ? null : player.Armor;
        player.Boots = player.Boots == item ? null : player.Boots;
        player.Tackle = player.Tackle == item ? null : player.Tackle;
    }

    private int Struck()
    {
        player.Health = 100;
        player.Invulnerable = 0;
        game.State.Enemies.Add(new EnemyState { Id = 500, Kind = "golem", Map = game.Farm.Id, X = player.X + 0.3f, Y = player.Y, Health = 360, Rest = 5 });
        game.Services.Combat.Update(game.Context, 0.05f);
        game.State.Enemies.Clear();
        return 100 - player.Health;
    }

    private int Hit()
    {
        game.Services.Combat.Spawn(game.Context, "golem", game.Farm, new Cell(here.X + 1, here.Y));
        EnemyState golem = game.State.Enemies[^1];
        golem.X = player.X + 1;
        golem.Y = player.Y;
        int before = golem.Health;
        player.Invulnerable = 100;
        game.Use(player, new Cell(here.X + 1, here.Y));
        int taken = before - golem.Health;
        game.State.Enemies.Clear();
        return taken;
    }

    private int Ore()
    {
        game.State.Drops.Clear();
        MapState map = game.Farm;

        for (int each = 0; each < 400; each++)
        {
            Cell cell = new(here.X + 2, here.Y);
            MapObject rock = new() { Kind = ObjectKind.Ore, Item = "ore_iron", Health = 1 };
            map.Objects[map.Index(cell)] = rock;
            game.Services.Quarry.Break(game.Context, player, map, cell, rock);
        }

        int mined = game.State.Drops.Where(drop => drop.Item == "iron_ore").Sum(drop => drop.Count);
        game.State.Drops.Clear();
        return mined;
    }

    private int Dropped()
    {
        game.State.Drops.Clear();

        for (int each = 0; each < 400; each++)
        {
            game.Services.Combat.Spawn(game.Context, "razor_bat", game.Farm, new Cell(here.X + 1, here.Y));
            game.Services.Combat.Wound(game.Context, player, game.State.Enemies[^1], 100000);
        }

        int dropped = game.State.Drops.Count(drop => drop.Item == "razor_wing");
        game.State.Drops.Clear();
        return dropped;
    }
}
