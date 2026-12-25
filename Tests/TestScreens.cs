namespace Markwardt.TownSim;

/// <summary>What screens draw on, with the real art.</summary>
internal static class TestScreens
{
    /// <summary>Loads the art and builds the services of screens.</summary>
    /// <returns>The services.</returns>
    public static async Task<ScreenServices> Load()
    {
        TestServices services = new();
        Art art = new(new FileAsset<Texture2D>("res://Assets/Atlas.png"), new FileAsset<Json>("res://Assets/Atlas.json"), new FileAsset<FontFile>("res://Assets/PixelFont.ttf"), new FileAsset<FontFile>("res://Assets/SmallPixelFont.ttf"), new FileAsset<FontFile>("res://Assets/BoldPixelFont.ttf"), new FileAsset<Texture2D>("res://Assets/Title.png"));
        await art.Load();
        return new ScreenServices { Art = art, Characters = new CharacterArt(services.Painter), Catalog = services.Catalog, Ui = new UiKit(art), Bubbles = new BubbleLayout(), Sounds = new SoundBank(), Economy = services.Economy, Settlement = services.Settlement, Ranch = services.Ranch, Fleet = services.Fleet, Pets = services.Pets, Merchant = services.Merchant, Shrine = services.Shrine, Errands = services.Errands, Neighbors = services.Neighbors, Bonds = services.Bonds, Timetable = services.Timetable, Alchemy = services.Alchemy, Hutch = services.Hutch, Supper = services.Supper, Displays = services.Displays, Preferences = new MemorySettings(), DisplayMode = new FakeDisplayMode() };
    }
}
