namespace Markwardt.TownSim;

/// <summary>Tests that the carts, hidden places and giant crops have pictures.</summary>
internal sealed class HarvestArtTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Every visitor has a cart, every secret kind a fixture, and every giant crop a picture.</summary>
    [Test]
    public async Task EverythingHasAPicture()
    {
        IArt art = (await TestScreens.Load()).Art;
        Catalog catalog = new();

        catalog.Visitors.Where(visitor => !art.Has("visitor_" + visitor.Id)).ShouldBeEmpty();
        Enum.GetValues<SecretKind>().Where(kind => !art.Has("fixture_secret_" + kind.ToString().ToLowerInvariant())).ShouldBeEmpty();
        catalog.Crops.Values.Where(crop => crop.Giant && !art.Has("giant_" + crop.Id)).ShouldBeEmpty();
        catalog.Fish.Where(fish => fish.Id != "old_boot" && (!art.Has("item_smoked_" + fish.Id) || !art.Has("item_roe_" + fish.Id))).ShouldBeEmpty();
    }
}
