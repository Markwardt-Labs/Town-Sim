namespace Markwardt.TownSim;

/// <summary>Tests of the play with snow and sand.</summary>
internal sealed class PastimeTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world in winter, on cleared ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bea");
        player = game.Player;
        game.World.Day = 85;
        game.Clear(game.Farm, field);
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Stand(Other, new Cell(field.X, field.Y + 3));
    }

    /// <summary>Snow is gathered with an empty hand, up to an armful, and only where and when it lies.</summary>
    [Test]
    public void SnowIsGatheredInWinter()
    {
        game.World.Day = 1;
        Gather(field);
        Snow.ShouldBe(0);

        game.World.Day = 85;
        player.Inventory[11] = new ItemStack { Item = "bread", Count = 1 };
        game.Take(player);
        game.Send(player, CommandKind.Interact, field);
        Snow.ShouldBe(0);

        for (int handful = 0; handful < 25; handful++)
        {
            Gather(field);
        }

        Snow.ShouldBe(20);
        game.Messages.ShouldContain("Your arms are full.");
    }

    /// <summary>Three snowballs, from anyone, make a snowman that is counted once.</summary>
    [Test]
    public void FriendsBuildASnowmanTogether()
    {
        Cast(player);
        game.Farm.ObjectAt(field)!.Health.ShouldBe(1);

        game.Stand(Other, new Cell(field.X + 1, field.Y));
        Cast(Other);
        game.World.Total("snowmen").ShouldBe(0);
        Cast(player);
        Cast(player);

        game.Farm.ObjectAt(field).ShouldNotBeNull().Health.ShouldBe(3);
        game.World.Total("snowmen").ShouldBe(1);
        game.Messages.ShouldContain("That one is finished.");
        game.Farm.IsBlocked(field).ShouldBeFalse();
    }

    /// <summary>A hat is put on a finished snowman and taken back, and is never lost with it.</summary>
    [Test]
    public void ASnowmanWearsAHat()
    {
        Build();
        game.Hold(player, "straw_hat");
        game.Send(player, CommandKind.Interact, field);
        game.Farm.ObjectAt(field)!.Text.ShouldBe("straw_hat");
        player.Inventory.CountOf("straw_hat").ShouldBe(0);

        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, field);
        game.Farm.ObjectAt(field)!.Text.ShouldBeNull();
        player.Inventory.CountOf("straw_hat").ShouldBe(1);

        Select(player, "straw_hat");
        game.Send(player, CommandKind.Interact, field);
        game.Hold(player, "axe");
        game.Use(player, field);

        game.Farm.ObjectAt(field).ShouldBeNull();
        (player.Inventory.CountOf("straw_hat") + game.State.Drops.Count(drop => drop.Item == "straw_hat")).ShouldBe(1);
    }

    /// <summary>Two farmers who wave at each other close by slap hands, which picks each up once a day.</summary>
    [Test]
    public void TwoWavesMakeAHighFive()
    {
        game.Stand(Other, new Cell(field.X + 1, field.Y));
        game.Stand(player, field);

        game.Send(player, CommandKind.Emote, number: 0);
        player.ActiveBuffs().ShouldBeEmpty();
        game.Send(Other, CommandKind.Emote, number: 0);

        player.Potency(BuffKind.Vigor).ShouldBe(1);
        Other.Potency(BuffKind.Vigor).ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "high_five");

        player.Buffs.Clear();
        game.Run(2);
        game.Send(player, CommandKind.Emote, number: 0);
        game.Send(Other, CommandKind.Emote, number: 0);
        player.ActiveBuffs().ShouldBeEmpty();
    }

    /// <summary>A wave met from across the field, or long after, is only a wave.</summary>
    [Test]
    public void AWaveOutOfReachOrTooLateIsOnlyAWave()
    {
        game.Stand(player, field);
        game.Stand(Other, new Cell(field.X + 4, field.Y));

        game.Send(player, CommandKind.Emote, number: 0);
        game.Send(Other, CommandKind.Emote, number: 0);
        player.ActiveBuffs().ShouldBeEmpty();

        game.Run(4);
        game.Stand(Other, new Cell(field.X + 1, field.Y));
        game.Send(Other, CommandKind.Emote, number: 0);
        player.ActiveBuffs().ShouldBeEmpty();
    }

    /// <summary>A scarecrow can be lent a hat, which is taken back by hand or left behind when the scarecrow is picked up.</summary>
    [Test]
    public void AScarecrowWearsAHat()
    {
        MapObject scarecrow = new() { Kind = ObjectKind.Placed, Item = "scarecrow", Health = 1 };
        game.Farm.Objects[game.Farm.Index(field)] = scarecrow;
        game.Hold(player, "straw_hat");
        game.Send(player, CommandKind.Interact, field);
        scarecrow.Text.ShouldBe("straw_hat");
        player.Inventory.CountOf("straw_hat").ShouldBe(0);

        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, field);
        scarecrow.Text.ShouldBeNull();
        player.Inventory.CountOf("straw_hat").ShouldBe(1);

        Select(player, "straw_hat");
        game.Send(player, CommandKind.Interact, field);
        game.Hold(player, "axe");
        game.Use(player, field);

        game.Farm.ObjectAt(field).ShouldBeNull();
        (player.Inventory.CountOf("straw_hat") + game.State.Drops.Count(drop => drop.Item == "straw_hat")).ShouldBe(1);
    }

    /// <summary>A snowman stands through the winter and melts when it ends, leaving its hat; snowballs never last the night.</summary>
    [Test]
    public void SnowMeltsWhenWinterEnds()
    {
        Build();
        game.Hold(player, "straw_hat");
        game.Send(player, CommandKind.Interact, field);
        Give(player, "snowball", 5);

        game.Sleep();

        game.Farm.ObjectAt(field).ShouldNotBeNull();
        Snow.ShouldBe(0);

        game.World.Day = 112;
        game.Sleep();

        game.Farm.ObjectAt(field)?.Kind.ShouldNotBe(ObjectKind.Figure);
        game.State.Drops.ShouldContain(drop => drop.Item == "straw_hat");
    }

    /// <summary>Wild finds nobody picked go over with their season, all but the rare pearl.</summary>
    [Test]
    public void OldFindsGoOverWithTheSeason()
    {
        MapObject daffodil = new() { Kind = ObjectKind.Forage, Item = "daffodil", Health = 1 };
        MapObject pearl = new() { Kind = ObjectKind.Forage, Item = "black_pearl", Health = 1 };
        game.Farm.Objects[game.Farm.Index(field)] = daffodil;
        game.Farm.Objects[game.Farm.Index(new Cell(field.X + 1, field.Y))] = pearl;

        game.World.Day = 20;
        game.Sleep();
        game.Farm.Objects.Values.ShouldContain(daffodil);

        game.World.Day = 28;
        game.Sleep();
        game.Farm.Objects.Values.ShouldNotContain(daffodil);
        game.Farm.Objects.Values.ShouldContain(pearl);
    }

    /// <summary>Wet sand is heaped into a castle, which the tide takes overnight.</summary>
    [Test]
    public void ASandcastleLastsADay()
    {
        game.World.Day = 30;
        MapState coast = game.State.MapOf("coast")!;
        Cell sand = new Zone(coast, "coast").Cells
            .First(cell => coast.SandLies(cell, Season.Summer) && coast.ObjectAt(cell) is null && coast.BuildingAt(cell) is null && coast.SoilAt(cell) is null && coast.ObjectAt(new Cell(cell.X - 1, cell.Y)) is null
                && coast.SandLies(new Cell(cell.X - 1, cell.Y), Season.Summer) && !coast.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) < 4));
        game.Stand(player, new Cell(sand.X - 1, sand.Y), "coast");

        for (int heap = 0; heap < 3; heap++)
        {
            game.Hold(player, null);

            // A tile with a castle on it gives no more sand, so it is dug from underfoot.
            game.Send(player, CommandKind.Interact, new Cell(sand.X - 1, sand.Y));
            player.Inventory.CountOf("wet_sand").ShouldBe(1);
            Select(player, "wet_sand");
            game.Use(player, sand);
        }

        coast.ObjectAt(sand).ShouldNotBeNull().Item.ShouldBe("sand_castle");
        game.World.Total("castles").ShouldBe(1);

        game.Stand(player, new Cell(2, 3), "home");
        game.Sleep();

        coast.ObjectAt(sand)?.Kind.ShouldNotBe(ObjectKind.Figure);
    }

    /// <summary>A snowball thrown at a friend gets them, and is spent.</summary>
    [Test]
    public void SnowballsHitFriends()
    {
        game.Stand(Other, new Cell(field.X + 2, field.Y));
        Give(player, "snowball", 2);
        Select(player, "snowball");

        game.Use(player, new Cell(field.X + 2, field.Y));

        Snow.ShouldBe(1);
        game.Messages.ShouldContain("Ada got you with a snowball!");
        game.Messages.ShouldContain("You got Bea!");
        game.Farm.ObjectAt(new Cell(field.X + 2, field.Y)).ShouldBeNull();
    }

    /// <summary>A snowball used on the tile beside the thrower goes dead straight the way they face, and so reaches a friend further along.</summary>
    [Test]
    public void ASnowballGoesTheWayTheThrowerFaces()
    {
        game.Stand(Other, new Cell(field.X + 3, field.Y));
        Give(player, "snowball", 1);
        Select(player, "snowball");
        player.Facing = Direction.Right;
        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Dirt);

        game.Send(player, CommandKind.Use, new Cell(field.X + 1, field.Y));

        Snow.ShouldBe(0);
        game.Messages.ShouldContain("You got Bea!");
    }

    /// <summary>A villager takes a snowball in good part, and warms to it only once a day.</summary>
    [Test]
    public void VillagersJoinInOnceADay()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map = "overworld";
        (rowan.X, rowan.Y) = (field.X + 1.5f, field.Y + 0.6f);
        Give(player, "snowball", 2);
        Select(player, "snowball");
        int before = player.Relationship("rowan").Points;

        game.Send(player, CommandKind.Use, new Cell(field.X + 1, field.Y));
        player.Activity = PlayerActivity.Idle;
        (rowan.X, rowan.Y) = (field.X + 1.5f, field.Y + 0.6f);
        game.Send(player, CommandKind.Use, new Cell(field.X + 1, field.Y));

        Snow.ShouldBe(0);
        player.Relationship("rowan").Points.ShouldBe(before + 5);
        rowan.Bubble.ShouldNotBeEmpty();
    }

    /// <summary>A bomb takes a snowman down for every screen, and leaves its hat.</summary>
    [Test]
    public void ABombTellsOfTheSnowmanItTook()
    {
        Build();
        game.Farm.ObjectAt(field)!.Text = "straw_hat";
        Cell beside = new(field.X + 1, field.Y);
        game.Stand(player, new Cell(field.X + 2, field.Y));
        game.Hold(player, "bomb");
        game.Send(player, CommandKind.Use, beside);
        game.Context.ChangedCells.Clear();

        game.Run(2.2f);

        game.Farm.ObjectAt(field).ShouldBeNull();
        game.Context.ChangedCells.ShouldContain((game.Farm.Id, game.Farm.Index(field)));
        (player.Inventory.CountOf("straw_hat") + game.State.Drops.Count(drop => drop.Item == "straw_hat")).ShouldBe(1);
    }

    /// <summary>Nothing that will not last the night is set on a pedestal, where it would.</summary>
    [Test]
    public void SnowIsNotShownOnAPedestal()
    {
        MapObject pedestal = new() { Kind = ObjectKind.Placed, Item = "pedestal", Health = 1 };
        game.Farm.Objects[game.Farm.Index(field)] = pedestal;
        game.Hold(player, "snowball", 3);

        game.Send(player, CommandKind.Interact, field);

        pedestal.Text.ShouldBeNull();
        player.Inventory.CountOf("snowball").ShouldBe(3);
    }

    /// <summary>A snowman half built does not keep a pet standing in it from being reached.</summary>
    [Test]
    public void APetInASnowmanIsStillReached()
    {
        Cast(player);
        PetState pet = new() { Id = 900, Kind = "cat", Name = "Tib", Map = game.Farm.Id, X = field.X + 0.5f, Y = field.Y + 0.6f };
        game.State.Pets.Add(pet);
        game.Hold(player, null);

        game.Send(player, CommandKind.Interact, field);

        pet.Petted.ShouldBeTrue();
    }

    /// <summary>The merchant's cart and the town's new torches are not kept away by a snowman.</summary>
    [Test]
    public void SnowmenMakeWay()
    {
        Cell pitch = TestAt.Of("settlement", 27, 18);
        Cell torch = TestAt.Of("settlement", 30, 20);

        foreach (Cell corner in (Cell[])[pitch, TestAt.Of("settlement", 23, 19), TestAt.Of("settlement", 34, 18)])
        {
            for (int y = corner.Y; y < corner.Y + 3; y++)
            {
                for (int x = corner.X; x < corner.X + 3; x++)
                {
                    game.Farm.Objects.Remove(game.Farm.Index(new Cell(x, y)));
                }
            }
        }

        game.Farm.Objects.Remove(game.Farm.Index(torch));
        game.Farm.Objects[game.Farm.Index(pitch)] = new MapObject { Kind = ObjectKind.Figure, Item = "snow_figure", Health = 3, Text = "straw_hat" };
        game.Farm.Objects[game.Farm.Index(torch)] = new MapObject { Kind = ObjectKind.Figure, Item = "snow_figure", Health = 3, Text = "top_hat" };
        game.Arrive("rowan", "marigold");
        game.World.Day = Enumerable.Range(85, 28).First(game.Services.Merchant.Calls);

        game.Services.Merchant.NewDay(game.Context);

        game.Farm.Buildings.ShouldContain(building => building.Id == "merchant" && building.X == pitch.X);
        game.Farm.ObjectAt(pitch).ShouldBeNull();
        game.State.Drops.Single(drop => drop.Item == "straw_hat").Y.ShouldBeGreaterThan(pitch.Y + 2);

        game.World.HomeTier = 1;
        game.Services.Settlement.Grow(game.Context);

        game.Farm.ObjectAt(torch).ShouldNotBeNull().Item.ShouldBe("torch");
        game.State.Drops.ShouldContain(drop => drop.Item == "top_hat");
    }

    private PlayerState Other => game.State.Players.Values.Last();

    private int Snow => player.Inventory.CountOf("snowball");

    private void Gather(Cell cell)
    {
        Select(player, "snowball");
        game.Send(player, CommandKind.Interact, cell);
    }

    private void Select(PlayerState who, string item)
    {
        int slot = who.Inventory.FindIndex(stack => stack?.Item == item);

        if (slot < 0)
        {
            game.Hold(who, null);
            return;
        }

        (who.Inventory[11], who.Inventory[slot]) = (who.Inventory[slot], who.Inventory[11]);
        game.Take(who);
    }

    private void Give(PlayerState who, string item, int count)
        => who.Inventory[20] = new ItemStack { Item = item, Count = count };

    private void Cast(PlayerState who)
    {
        if (who.Inventory.CountOf("snowball") == 0)
        {
            Give(who, "snowball", 1);
        }

        Select(who, "snowball");
        game.Use(who, field);
    }

    private void Build()
    {
        for (int heap = 0; heap < 3; heap++)
        {
            Cast(player);
        }
    }

    /// <summary>Bubbles can be blown at any time of year, and once a day they delight whoever is near.</summary>
    [Test]
    public void BubblesDelightWhoeverIsNear()
    {
        game.Hold(player, "bubble_wand");
        game.Use(player, field);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "bubbles");
        player.Bubbled.ShouldBe(0);
        game.Run(1);

        game.Meet(player, "rowan");
        int before = player.Relationship("rowan").Points;
        game.Use(player, field);
        player.Relationship("rowan").Points.ShouldBeGreaterThan(before);
        player.Bubbled.ShouldBe(game.World.Day);
        game.Run(1);

        int after = player.Relationship("rowan").Points;
        game.Context.Events.Clear();
        game.Use(player, field);
        player.Relationship("rowan").Points.ShouldBe(after);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "bubbles");
        player.Inventory.CountOf("bubble_wand").ShouldBe(1);
    }

    /// <summary>A bark boat sails only on water, its full nine tiles in a gale, and a neighbor close by waves it off once a day.</summary>
    [Test]
    public void ABarkBoatSailsFartherInAGale()
    {
        game.Meet(player, "rowan");
        game.Hold(player, "bark_boat");
        game.Use(player, field);
        game.Context.Events.ShouldNotContain(happened => happened.Text == "bark_boat");

        Cell beside = new((int)player.X, (int)player.Y);
        player.Facing = Direction.Right;

        for (int step = 1; step <= 12; step++)
        {
            Cell water = beside with { X = beside.X + step };
            game.Farm.SetGround(water, Ground.Water);
            game.Farm.Objects.Remove(game.Farm.Index(water));
        }

        game.Run(1);
        game.World.Weather = Weather.Storm;
        int before = player.Relationship("rowan").Points;
        game.Use(player, beside with { X = beside.X + 1 });

        // The distance and the way it goes travel as one number.
        game.Context.Events.ShouldContain(happened => happened.Text == "bark_boat" && happened.Value == (9 * 4) + (int)Direction.Right);
        game.World.Total("voyages").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBeGreaterThan(before);
        player.Sailed.ShouldBe(game.World.Day);
        player.Inventory.CountOf("bark_boat").ShouldBe(1);
    }

    /// <summary>Stones balance on a cairn until it takes no more or comes down, and none is ever lost.</summary>
    /// <summary>Two boats set down close together race, and both farmers hear which got farther.</summary>
    [Test]
    public void BarkBoatsSetDownTogetherRace()
    {
        Cell beside = new((int)player.X, (int)player.Y);

        foreach (int row in (int[])[0, 1])
        {
            for (int step = 1; step <= 12; step++)
            {
                Cell water = new(beside.X + step, beside.Y + row);
                game.Farm.SetGround(water, step <= (row == 0 ? 2 : 12) ? Ground.Water : Ground.Grass);
                game.Farm.Objects.Remove(game.Farm.Index(water));
            }
        }

        game.Stand(Other, beside with { Y = beside.Y + 1 });
        game.Hold(player, "bark_boat");
        game.Hold(Other, "bark_boat");
        (player.Facing, Other.Facing) = (Direction.Right, Direction.Right);
        game.Use(player, beside with { X = beside.X + 1 });
        game.Run(1);
        game.Use(Other, new Cell(beside.X + 1, beside.Y + 1));
        Other.Rival.ShouldBe(player.Id);
        game.Context.Events.Clear();

        game.Run(6);

        game.Messages.ShouldContain($"{Other.Name}'s bark boat outsails {player.Name}'s, 3 tiles to 2!");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "fairy" && happened.X == Other.X);
        Other.Rival.ShouldBeNull();
    }

    [Test]
    public void ACairnGrowsOrFallsAndLosesNoStone()
    {
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Placed, Item = "cairn", Health = 1 };
        MapObject cairn = game.Farm.ObjectAt(field)!;
        game.Hold(player, "stone", 99);
        int tallest = 0;
        bool fell = false;

        for (int stone = 0; stone < 60; stone++)
        {
            if (cairn.Look == game.Services.Catalog.CairnHeight)
            {
                player.Inventory.Add(game.Services.Catalog.Items["stone"], cairn.Look);
                cairn.Look = 0;
            }

            int before = cairn.Look;
            game.Use(player, field);
            game.Run(0.6f);
            tallest = Math.Max(tallest, cairn.Look);
            fell |= cairn.Look == 0 && before > 0;

            int lying = game.State.Drops.Where(drop => drop.Item == "stone").Sum(drop => drop.Count);
            (player.Inventory.CountOf("stone") + cairn.Look + lying).ShouldBe(99);
        }

        fell.ShouldBeTrue();
        tallest.ShouldBeInRange(3, 8);
    }

    /// <summary>An angel wants clear snow or sand to lie in, and only the first of a day counts.</summary>
    [Test]
    public void AnAngelWantsSnowOrSand()
    {
        game.Stand(player, field);
        game.World.Day = 1;
        Angel();
        game.World.Total("angels").ShouldBe(0);
        game.Messages.ShouldContain("An angel wants clear snow or sand.");
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.Emote);

        game.World.Day = 85;
        Angel();
        Angel();

        game.World.Total("angels").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "angel_snow");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Emote && happened.Value == 5);
    }

    private void Angel()
    {
        // Gestures are paced, so each waits out the last.
        game.Run(1.1f);
        game.Send(player, CommandKind.Emote, number: 5);
    }
}
