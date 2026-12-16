namespace Markwardt.TownSim;

/// <summary>Tests of what comes down where, and of holding an umbrella over somebody caught without one.</summary>
internal sealed class WeatherDressTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>A rainy day, with the farmer holding an umbrella and two villagers about.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("finn", "rowan");
        game.World.Weather = Weather.Rain;
        game.Hold(player, "umbrella");
    }

    /// <summary>Nothing falls under a roof, only snow on the peak, and never snow in the warm south.</summary>
    [Test]
    public void WhatFallsDependsOnTheMap()
    {
        new MapState { Id = "settlement", Width = 1, Height = 1 }.Falling(Weather.Rain, "settlement").ShouldBe(Weather.Rain);
        new MapState { Id = "home", Width = 1, Height = 1 }.Falling(Weather.Storm, "home").ShouldBe(Weather.Sunny);
        new MapState { Id = "frostpeak", Width = 1, Height = 1 }.Falling(Weather.Storm, "frostpeak").ShouldBe(Weather.Snow);
        new MapState { Id = "dunes", Width = 1, Height = 1 }.Falling(Weather.Snow, "dunes").ShouldBe(Weather.Sunny);
    }

    /// <summary>The first cover of a day warms a villager who goes without, and later ones that day add nothing.</summary>
    [Test]
    public void CoveringWarmsOnceADay()
    {
        Talk("finn");
        player.Relationship("finn").Points.ShouldBe(50);
        Talk("finn");
        player.Relationship("finn").Points.ShouldBe(50);
        game.World.Total("shared_umbrellas").ShouldBe(1);

        game.World.Day++;
        player.Relationship("finn").TalkedToday = false;
        Talk("finn");

        player.Relationship("finn").Points.ShouldBe(100);
        game.World.Total("shared_umbrellas").ShouldBe(2);
    }

    /// <summary>One with an umbrella of their own needs no cover, and a dry day calls for none.</summary>
    [Test]
    public void NothingIsGainedWhereNoCoverIsNeeded()
    {
        Talk("rowan");
        player.Relationship("rowan").Points.ShouldBe(20);

        game.World.Weather = Weather.Sunny;
        Talk("finn");

        player.Relationship("finn").Points.ShouldBe(20);
        game.World.Total("shared_umbrellas").ShouldBe(0);
    }

    /// <summary>A villager who goes without and one who carries an umbrella both exist, and the umbrella is for sale.</summary>
    [Test]
    public void TheValleyHasBothKinds()
    {
        game.Services.Catalog.Villagers.ShouldContain(villager => villager.Umbrella == null);
        game.Services.Catalog.Villagers.ShouldContain(villager => villager.Umbrella != null);
        game.Services.Catalog.Villager("marigold")!.Stock.ShouldContain(offer => offer.Item == "umbrella");
    }

    private void Talk(string villager)
        => game.Services.Social.Talk(game.Context, player, villager);
}
