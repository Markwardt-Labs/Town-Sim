namespace Markwardt.TownSim;

/// <summary>The crops that fill out the summer, fall and winter fields.</summary>
internal sealed partial class Catalog
{
    private IReadOnlyList<string> FarmFruits { get; } = ["passionfruit", "gooseberry", "winter_melon"];

    private IReadOnlyList<string> FarmVegetables { get; } = ["okra", "butternut", "chicory"];

    private List<CropInfo> FarmCrops()
        =>
        [
            new() { Id = "okra", Name = "Okra", Days = 6, Regrow = 3, Seasons = [Season.Summer], SeedPrice = 60, Price = 60 },
            new() { Id = "passionfruit", Name = "Passionfruit", Days = 9, Regrow = 4, Seasons = [Season.Summer], SeedPrice = 130, Price = 95 },
            new() { Id = "butternut", Name = "Butternut Squash", Days = 10, Seasons = [Season.Fall], SeedPrice = 130, Price = 330 },
            new() { Id = "gooseberry", Name = "Gooseberry", Days = 7, Regrow = 3, Seasons = [Season.Fall], SeedPrice = 100, Price = 70 },
            new() { Id = "winter_melon", Name = "Winter Melon", Days = 11, Seasons = [Season.Winter], SeedPrice = 150, Price = 390 },
            new() { Id = "chicory", Name = "Chicory", Days = 4, Seasons = [Season.Winter], SeedPrice = 30, Price = 75 },
        ];

    private IReadOnlyList<ShopItem> FarmSeeds()
        =>
        [
            Sells("okra_seeds", 60),
            Sells("passionfruit_seeds", 130),
            Sells("butternut_seeds", 130),
            Sells("gooseberry_seeds", 100),
            Sells("winter_melon_seeds", 150, 2),
            Sells("chicory_seeds", 30),
        ];
}
