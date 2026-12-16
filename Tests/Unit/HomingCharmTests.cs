namespace Markwardt.TownSim;

/// <summary>Tests of the charm that takes a farmer home.</summary>
internal sealed class HomingCharmTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell step;
    private Cell far;

    /// <summary>Gives a player two charms far from home.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        Cell door = game.Services.Generator.DoorOf("player");
        step = new Cell(door.X, door.Y + 1);
        far = TestAt.Of("settlement", 14, 34);
        game.Stand(player, far);
        game.Hold(player, "homing_charm", 2);
    }

    /// <summary>The charm takes its user to the home doorstep from anywhere and is used up.</summary>
    [Test]
    public void TheCharmGoesHome()
    {
        foreach (string map in (string[])["settlement", "forest", "home", "mine1"])
        {
            game.Stand(player, map is "settlement" or "forest" ? TestAt.Of(map, 5, 5) : new Cell(5, 5), map);
            player.Inventory[11] = new ItemStack { Item = "homing_charm", Count = 2 };

            Use();

            game.State.AreaOf(player).ShouldBe("settlement", map);
            player.X.ShouldBe(step.X + 0.5f, 0.001f);
            player.Y.ShouldBe(step.Y + 0.6f, 0.001f);
            player.Inventory.CountOf("homing_charm").ShouldBe(1, map);
        }
    }

    /// <summary>The doorstep is solid ground to arrive on.</summary>
    [Test]
    public void TheDoorstepIsClear()
    {
        Use();

        float x = player.X;
        float y = player.Y;
        game.Walk(player, 0, 1);
        game.Run(0.3f);

        (player.X == x && player.Y == y).ShouldBeFalse();
    }

    /// <summary>On the doorstep already, the charm is kept.</summary>
    [Test]
    public void AtHomeTheCharmIsKept()
    {
        game.Stand(player, step);

        Use();

        player.Inventory.CountOf("homing_charm").ShouldBe(2);
        game.Messages.ShouldContain("You are already on your doorstep.");
    }

    /// <summary>It is not used while fishing, asleep, talking or knocked down.</summary>
    [Test]
    public void ABusyFarmerStaysPut()
    {
        foreach (PlayerActivity activity in (PlayerActivity[])[PlayerActivity.Casting, PlayerActivity.Reeling, PlayerActivity.Sleeping, PlayerActivity.Downed, PlayerActivity.Swinging])
        {
            player.Activity = activity;
            Use();

            ShouldStay(activity.ToString());
        }

        player.Activity = PlayerActivity.Idle;
        player.Conversation = new Conversation { Villager = "rowan" };
        Use();

        ShouldStay("talking");
    }

    /// <summary>The charm is made two at a time, as Elowen teaches.</summary>
    [Test]
    public void TheCharmCanBeCrafted()
    {
        RecipeInfo recipe = game.Services.Catalog.Recipes.Single(known => known.Output == "homing_charm");

        recipe.Count.ShouldBe(2);
        recipe.Teacher.ShouldBe("elowen");
    }

    private void ShouldStay(string why)
    {
        player.X.ShouldBe(far.X + 0.5f, 0.001f, why);
        player.Y.ShouldBe(far.Y + 0.6f, 0.001f, why);
        player.Inventory.CountOf("homing_charm").ShouldBe(2, why);
    }

    private void Use()
        => game.Send(player, CommandKind.Use, new Cell((int)player.X + 6, (int)player.Y));
}
