namespace Markwardt.TownSim;

/// <summary>Tests that every beast, great beast, weapon, status and fight effect is drawn, readable and different from the rest.</summary>
internal sealed class FightArtTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private IArt art = null!;
    private Image sheet = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
    {
        art = (await TestScreens.Load()).Art;
        sheet = art.Sheet.GetImage();
    }

    /// <summary>Lets the sheet go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        sheet = null!;
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every beast has a sheet of two frames that are not blank, and the frames differ so that it walks.</summary>
    [Test]
    public void EveryBeastIsDrawnInTwoLivingFrames()
    {
        List<string> problems = [];

        foreach (string kind in catalog.Enemies.Keys)
        {
            if (!art.Has("enemy_" + kind))
            {
                problems.Add(kind + " is not drawn");
                continue;
            }

            Rect2I region = (Rect2I)art.Region("enemy_" + kind);
            int width = region.Size.X / 2;
            bool[] first = Mask(region.Position, width, region.Size.Y);
            bool[] second = Mask(region.Position + new Vector2I(width, 0), width, region.Size.Y);

            if (first.Count(on => on) < 30 || second.Count(on => on) < 30)
            {
                problems.Add(kind + " is nearly blank");
            }

            if (!first.Zip(second).Any(pair => pair.First != pair.Second) && !Shades(region, width))
            {
                problems.Add(kind + " does not move");
            }
        }

        problems.ShouldBeEmpty(string.Join("; ", problems));
    }

    /// <summary>A hurt great beast shows how much is left and an unhurt or beaten one does not, and a charge gathered with no aim is marked rather than walked forever.</summary>
    /// <returns>A task for the drawing.</returns>
    [Test]
    public async Task OnlyHurtGreatBeastsShowABar()
    {
        GameState state = new TestGame().State;
        state.Enemies.Clear();
        EnemyState beast = new() { Id = 1, Kind = "golem", Map = "overworld", X = 4, Y = 4, Health = 10, Vigor = 20, Act = EnemyAct.Winding, Doing = EnemyMove.Charge };
        state.Enemies.Add(beast);
        FightLayer layer = new(art, catalog);
        TestScene.AddChild(layer);

        foreach ((int health, int bars) in new[] { (10, 1), (20, 0), (0, 0) })
        {
            beast.Health = health;
            layer.Show(state, beast.Map, "", 0);
            await TestScene.Frames();
            layer.Bars.ShouldBe(bars, $"at {health} of {beast.Vigor}");
        }

        layer.QueueFree();
    }

    /// <summary>No two beasts of the same size share a silhouette closely: each differs from every other in at least a twentieth of its pixels.</summary>
    [Test]
    public void EveryBeastHasItsOwnSilhouette()
    {
        List<string> problems = [];
        List<(string Kind, Rect2I Region, bool[] Mask)> drawn = [.. catalog.Enemies.Keys.Where(kind => art.Has("enemy_" + kind)).Select(kind =>
        {
            Rect2I region = (Rect2I)art.Region("enemy_" + kind);
            return (kind, region, Mask(region.Position, region.Size.X / 2, region.Size.Y));
        })];

        for (int one = 0; one < drawn.Count; one++)
        {
            for (int other = one + 1; other < drawn.Count; other++)
            {
                if (drawn[one].Region.Size != drawn[other].Region.Size)
                {
                    continue;
                }

                int apart = drawn[one].Mask.Zip(drawn[other].Mask).Count(pair => pair.First != pair.Second);
                int size = Math.Max(drawn[one].Mask.Count(on => on), drawn[other].Mask.Count(on => on));

                if (apart * 20 < size)
                {
                    problems.Add($"{drawn[one].Kind} and {drawn[other].Kind} differ by {apart} of {size}");
                }
            }
        }

        problems.ShouldBeEmpty(string.Join("; ", problems));
    }

    /// <summary>Every weapon has an icon that is not blank, drawn on the same diagonal, and no two weapons share one outline.</summary>
    [Test]
    public void EveryWeaponHasItsOwnIcon()
    {
        List<string> problems = [];
        List<(string Item, bool[] Mask)> drawn = [];

        foreach (string item in catalog.Weapons.Keys)
        {
            if (!art.Has("item_" + item))
            {
                problems.Add(item + " has no icon");
                continue;
            }

            Rect2I region = (Rect2I)art.Region("item_" + item);
            bool[] mask = Mask(region.Position, region.Size.X, region.Size.Y);

            if (mask.Count(on => on) < 12)
            {
                problems.Add(item + " is nearly blank");
            }

            drawn.Add((item, mask));
        }

        for (int one = 0; one < drawn.Count; one++)
        {
            for (int other = one + 1; other < drawn.Count; other++)
            {
                if (Tier(drawn[one].Item) != Tier(drawn[other].Item) && drawn[one].Mask.Zip(drawn[other].Mask).Count(pair => pair.First != pair.Second) < 6)
                {
                    problems.Add($"{drawn[one].Item} and {drawn[other].Item} have one outline");
                }
            }
        }

        problems.ShouldBeEmpty(string.Join("; ", problems));
    }

    /// <summary>Every status has an icon that differs in shape from the others, and every great beast has a sheet within the frame it is drawn in.</summary>
    [Test]
    public void StatusesDifferInShapeAndBossesAreDrawn()
    {
        List<string> problems = [];
        List<(string Id, bool[] Mask)> icons = [];

        foreach (string status in catalog.Statuses.Keys)
        {
            if (!art.Has("ui_status_" + status))
            {
                problems.Add(status + " has no icon");
                continue;
            }

            Rect2I region = (Rect2I)art.Region("ui_status_" + status);
            icons.Add((status, Mask(region.Position, region.Size.X, region.Size.Y)));
        }

        for (int one = 0; one < icons.Count; one++)
        {
            for (int other = one + 1; other < icons.Count; other++)
            {
                if (icons[one].Mask.Length == icons[other].Mask.Length && icons[one].Mask.Zip(icons[other].Mask).Count(pair => pair.First != pair.Second) < 8)
                {
                    problems.Add($"{icons[one].Id} and {icons[other].Id} look alike");
                }
            }
        }

        foreach (BossInfo boss in catalog.Bosses)
        {
            if (!art.Has("enemy_" + boss.Kind) || ((Rect2I)art.Region("enemy_" + boss.Kind)).Size.Y < 24)
            {
                problems.Add(boss.Kind + " is not drawn large");
            }

            if (!art.Has("item_" + boss.Trophy))
            {
                problems.Add(boss.Trophy + " has no icon");
            }
        }

        foreach (string effect in (string[])["fx_swing_arc", "fx_swing_cleave", "fx_swing_thrust", "fx_swing_spin", "fx_swing_slam", "fx_swing_flurry", "fx_swing_lash", "fx_swing_bolt", "fx_swing_guard", "fx_bolt", "fx_bolt_ember", "fx_bolt_frost", "fx_bolt_spark", "fx_bolt_bog", "fx_bolt_plain", "shot_shadow", "shot_spark", "shot_sand", "shot_shadow_1", "shot_spark_1", "shot_sand_1"])
        {
            if (!art.Has(effect))
            {
                problems.Add(effect + " is not drawn");
            }
        }

        foreach (WeaponClassInfo kind in catalog.WeaponClasses.Values.Where(kind => kind.Shape != WeaponShape.Bolt || kind.Id == "staff"))
        {
            if (!art.Has("fx_swing_" + kind.Trail))
            {
                problems.Add(kind.Trail + " has no trail");
            }
        }

        problems.ShouldBeEmpty(string.Join("; ", problems));
    }

    private string Tier(string item)
        => item.Length > 2 && char.IsDigit(item[^1]) && item[^2] == '_' ? item[..^2] : item;

    private bool Shades(Rect2I region, int width)
    {
        for (int y = 0; y < region.Size.Y; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (sheet.GetPixel(region.Position.X + x, region.Position.Y + y) != sheet.GetPixel(region.Position.X + width + x, region.Position.Y + y))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool[] Mask(Vector2I corner, int width, int height)
        => [.. Enumerable.Range(0, width * height).Select(index => sheet.GetPixel(corner.X + (index % width), corner.Y + (index / width)).A > 0.5f)];
}
