namespace Markwardt.TownSim;

/// <summary>Tests of the smoke, dust, petals and hops that make a map feel alive.</summary>
internal sealed class AmbienceTests(Node testScene) : TestClass(testScene)
{
    private readonly Rect2 view = new(0, 0, 4000, 4000);
    private readonly Waters waters = new(_ => 16);
    private Node2D layer = null!;
    private IArt art = null!;
    private TestGame game = null!;
    private Ambience ambience = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the end of loading.</returns>
    [SetupAll]
    public async Task SetupAll()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Starts a world with an empty layer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        ambience = new Ambience(art);
        layer = new Node2D();
        TestScene.AddChild(layer);
        game.State.Phase = DayPhase.Morning;
        game.World.Weather = Weather.Sunny;
        game.World.Day = 10;
    }

    /// <summary>Removes the layer.</summary>
    [Cleanup]
    public void Cleanup()
        => layer.Free();

    /// <summary>Walking over bare ground raises dust at every stride, and on grass raises nothing.</summary>
    [Test]
    public void FootstepsRaiseDust()
    {
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        player.Moving = true;

        for (int x = 20; x < 30; x++)
        {
            game.Farm.SetGround(TestAt.Of("settlement", x, 20), Ground.Dirt);
            game.Farm.SetGround(TestAt.Of("settlement", x, 22), Ground.Grass);
        }

        Walk(player, 20, 20, 10);
        Effects("fx_mote").ShouldBeGreaterThan(2);

        layer.GetChildren().ToList().ForEach(child => child.Free());
        game.Stand(player, TestAt.Of("settlement", 20, 22));
        Walk(player, 20, 22, 10);
        layer.GetChildCount().ShouldBe(0);
    }

    /// <summary>Snow keeps a print of each foot for a while, to one side and then the other, and grass keeps none until it snows.</summary>
    [Test]
    public void SnowKeepsFootprints()
    {
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 22));
        player.Moving = true;

        for (int x = 20; x < 30; x++)
        {
            game.Farm.SetGround(TestAt.Of("settlement", x, 22), Ground.Grass);
        }

        Walk(player, 20, 22, 10);
        Effects("fx_print_side").ShouldBe(0);

        game.World.Day = 91;
        game.World.Season.ShouldBe(Season.Winter);
        player.Facing = Direction.Right;
        Walk(player, 20, 22, 10);

        List<Sprite2D> prints = [.. layer.GetChildren().OfType<Sprite2D>().Where(print => print.Texture == art.Get("fx_print_side"))];
        prints.Count.ShouldBeGreaterThan(2);
        prints[0].Position.Y.ShouldNotBe(prints[1].Position.Y);
        prints.ShouldAllBe(print => print.Offset.Y > 0);
    }

    /// <summary>Wading through a pool leaves rings on the water, and standing still leaves nothing.</summary>
    [Test]
    public void WadingMakesRipples()
    {
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        player.Moving = false;

        for (int x = 20; x < 30; x++)
        {
            game.Farm.SetGround(TestAt.Of("settlement", x, 20), Ground.Onsen);
        }

        Walk(player, 20, 20, 10);
        layer.GetChildCount().ShouldBe(0);
        player.Moving = true;
        Walk(player, 20, 20, 10);
        layer.GetChildren().OfType<Ripple>().Count().ShouldBeGreaterThan(2);
    }

    /// <summary>A swing of the can throws drops, and a swing of the hoe throws up dirt.</summary>
    [Test]
    public void SwingsMakeAMark()
    {
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        game.Hold(player, "watering_can");
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        layer.GetChildCount().ShouldBe(0);

        player.Swings++;
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_drop").ShouldBe(6);

        game.Hold(player, "hoe");
        player.Swings++;
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_mote").ShouldBe(3);
    }

    /// <summary>A seed that goes into soil that had no crop throws up dirt, and what was already growing when the map was first seen does not.</summary>
    [Test]
    public void SowingRaisesDirt()
    {
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 30, 30))] = new SoilState { Crop = "parsnip" };
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 31, 30))] = new SoilState();
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_mote").ShouldBe(0);

        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 31, 30))].Crop = "corn";
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_mote").ShouldBe(2);

        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_mote").ShouldBe(2);

        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 31, 30))].Crop = null;
        game.Farm.Soil.Remove(game.Farm.Index(TestAt.Of("settlement", 30, 30)));
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 30, 30))] = new SoilState { Crop = "kale" };
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("fx_mote").ShouldBe(4);
    }

    /// <summary>What is picked up hops once, and what was already carried does not.</summary>
    [Test]
    public void PickingUpHops()
    {
        PlayerState player = game.Player;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 3 };
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        layer.GetChildCount().ShouldBe(0);

        player.Inventory[20]!.Count = 8;
        player.Inventory[21] = new ItemStack { Item = "stone", Count = 1 };
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        Effects("item_wood").ShouldBe(1);
        Effects("item_stone").ShouldBe(1);

        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        layer.GetChildCount().ShouldBe(2);

        player.Inventory[20]!.Count = 1;
        ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        layer.GetChildCount().ShouldBe(2);
    }

    /// <summary>Chimneys smoke of an evening and through the winter, and not on a bright morning.</summary>
    [Test]
    public void ChimneysSmokeWhenItIsCold()
    {
        game.Farm.Buildings.Add(new BuildingState { Id = "house_bram", Sprite = "house_bram_3", X = 10, Y = 10, Width = 6, Height = 5 });
        game.Farm.Buildings.Add(new BuildingState { Id = "tavern", Sprite = "tavern", X = 30, Y = 10, Width = 7, Height = 6 });
        game.Farm.Buildings.Add(new BuildingState { Id = "house_rowan", Sprite = "house_rowan_0", X = 50, Y = 10, Width = 3, Height = 3 });
        ambience.Step(layer, game.State, game.Farm, waters, game.Player.Id, view, 0.6f);
        layer.GetChildCount().ShouldBe(0);

        game.State.Phase = DayPhase.Evening;
        ambience.Step(layer, game.State, game.Farm, waters, game.Player.Id, view, 0.6f);
        Effects("fx_puff").ShouldBe(5);

        layer.GetChildren().ToList().ForEach(child => child.Free());
        game.State.Phase = DayPhase.Morning;
        game.World.Day = 100;
        ambience.Step(layer, game.State, game.Farm, waters, game.Player.Id, view, 0.6f);
        Effects("fx_puff").ShouldBe(5);

        layer.GetChildren().ToList().ForEach(child => child.Free());
        ambience.Step(layer, game.State, game.Farm, waters, game.Player.Id, new Rect2(-5000, -5000, 10, 10), 0.6f);
        layer.GetChildCount().ShouldBe(0);
    }

    /// <summary>Blossoming trees shed petals in spring, and oaks leaves in the fall, and nothing falls in summer.</summary>
    [Test]
    public void TreesLetGoOfPetalsAndLeaves()
    {
        Sprite2D blossom = new() { Position = new Vector2(100, 100), Texture = art.Get("tree_fruit_spring") };
        Sprite2D oak = new() { Position = new Vector2(200, 100), Texture = art.Get("tree_oak_fall") };
        Sprite2D pine = new() { Position = new Vector2(300, 100), Texture = art.Get("tree_pine") };
        ambience.Canopy(blossom, "tree_fruit_spring", Season.Spring);
        ambience.Canopy(oak, "tree_oak_fall", Season.Fall);
        ambience.Canopy(pine, "tree_pine", Season.Fall);
        TestScene.AddChild(blossom);
        TestScene.AddChild(oak);
        TestScene.AddChild(pine);

        game.World.Day = 60;
        Run(40);
        Effects("fx_fall_leaf").ShouldBeGreaterThan(0);
        Effects("fx_petal").ShouldBe(0);
        layer.GetChildren().ToList().ForEach(child => child.Free());
        game.World.Day = 10;
        Run(40);
        Effects("fx_petal").ShouldBeGreaterThan(0);
        Effects("fx_fall_leaf").ShouldBe(0);

        layer.GetChildren().ToList().ForEach(child => child.Free());
        game.World.Day = 40;
        Run(40);
        layer.GetChildCount().ShouldBe(0);

        blossom.Free();
        layer.GetChildren().ToList().ForEach(child => child.Free());
        ambience.Clear();
        game.World.Day = 60;
        Run(10);
        layer.GetChildCount().ShouldBe(0);
        oak.Free();
        pine.Free();
    }

    private void Walk(PlayerState player, float x, float y, int strides)
    {
        Cell origin = TestAt.Of("settlement", (int)x, (int)y);

        for (int stride = 0; stride < strides; stride++)
        {
            player.X = origin.X + 0.5f + (stride * 0.5f);
            player.Y = origin.Y + 0.6f;
            ambience.Step(layer, game.State, game.Farm, waters, player.Id, view, 0.1f);
        }
    }

    private void Run(int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            ambience.Step(layer, game.State, game.Farm, waters, game.Player.Id, view, 0.3f);
        }
    }

    private int Effects(string sprite)
        => layer.GetChildren().OfType<Effect>().Count(effect => effect.Texture == art.Get(sprite));
}
