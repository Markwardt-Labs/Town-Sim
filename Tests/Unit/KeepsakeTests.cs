namespace Markwardt.TownSim;

/// <summary>Tests of neighbors losing what they treasure.</summary>
internal sealed class KeepsakeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world a few days in, with one neighbor.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");
        game.World.Day = 5;
    }

    /// <summary>Sooner or later a neighbor loses their keepsake, which lies on a tile that can be reached.</summary>
    [Test]
    public void AKeepsakeIsLost()
    {
        Lose();

        game.World.LostBy.ShouldBe("rowan");
        game.World.LostMap.ShouldBe(game.Farm.Id);
        game.World.LostWhere.ShouldBe("around the farm");
        Cell cell = game.Farm.CellAt(game.World.LostCell);
        game.Farm.AreaAt(cell).ShouldBe("settlement");
        game.Farm.ObjectAt(cell)!.Kind.ShouldBe(ObjectKind.Keepsake);
        game.Farm.IsBlocked(cell).ShouldBeFalse();
        game.Services.Pathfinder.Find(game.Farm, game.Farm.PlaceOf("settlement", "plaza"), cell).ShouldNotBeEmpty();
        game.Messages.ShouldContain("Rowan has lost their carpenter's pencil somewhere around the farm.");
    }

    /// <summary>Nobody loses anything on the first days, or when nobody has moved in.</summary>
    [Test]
    public void SomeoneHasToBeThereToLoseIt()
    {
        game.World.Day = 2;
        Mornings(40);
        game.World.LostBy.ShouldBeNull();

        game.World.Day = 5;
        game.State.Villagers["rowan"].Arrived = false;
        Mornings(40);
        game.World.LostBy.ShouldBeNull();
    }

    /// <summary>Picked up and handed back, it pays, warms the friendship and counts.</summary>
    [Test]
    public void FoundAndReturned()
    {
        Lose();
        Cell cell = game.Farm.CellAt(game.World.LostCell);
        game.Clear(game.Farm, new Cell(cell.X - 1, cell.Y), 0);
        game.Stand(player, new Cell(cell.X - 1, cell.Y));
        game.Hold(player, null);

        Give();
        game.World.LostBy.ShouldBe("rowan");

        game.Send(player, CommandKind.Interact, cell);
        game.World.LostFound.ShouldBeTrue();
        game.Farm.ObjectAt(cell).ShouldBeNull();

        int money = game.World.Money;
        Give();
        game.World.LostBy.ShouldBeNull();
        game.World.Money.ShouldBe(money + 150);
        game.World.Total("keepsakes").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(125);
        game.State.Villagers["rowan"].Bubble.ShouldStartWith("My pencil!");

        Give();
        game.World.Money.ShouldBe(money + 150);
    }

    /// <summary>Built over, it turns up elsewhere, and it is never given up on however long it lies.</summary>
    [Test]
    public void NeverLostForGood()
    {
        Lose();
        game.Farm.Objects.Remove(game.World.LostCell);
        game.World.Day++;
        game.Services.Keepsakes.NewDay(game.Context);
        game.Farm.ObjectAt(game.Farm.CellAt(game.World.LostCell))!.Kind.ShouldBe(ObjectKind.Keepsake);

        int cell = game.World.LostCell;
        game.World.Day += 60;
        game.Services.Keepsakes.NewDay(game.Context);
        game.World.LostBy.ShouldBe("rowan");
        game.Farm.ObjectAt(game.Farm.CellAt(cell))!.Kind.ShouldBe(ObjectKind.Keepsake);
        game.Messages.ShouldNotContain("Rowan turned up their carpenter's pencil after all.");
    }

    /// <summary>One already picked up stays with its finder, however long the walk back takes.</summary>
    [Test]
    public void AFoundKeepsakeWaitsForItsReturn()
    {
        Lose();
        game.Services.Keepsakes.Find(game.Context, player, game.Farm, game.Farm.CellAt(game.World.LostCell));

        game.World.Day += 30;
        game.Services.Keepsakes.NewDay(game.Context);

        game.World.LostBy.ShouldBe("rowan");
        Give();
        game.World.LostBy.ShouldBeNull();
        game.World.Total("keepsakes").ShouldBe(1);
    }

    /// <summary>Every villager has something to lose, with a picture of it.</summary>
    [Test]
    public void EveryoneTreasuresSomething()
    {
        game.Services.Catalog.Keepsakes.Select(keepsake => keepsake.Villager).ShouldBe(game.Services.Catalog.Villagers.Select(villager => villager.Id), ignoreOrder: true);
    }

    private void Mornings(int count)
    {
        for (int morning = 0; morning < count && game.World.LostBy is null; morning++)
        {
            game.Services.Keepsakes.NewDay(game.Context);
        }
    }

    private void Lose()
    {
        Mornings(100);
        game.World.LostBy.ShouldNotBeNull();
    }

    private void Give()
    {
        player.Conversation = new Conversation { Villager = "rowan" };
        game.Send(player, CommandKind.ReturnKeepsake, text: "rowan");
        player.Conversation = null;
    }
}
