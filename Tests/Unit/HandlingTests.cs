namespace Markwardt.TownSim;

/// <summary>Tests of things that must not be lost, doubled or wasted by an ordinary press of a button.</summary>
internal sealed class HandlingTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>The pan and the ball are for keeping, so talking to a neighbor with one in hand does not give it away.</summary>
    [Test]
    public void ReusableThingsAreNotGivenAway()
    {
        Cell rowan = game.Meet(player, "rowan");

        foreach (string item in (string[])["gold_pan", "toy_ball"])
        {
            player.Conversation = null;
            game.Hold(player, item);

            game.Send(player, CommandKind.Interact, rowan);

            player.Inventory.CountOf(item).ShouldBe(1, item);
            game.Services.Catalog.Items[item].IsGift.ShouldBeFalse();
        }
    }

    /// <summary>A hat is made one at a time, and a tool already carried is not made again.</summary>
    [Test]
    public void WhatTakesASlotIsNotMadeTwiceOver()
    {
        RecipeInfo hat = game.Services.Catalog.Recipes.First(recipe => game.Services.Catalog.Items[recipe.Output].Kind == ItemKind.Hat && recipe.Teacher is not null && recipe.Home == 0 && recipe.Renown == 0);
        game.Arrive(hat.Teacher!);
        game.Stand(player, TestAt.Of("settlement", 10, 30));
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 11, 30))] = new MapObject { Kind = ObjectKind.Placed, Item = "workbench", Health = 1 };

        foreach ((string part, int count) in hat.Ingredients)
        {
            player.Inventory.Add(game.Services.Catalog.Items[part], count * 5);
        }

        game.Send(player, CommandKind.Craft, text: hat.Output, number: 5);

        player.Inventory.CountOf(hat.Output).ShouldBe(1);

        RecipeInfo tool = game.Services.Catalog.Recipes.First(recipe => recipe.Output == "diving_helmet");
        game.Arrive(tool.Teacher!);
        game.State.Villagers[tool.Teacher!].HomeTier = tool.Home;

        foreach ((string part, int count) in tool.Ingredients)
        {
            player.Inventory.Add(game.Services.Catalog.Items[part], count * 2);
        }

        game.Send(player, CommandKind.Craft, text: tool.Output);
        game.Send(player, CommandKind.Craft, text: tool.Output);

        player.Inventory.CountOf(tool.Output).ShouldBe(1);
    }

    /// <summary>Strider's Reel is kept when something is already speeding the singer for as long.</summary>
    [Test]
    public void ASongWithNothingToAddIsKept()
    {
        game.World.Songs.Add("strider");
        player.StrideUntil = game.State.Phase.BoostEnds;

        game.Send(player, CommandKind.PlaySong, text: "strider");

        player.Act.ShouldNotBe(PlayerAct.Playing);
        game.Messages.ShouldContain("Your feet are light enough already.");
    }

    /// <summary>A neighbor's home hangs something of their trade on a clear stretch of wall, between the windows.</summary>
    [Test]
    public void EachHomeShowsItsOwnersTrade()
    {
        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            for (int tier = 1; tier < 4; tier++)
            {
                MapState room = game.Services.Generator.Interior("house_" + info.Id, tier, new Cell(5, 5));
                game.Services.Generator.Furnish(room, info.Furniture, _ => true);

                Furnishing hung = room.Furnishings().Single(piece => piece.Sprite == "decor_trade_" + info.Id);

                room.ObjectAt(new Cell(hung.Cell.X, 2)).ShouldBeNull();
                room.Furnishings().Count(piece => piece.Cell == hung.Cell).ShouldBe(1);
                game.Services.Catalog.Walls.Select(style => style.Id).Append("").ShouldContain(info.Room.Wall ?? "");
                game.Services.Catalog.Floors.Select(style => style.Id).Append("").ShouldContain(info.Room.Floor ?? "");
            }
        }
    }
}
