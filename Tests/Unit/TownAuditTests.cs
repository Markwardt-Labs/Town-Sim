namespace Markwardt.TownSim;

/// <summary>Tests that everything the town's growth, standing and happenings refer to exists, has its art and is written up.</summary>
internal sealed class TownAuditTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    private string Document
        => File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://Docs"), "Progression.md"));

    private HashSet<string> Sprites
    {
        get
        {
            using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
            return [.. JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!.Keys];
        }
    }

    /// <summary>Every raised building is a project with a site, its picture and snowy picture, a documented entry, and a standing that matches the plot unlock that opens it.</summary>
    [Test]
    public void EveryCivicBuildingIsComplete()
    {
        HashSet<string> sprites = Sprites;
        string[] services = ["shop", "read", "lesson", "heal", "hall", "harbour", "lookout", "bath", "stage"];

        catalog.Civics.Select(civic => civic.Id).ShouldBeUnique();

        foreach (CivicInfo civic in catalog.Civics)
        {
            ProjectInfo project = catalog.Projects.SingleOrDefault(known => known.Id == civic.Id)!;
            project.ShouldNotBeNull(civic.Id);
            project.Site.ShouldNotBeNull(civic.Id);
            sprites.ShouldContain(civic.Id);
            sprites.ShouldContain(civic.Id + "_snowcap");
            Document.ShouldContain(project.Name, Case.Insensitive);
            services.ShouldContain(civic.Service, civic.Id);
            (civic.Opens < civic.Closes).ShouldBeTrue(civic.Id);
            catalog.Standings.ShouldContain(standing => standing.Id == civic.Axis || civic.Axis.Length == 0);
            civic.Gains.ShouldAllBe(gain => catalog.Standings.Any(standing => standing.Id == gain.Axis), civic.Id);
            civic.Stock.ShouldAllBe(stock => catalog.Items.ContainsKey(stock.Item), civic.Id);
            (civic.Service != "shop" || civic.Stock.Count > 0).ShouldBeTrue(civic.Id);
            new[] { civic.Chronicle, civic.Shut }.ShouldAllBe(text => text.Length > 0 && text == text.Trim());

            if (civic.Needs.Length > 0 && !civic.Needs.EndsWith(":0", StringComparison.Ordinal))
            {
                string[] need = civic.Needs.Split(':');
                catalog.Unlocks.ShouldContain(unlock => unlock.Effect == "gate:project:" + civic.Id && unlock.Axis == need[0] && unlock.Level == int.Parse(need[1], System.Globalization.CultureInfo.InvariantCulture), civic.Id);
            }
        }
    }

    /// <summary>Every standing, level and unlock is named in the progression overview, and every unlock does something that exists.</summary>
    [Test]
    public void EveryStandingAndUnlockIsDocumentedAndReal()
    {
        HashSet<string> sprites = Sprites;
        string document = Document;
        catalog.Unlocks.Select(unlock => unlock.Id).ShouldBeUnique();

        foreach (StandingInfo standing in catalog.Standings)
        {
            document.ShouldContain(standing.Name, Case.Insensitive);
            standing.Levels.Count.ShouldBe(standing.Thresholds.Count);
            standing.Levels.ShouldAllBe(level => document.Contains(level, StringComparison.OrdinalIgnoreCase));
            standing.Thresholds.ShouldBe([.. standing.Thresholds.Order()]);
        }

        foreach (UnlockInfo unlock in catalog.Unlocks)
        {
            catalog.Standings.ShouldContain(standing => standing.Id == unlock.Axis, unlock.Id);
            unlock.Level.ShouldBeInRange(1, 5);
            document.ShouldContain(unlock.Name, Case.Insensitive);
            string[] parts = unlock.Effect.Split(':');

            (parts switch
            {
                ["gate", "project", string id] => catalog.CivicOf(id) is not null,
                ["gate", "villager", string id] => catalog.Villager(id) is not null,
                ["gate", "event", string id] => catalog.TownEvents.Any(known => known.Id == id),
                ["gate", "stop", string id] => catalog.Stops.Any(known => known.Id == id && known.Needs.Contains("fact:unlock_" + unlock.Id)),
                ["decor" or "monument", string item] => sprites.Contains(item),
                ["fare" or "wares" or "reads", string number] => int.TryParse(number, out int amount) && amount > 0,
                ["stock", string id, string tier] => catalog.CivicOf(id)?.Stock.Any(stock => stock.Tier == int.Parse(tier, System.Globalization.CultureInfo.InvariantCulture)) == true,
                _ => false,
            }).ShouldBeTrue(unlock.Id + " " + unlock.Effect);
        }
    }

    /// <summary>Every town event has a herald who lives in the catalog, ordered stages, effects that mean something, art for what it sets out, and a place in the overview.</summary>
    [Test]
    public void EveryTownEventIsReal()
    {
        HashSet<string> sprites = Sprites;
        MapGenerator generator = new(catalog, new MapStitcher(catalog, new MapGrower(catalog)));
        HashSet<string> places = [.. generator.Settlement(1).Places.Keys];
        catalog.TownEvents.Select(known => known.Id).ShouldBeUnique();
        catalog.TownEvents.Count.ShouldBeGreaterThanOrEqualTo(14);
        Enum.GetValues<Season>().ShouldAllBe(season => catalog.TownEvents.Count(known => known.Season == season) >= 3);

        foreach (TownEventInfo found in catalog.TownEvents)
        {
            catalog.Villager(found.Herald).ShouldNotBeNull(found.Id);
            Document.ShouldContain(found.Name, Case.Insensitive);
            (found.From >= 1 && found.To <= 28 && found.From <= found.To).ShouldBeTrue(found.Id);
            found.Stages.Select(stage => stage.Day).ShouldBe([.. found.Stages.Select(stage => stage.Day).Order()]);
            found.Stages.First().Day.ShouldBe(0);
            found.Stages.Last().Needs.ShouldBeEmpty(found.Id);
            catalog.Folk.Occasions.ShouldContain(occasion => occasion.Id == "tev_" + found.Id);
            catalog.Plays.ShouldContain(play => play.Id == "tev_" + found.Id);

            foreach (string effect in found.Stages.SelectMany(stage => stage.Effects))
            {
                string[] parts = effect.Split(':');
                (parts[0] switch
                {
                    "fact" or "unfact" => parts.Length == 2,
                    "rep" => parts.Length == 3 && catalog.Standings.Any(standing => standing.Id == parts[1]) && int.TryParse(parts[2], out _),
                    "gold" => parts.Length == 2 && int.TryParse(parts[1], out _),
                    "give" => parts.Length == 3 && catalog.Items.ContainsKey(parts[1]) && int.TryParse(parts[2], out _),
                    "ware" => parts.Length == 3 && catalog.Items.ContainsKey(parts[1]) && int.TryParse(parts[2], out _),
                    "ring" => parts.Length is 4 or 5 && sprites.Contains(parts[1]) && int.TryParse(parts[2], out _) && places.Contains(parts[3]),
                    "mud" => parts.Length == 3 && places.Contains(parts[1]),
                    "beasts" => parts.Length == 4 && catalog.Enemies.ContainsKey(parts[1]) && catalog.Regions.Any(region => region.Area == parts[3]),
                    "mend" or "tidy" => parts.Length == 1,
                    "say" => catalog.Villager(parts[1].Split('|')[0]) is not null && effect.Contains('|'),
                    _ => false,
                }).ShouldBeTrue(found.Id + " " + effect);
            }

            foreach (string need in found.Stages.SelectMany(stage => stage.Needs))
            {
                (need.Split(':')[0] is "fact" or "variant" or "rep" or "unlock" or "year" or "event").ShouldBeTrue(found.Id + " " + need);
            }
        }
    }

    /// <summary>Every neighbor who comes as the town grows has a door, a way to arrive that the town's buildings and standing open, and a place in the overview.</summary>
    [Test]
    public void EveryTownsfolkArrivesThroughTheTown()
    {
        catalog.TownDoors.Count.ShouldBeGreaterThanOrEqualTo(8);

        foreach (string id in catalog.TownDoors.Keys)
        {
            IReadOnlyList<string> needs = catalog.ArrivalNeeds(id)!;
            catalog.Villager(id).ShouldNotBeNull(id);
            Document.ShouldContain(catalog.Villager(id)!.Name);
            needs.Any(need => need.StartsWith("project:", StringComparison.Ordinal) && catalog.CivicOf(need["project:".Length..]) is not null).ShouldBeTrue(id);
            needs.Where(need => need.StartsWith("rep:", StringComparison.Ordinal)).ShouldAllBe(need => catalog.Standings.Any(standing => standing.Id == need.Split(':')[1]));
            catalog.Recruits.ShouldContain(recruit => recruit.Villager == id);
        }
    }

    /// <summary>Every raised building sits in cleared ground of its own, and no two sites or doors overlap.</summary>
    [Test]
    public void NoTwoTownPlotsOverlap()
    {
        List<(string Id, int X, int Y, int Right, int Bottom)> boxes =
        [
            .. catalog.Civics.Select(civic => catalog.Projects.Single(project => project.Id == civic.Id)).Select(project => (project.Id, project.Site!.Value.X, project.Site.Value.Y, project.Site.Value.X + project.Site.Value.Width - 1, project.Site.Value.Y + project.Site.Value.Height - 1 + project.Yard)),
            .. catalog.TownDoors.Select(door => (door.Key, door.Value.X - 3, door.Value.Y - 3, door.Value.X + 2, door.Value.Y + 2)),
        ];

        foreach ((string id, int x, int y, int right, int bottom) in boxes)
        {
            Enumerable.Range(x, right - x + 1).SelectMany(column => Enumerable.Range(y, bottom - y + 1).Select(row => (column, row)))
                .All(spot => catalog.TownGrounds.Any(ground => spot.column >= ground.X && spot.column < ground.X + ground.Width && spot.row >= ground.Y && spot.row < ground.Y + ground.Height)).ShouldBeTrue(id);
            boxes.Where(other => other.Id != id && other.X <= right && other.Right >= x && other.Y <= bottom && other.Bottom >= y).ShouldBeEmpty(id);
        }
    }
}
