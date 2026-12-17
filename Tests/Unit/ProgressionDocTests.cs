namespace Markwardt.TownSim;

/// <summary>Tests that the progression overview names everything the catalog gates progress by.</summary>
internal sealed class ProgressionDocTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every villager, mission, obstacle, building, home upgrade and great work is named in Docs/Progression.md.</summary>
    [Test]
    public void EverythingThatGatesProgressIsListed()
    {
        string document = File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://Docs"), "Progression.md"));

        IEnumerable<string> named = catalog.Villagers.Select(villager => villager.Name)
            .Concat(catalog.Missions.Select(mission => mission.Title))
            .Concat(catalog.Obstacles.Select(obstacle => obstacle.Name))
            .Concat(catalog.Projects.Select(project => project.Name))
            .Concat(catalog.Upgrades.Select(upgrade => upgrade.Name))
            .Concat(catalog.Works.Select(work => work.Name));

        named.Where(name => !document.Contains(name, StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty();
    }
}
