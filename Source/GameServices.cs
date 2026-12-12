namespace Markwardt.TownSim;

/// <summary>
/// Composition root autoload. In Debug builds, launching with <c>--run-tests</c> runs the GoDotTest suite
/// instead of building the service container.
/// </summary>
internal sealed partial class GameServices : ServiceManager
{
#if DEBUG
    private static bool testsStarted;
#endif

    /// <summary>Registers the art, the fonts, the data folders and the AI library.</summary>
    /// <param name="services">The service collection to register into.</param>
    protected override void Configure(IServiceCollection services)
    {
        DataFolder folder = new() { Root = Godot.ProjectSettings.GlobalizePath("user://") };
        services.AddSingleton(folder);
        services.AddSingleton<IPrompter>(_ => new Prompter(Path.Combine(folder.Root, "ai", "sessions")));
        services.AddAsset<Texture2D>(TextureKeys.Atlas, "res://Assets/Atlas.png");
        services.AddAsset<Texture2D>(TextureKeys.Title, "res://Assets/Title.png");
        services.AddAsset<Json>(DataKeys.AtlasMap, "res://Assets/Atlas.json");
        services.AddAsset<FontFile>(FontKeys.PixelFont, "res://Assets/PixelFont.ttf");
        services.AddAsset<FontFile>(FontKeys.SmallPixelFont, "res://Assets/SmallPixelFont.ttf");
        services.AddAsset<FontFile>(FontKeys.BoldPixelFont, "res://Assets/BoldPixelFont.ttf");
    }

#if DEBUG
    /// <inheritdoc />
    protected override bool IsTestLaunch() => TestEnvironment.From(OS.GetCmdlineArgs()).ShouldRunTests;

    /// <inheritdoc />
    protected override void OnTestLaunch()
    {
        if (!testsStarted)
        {
            testsStarted = true;
            _ = GoTest.RunTests(Assembly.GetExecutingAssembly(), this, TestEnvironment.From(OS.GetCmdlineArgs()));
        }
    }
#endif
}
