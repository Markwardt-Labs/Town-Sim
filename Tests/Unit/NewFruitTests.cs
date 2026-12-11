namespace Markwardt.TownSim;

/// <summary>Tests of the apricot, plum and pomegranate trees and what is made of their fruit.</summary>
internal sealed class NewFruitTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Each fruits in its season, has a sapling on sale and makes wine and jam.</summary>
    [Test]
    public void EachTreeIsWholeFromSaplingToJar()
    {
        foreach ((string id, Season season) in (ReadOnlySpan<(string, Season)>)[("apricot", Season.Spring), ("plum", Season.Summer), ("pomegranate", Season.Fall)])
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
}
