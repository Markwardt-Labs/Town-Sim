namespace Markwardt.TownSim;

/// <summary>Tests of the apricot, plum, pomegranate, pear and fig trees and what is made of their fruit.</summary>
internal sealed class NewFruitTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Each fruits in its season, has a sapling on sale and makes wine and jam.</summary>
    [Test]
    public void EachTreeIsWholeFromSaplingToJar()
    {
        foreach ((string id, Season season) in (ReadOnlySpan<(string, Season)>)[("apricot", Season.Spring), ("plum", Season.Summer), ("pomegranate", Season.Fall), ("pear", Season.Fall), ("fig", Season.Summer)])
        {
            catalog.Fruits[id].Seasons.ShouldBe([season]);
            catalog.Items[id].Kind.ShouldBe(ItemKind.Produce);
            catalog.Items[id + "_sapling"].Kind.ShouldBe(ItemKind.Sapling);
            catalog.Villager("marigold")!.Stock.ShouldContain(offer => offer.Item == id + "_sapling");
            catalog.Items.ShouldContainKey("wine_" + id);
            catalog.Items.ShouldContainKey("jam_" + id);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "keg" && recipe.Input == id && recipe.Output == "wine_" + id);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "preserves_jar" && recipe.Input == id && recipe.Output == "jam_" + id);
        }
    }

    /// <summary>Pears and figs dry like other orchard fruit, and each has a dish of its own.</summary>
    [Test]
    public void PearsAndFigsDryAndCook()
    {
        foreach ((string fruit, string dish) in (ReadOnlySpan<(string, string)>)[("pear", "poached_pear"), ("fig", "fig_tart")])
        {
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "drying_rack" && recipe.Input == fruit && recipe.Output == "dried_fruit");
            catalog.Recipes.ShouldContain(recipe => recipe.Output == dish && recipe.Ingredients.ContainsKey(fruit) && recipe.Teacher != null);
            catalog.Items[dish].Kind.ShouldBe(ItemKind.Food);
        }
    }
}
