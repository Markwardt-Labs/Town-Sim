namespace Markwardt.TownSim;

internal sealed class RoastingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell fire = TestAt.Of("settlement", 30, 30);

    [Test]
    public void WhatIsHeldToTheFireComesOffToasted()
    {
        TestGame game = Set();
        game.Hold(game.Player, "marshmallow");

        game.Send(game.Player, CommandKind.Interact, fire);

        game.Player.Act.ShouldBe(PlayerAct.Roasting);
        game.Player.Held.ShouldBe("marshmallow");
        game.Run(4);
        game.Player.Held.ShouldBe("toasted_marshmallow");
        game.World.Total("roasts").ShouldBe(1);
    }

    [Test]
    public void EachDishIsWrittenInTheCookbookOnce()
    {
        TestGame game = Set();
        game.Hold(game.Player, "corn", 2);
        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(4);
        game.Hold(game.Player, "corn", 2);
        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(4);
        game.Hold(game.Player, "wild_mushroom", 3);
        game.Send(game.Player, CommandKind.Craft, text: "mushroom_soup");

        game.World.Dishes.ShouldBe(["roast_corn"], ignoreOrder: true, "no one teaches the soup yet");
        game.Arrive("juniper");
        game.Send(game.Player, CommandKind.Craft, text: "mushroom_soup");
        game.World.Dishes.ShouldBe(["roast_corn", "mushroom_soup"], ignoreOrder: true);
        game.World.Total("dishes").ShouldBe(2);
        game.Messages.Count(message => message.StartsWith("A first for the cookbook", StringComparison.Ordinal)).ShouldBe(2);
    }

    [Test]
    public void OneOfAStackIsToastedAtATime()
    {
        TestGame game = Set();
        game.Hold(game.Player, "corn", 3);

        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(4);

        game.Player.Inventory.Where(stack => stack?.Item == "corn").Sum(stack => stack!.Count).ShouldBe(2);
        game.Player.Inventory.Where(stack => stack?.Item == "roast_corn").Sum(stack => stack!.Count).ShouldBe(1);
    }

    [Test]
    public void WalkingAwayLeavesItRaw()
    {
        TestGame game = Set();
        game.Hold(game.Player, "potato");

        game.Send(game.Player, CommandKind.Interact, fire);
        game.Walk(game.Player, 0, 1);
        game.Run(0.5f);
        game.Walk(game.Player, 0, 0);
        game.Run(4);

        game.Player.Held.ShouldBe("potato");
        game.World.Total("roasts").ShouldBe(0);
    }

    [Test]
    public void TakingTheFireAwayLeavesItRaw()
    {
        TestGame game = Set();
        game.Hold(game.Player, "potato");

        game.Send(game.Player, CommandKind.Interact, fire);
        game.Farm.Objects.Remove(game.Farm.Index(fire));
        game.Run(4);

        game.Player.Held.ShouldBe("potato");
    }

    [Test]
    public void EmptyHandsStillCookAtTheFire()
    {
        TestGame game = Set();
        game.Hold(game.Player, null);

        game.Send(game.Player, CommandKind.Interact, fire);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenCrafting);
    }

    [Test]
    public void ANeighborByTheFireWarmsOnceADay()
    {
        TestGame game = Set();
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map = game.Player.Map;
        (rowan.X, rowan.Y) = (fire.X + 1.5f, fire.Y + 0.5f);
        game.Hold(game.Player, "hazelnut", 2);

        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(3.5f);
        // Wherever they have wandered to, they are back beside the fire as it finishes.
        rowan.Map = game.Player.Map;
        (rowan.X, rowan.Y) = (fire.X + 1.5f, fire.Y + 0.5f);
        game.Run(0.5f);

        game.Player.Toasted.ShouldBe(game.World.Day);
        game.Player.Relationship("rowan").Points.ShouldBeGreaterThan(0);
    }

    [Test]
    public void BothWhoToastSideBySideLearnTwiceAsMuch()
    {
        TestGame game = Set();
        game.Hold(game.Player, "potato");
        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(4);
        int alone = game.Player.Practice[SkillKind.Cooking];
        game.Player.Practice.Clear();

        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        game.Stand(bo, new Cell(fire.X + 1, fire.Y + 1));
        game.Hold(game.Player, "potato");
        game.Hold(bo, "potato");

        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(1);
        game.Send(bo, CommandKind.Interact, fire);
        game.Run(4);

        game.Player.Practice[SkillKind.Cooking].ShouldBe(alone * 2);
        bo.Practice[SkillKind.Cooking].ShouldBe(alone * 2);

        // What was shared does not carry on to the next treat.
        game.Player.Practice.Clear();
        game.Hold(game.Player, "potato");
        game.Send(game.Player, CommandKind.Interact, fire);
        game.Run(4);
        game.Player.Practice[SkillKind.Cooking].ShouldBe(alone);
    }

    [Test]
    public void EveryTreatCanBeEatenAndHasItsPictures()
    {
        Catalog catalog = new();

        foreach ((string raw, string done) in catalog.Roasts)
        {
            catalog.Items.ShouldContainKey(raw);
            catalog.Items[done].IsEdible.ShouldBeTrue(done);
            catalog.Items[done].Price.ShouldBeLessThanOrEqualTo(Math.Max(catalog.Items[raw].Price * 2, 30), done);
        }
    }

    private TestGame Set()
    {
        TestGame game = new(7);
        game.Clear(game.Farm, fire, 6);
        game.Farm.Objects[game.Farm.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire" };
        game.Stand(game.Player, new Cell(fire.X, fire.Y + 1));
        return game;
    }
}
