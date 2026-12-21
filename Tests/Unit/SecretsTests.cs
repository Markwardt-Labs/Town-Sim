namespace Markwardt.TownSim;

/// <summary>Tests of the hidden places of the wild: where they lie, what opens them and what they leave behind.</summary>
internal sealed class SecretsTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Every secret has its own journal page, and the catalog holds at least twenty-four across the eight kinds.</summary>
    [Test]
    public void EverySecretHasAPageAndAKind()
    {
        Catalog catalog = new();
        catalog.Secrets.Count.ShouldBeGreaterThanOrEqualTo(24);
        catalog.Secrets.Select(secret => secret.Kind).Distinct().Count().ShouldBe(Enum.GetValues<SecretKind>().Length);
        catalog.Secrets.Where(secret => !catalog.Chronicle.Any(page => page.Id == "secret_" + secret.Id)).ShouldBeEmpty();
        catalog.Secrets.Select(secret => secret.Id).Distinct().Count().ShouldBe(catalog.Secrets.Count);
    }

    /// <summary>A secret's conditions can be met: some season, hour and weather satisfy each, and a ward can be eaten.</summary>
    [Test]
    public void EveryConditionCanBeMet()
    {
        TestGame game = new();
        ISimContext context = game.Context;

        foreach (SecretInfo secret in context.Catalog.Secrets)
        {
            Season season = secret.Seasons.Count == 0 ? Season.Spring : secret.Seasons[0];
            game.World.Day = Under(season, secret);
            game.State.Minutes = secret.Hours.Count == 0 ? 600 : secret.Hours[0].Begins + 5;
            game.World.Weather = secret.Weathers.Count == 0 ? Weather.Sunny : secret.Weathers[0];
            game.Player.Buffs.Clear();

            if (secret.After is not null)
            {
                game.World.Lore.Remove("secret_" + secret.After);
                game.Services.Secrets.Opens(context, game.Player, secret).ShouldBeFalse(secret.Id);
                game.World.Lore.Add("secret_" + secret.After);
            }

            if (secret.Ward != BuffKind.None)
            {
                game.Services.Secrets.Opens(context, game.Player, secret).ShouldBeFalse(secret.Id);
                game.Player.Feed(secret.Ward, 1);
                context.Catalog.Items.Values.Any(item => item.Buffs.Any(buff => buff.Kind == secret.Ward)).ShouldBeTrue(secret.Id);
            }

            game.Hold(game.Player, secret.Gives);
            game.Services.Secrets.Opens(context, game.Player, secret).ShouldBeTrue(secret.Id);
        }
    }

    /// <summary>A day lays each secret out where its area exists, and opening one pays, writes the page and takes it off the map.</summary>
    [Test]
    public void AnOpenedSecretPaysOnce()
    {
        TestGame game = new();
        ISimContext context = game.Context;
        game.Services.Secrets.NewDay(context);
        List<(MapState Map, int Index, MapObject Fixture)> laid = [.. game.State.Maps.Values.SelectMany(map => map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Fixture && pair.Value.Item.StartsWith("secret_", StringComparison.Ordinal)).Select(pair => (map, pair.Key, pair.Value)))];

        laid.Count.ShouldBeGreaterThanOrEqualTo(6);
        laid.Select(place => place.Fixture.Text).Distinct().Count().ShouldBe(laid.Count);

        (MapState map, int index, MapObject fixture) = laid[0];
        SecretInfo secret = context.Catalog.Secrets.First(found => found.Id == fixture.Text);
        game.World.Day = Under(secret.Seasons.Count == 0 ? Season.Spring : secret.Seasons[0], secret);
        game.State.Minutes = secret.Hours.Count == 0 ? 600 : secret.Hours[0].Begins + 5;
        game.World.Weather = secret.Weathers.Count == 0 ? Weather.Sunny : secret.Weathers[0];

        if (secret.Ward != BuffKind.None)
        {
            game.Player.Feed(secret.Ward, 1);
        }

        game.Hold(game.Player, secret.Gives);
        long money = game.World.Money;

        game.Services.Secrets.Use(context, game.Player, map, map.CellAt(index), fixture);

        game.World.Lore.ShouldContain("secret_" + secret.Id);
        game.World.Total("secrets").ShouldBe(1);
        (game.World.Money - money).ShouldBe(secret.Money);
        fixture.Health.ShouldBe(0);

        game.Services.Secrets.Use(context, game.Player, map, map.CellAt(index), fixture);
        game.World.Total("secrets").ShouldBe(1);
    }

    private int Under(Season season, SecretInfo secret)
        => Enumerable.Range(((int)season * 28) + 1, 27).FirstOrDefault(day => secret.Moons.Count == 0 || secret.Moons.Contains((MoonPhase)(day % 8)), (int)season * 28);
}
