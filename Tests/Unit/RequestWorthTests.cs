namespace Markwardt.TownSim;

/// <summary>Tests that a request never pays more than buying what goes into it.</summary>
internal sealed class RequestWorthTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game with an asker.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive("rowan");
    }

    /// <summary>Goods made from shop goods are capped at the shop's price of the makings.</summary>
    [Test]
    public void RewardsStayBelowTheCostOfTheMakings()
    {
        foreach (string item in (string[])["cheese", "mayonnaise"])
        {
            MachineRecipe recipe = game.Services.Catalog.Machines.First(recipe => recipe.Output == item && recipe.Input is not null);
            float cost = Shelf(recipe.Input!) * recipe.InputCount / recipe.Count;
            int plain = game.Services.Catalog.Items[item].Price * 2 * 2;

            int reward = Ask(item, 2);

            reward.ShouldBeLessThanOrEqualTo((int)MathF.Ceiling(cost * 2), item);
            reward.ShouldBeLessThanOrEqualTo(plain, item);
        }
    }

    /// <summary>Goods nobody can buy the makings of still pay twice their price.</summary>
    [Test]
    public void WhatCannotBeBoughtPaysInFull()
        => Ask("wine_grape", 1).ShouldBe(Math.Max(60, game.Services.Catalog.Items["wine_grape"].Price * 2));

    /// <summary>A catch from a crab pot pays in full, and not the price of the bait that drew it in.</summary>
    [Test]
    public void ACrabPotsCatchIsNotPricedAsItsBait()
    {
        game.Arrive("finn");

        Ask("lobster", 2).ShouldBe(game.Services.Catalog.Items["lobster"].Price * 4);
    }

    private float Shelf(string item)
        => game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock).Where(offer => offer.Item == item).Min(offer => (float)offer.Price / offer.Count);

    private int Ask(string item, int count)
    {
        game.World.Requests.Clear();
        game.NewsDay();
        game.Player.Inventory[20] = new ItemStack { Item = item, Count = 1 };
        game.Services.Director.PostRequest(game.Context, "rowan", item, count, "x").ShouldBe("Posted.");
        return game.World.Requests.Single().Reward;
    }
}
