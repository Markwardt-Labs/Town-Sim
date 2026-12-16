namespace Markwardt.TownSim;

/// <summary>Tests of stepping up close behind the things that stand: only their foot is solid to farmers, and one behind a thing still stands on the tile above it.</summary>
internal sealed class BehindTests(Node testScene) : TestClass(testScene)
{
    private readonly Movement movement = new();
    private readonly Cell thing = new(4, 4);
    private MapState map = null!;

    /// <summary>Makes an open field.</summary>
    [Setup]
    public void Setup()
        => map = new MapState { Id = "test", Width = 10, Height = 10, Tiles = new byte[100] };

    /// <summary>A farmer walks down into the upper part of the tile of a tree, a rock, a fence or a chest, where others stop at its edge.</summary>
    [Test]
    public void FarmersStepUpBehindWhatStands()
    {
        foreach ((ObjectKind kind, string item) in new[] { (ObjectKind.Tree, "tree_oak"), (ObjectKind.Rock, "rock"), (ObjectKind.Scenery, "bush"), (ObjectKind.Placed, "fence"), (ObjectKind.Placed, "chest") })
        {
            Put(thing, kind, item);

            float close = WalkDown(true);
            float apart = WalkDown(false);

            close.ShouldBeInRange(thing.Y + 0.15f, thing.Y + 0.25f, item);
            apart.ShouldBeLessThan(thing.Y - 0.1f, item);
        }
    }

    /// <summary>Walls, buildings and beds fill their tiles for farmers too.</summary>
    [Test]
    public void GroundBuildingsAndBedsFillTheirTiles()
    {
        map.SetGround(thing, Ground.Wall);
        WalkDown(true).ShouldBeLessThan(thing.Y - 0.1f, "a wall");

        map.SetGround(thing, Ground.Grass);
        map.Buildings.Add(new BuildingState { X = thing.X, Y = thing.Y, Width = 1, Height = 1 });
        WalkDown(true).ShouldBeLessThan(thing.Y - 0.1f, "a building");

        map.Buildings.Clear();
        Put(thing, ObjectKind.Bed, "bed");
        WalkDown(true).ShouldBeLessThan(thing.Y - 0.1f, "a bed");
    }

    /// <summary>The open strip is too shallow to walk through, between two things one above the other or cornerwise.</summary>
    [Test]
    public void NobodySlipsBetweenThingsStacked()
    {
        foreach (int lean in (int[])[0, 1])
        {
            map.Objects.Clear();

            for (int y = 0; y < map.Height; y++)
            {
                Put(new Cell(thing.X + (y % 2 * lean), y), ObjectKind.Placed, "fence");
            }

            for (float height = 1; height < 8; height += 0.01f)
            {
                (float x, float y) = (2.5f, height);

                if (!movement.Fits(map, x, y, close: true))
                {
                    continue;
                }

                for (int step = 0; step < 100; step++)
                {
                    (x, y) = movement.Move(map, x, y, 0.05f, 0, close: true);
                }

                x.ShouldBeLessThan(thing.X + 1, $"at {height} leaning {lean}");
            }
        }
    }

    /// <summary>Feet that have stepped up behind a thing are still on the tile above it, while open ground is told as before.</summary>
    [Test]
    public void OneBehindAThingStandsOnTheTileAboveIt()
    {
        map.Underfoot(4.5f, 4.2f).ShouldBe(thing);

        Put(thing, ObjectKind.Rock, "rock");

        map.Underfoot(4.5f, 4.2f).ShouldBe(new Cell(4, 3));
        map.Underfoot(4.5f, 3.6f).ShouldBe(new Cell(4, 3));
        map.Underfoot(4.5f, 4.6f).ShouldBe(thing, "something set right on top of them is underfoot");
    }

    /// <summary>A farmer walking down the keys comes to rest behind a rock, strikes no blow through it and hits it with a snowball thrown down.</summary>
    [Test]
    public void TheGameKnowsWhereOneBehindAThingStands()
    {
        TestGame game = new(7, "Ada", "Bea");
        PlayerState player = game.Player;
        PlayerState friend = game.State.Players.Values.Last();
        Cell rock = TestAt.Of("settlement", 40, 36);
        game.World.Day = 85;
        game.Clear(game.Farm, rock, 4);
        game.Farm.Objects[game.Farm.Index(rock)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 3 };
        game.Stand(player, new Cell(rock.X, rock.Y - 2));
        game.Stand(friend, new Cell(rock.X, rock.Y + 2));

        game.Walk(player, 0, 1);
        game.Run(1);
        game.Walk(player, 0, 0);

        player.Y.ShouldBeInRange(rock.Y, rock.Y + 0.25f);
        EnemyState enemy = new() { Map = game.Farm.Id, X = rock.X + 0.5f, Y = rock.Y + 1.6f };
        game.Services.Combat.Shielded(game.Context, player, enemy).ShouldBeTrue("the rock is between them");

        game.Hold(player, "snowball", 2);
        game.Use(player, new Cell(rock.X, rock.Y + 2));

        game.Messages.ShouldNotContain("You got Bea!");
    }

    private void Put(Cell cell, ObjectKind kind, string item)
        => map.Objects[map.Index(cell)] = new MapObject { Kind = kind, Item = item };

    private float WalkDown(bool close)
    {
        (float x, float y) = (thing.X + 0.5f, 2.5f);

        for (int step = 0; step < 100; step++)
        {
            (x, y) = movement.Move(map, x, y, 0, 0.02f, close: close);
        }

        return y;
    }
}
