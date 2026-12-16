namespace Markwardt.TownSim;

/// <summary>The Valley Show, which judges, as every seventh day ends, what stands on the pedestals of the farm.</summary>
internal interface IShow
{
    /// <summary>Scores the five best things on show and pays for the rosette they earn.</summary>
    /// <param name="context">The game.</param>
    void Judge(ISimContext context);

    /// <summary>Says on the morning of a show that it is judged when the day ends, if anything stands on a pedestal.</summary>
    /// <param name="context">The game.</param>
    void Remind(ISimContext context);
}

/// <inheritdoc />
internal sealed class Show : IShow
{
    private readonly (int Points, int Prize, string Name)[] rosettes = [(20, 500, "gold"), (15, 250, "silver"), (10, 100, "bronze")];

    /// <inheritdoc />
    public void Judge(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (!world.IsShowDay)
        {
            return;
        }

        List<string> standing = [.. Entries(context)];
        List<(string Item, int Points)> best = [.. standing
            .Select(item => (Item: item, Points: Worth(context, item, world.Shown)))
            .OrderByDescending(entry => entry.Points)
            .ThenBy(entry => entry.Item, StringComparer.Ordinal)
            .Take(5)];

        if (best.Count == 0)
        {
            world.Shown = standing;
            return;
        }

        // Each sort of thing not seen last time adds a point, so that a display left standing wins nothing again.
        int score = best.Sum(entry => entry.Points) + best.Where(entry => !world.Shown.Contains(entry.Item)).Select(entry => context.Catalog.Items[entry.Item].Kind).Distinct().Count();
        // All of it was seen, or a wide enough display would take turns with itself.
        world.Shown = standing;
        (int points, int prize, string name) = rosettes.FirstOrDefault(rosette => score >= rosette.Points);

        if (points == 0)
        {
            context.Announce($"The Valley Show gave the pedestals {score} {(score == 1 ? "point" : "points")}. It takes {rosettes[^1].Points} to win a rosette.");
            return;
        }

        world.Money += prize;
        context.Announce($"The Valley Show gave the pedestals {score} points: a {name} rosette and {prize}g!");

        if (name == "gold")
        {
            // The first gold brings a rosette to keep, left with whoever is first in the settlement.
            if (world.Total("show_golds") == 0 && context.Active.FirstOrDefault() is { } keeper)
            {
                Award(context, keeper);
            }

            world.Count("show_golds");
        }
    }

    /// <inheritdoc />
    public void Remind(ISimContext context)
    {
        if (context.State.World.IsShowDay && Entries(context).Any())
        {
            context.Toast(null, "The Valley Show judges your pedestals when the day ends.");
        }
    }

    // Not dropped for a full pack: what lies on a dungeon floor is gone when the day turns.
    private void Award(ISimContext context, PlayerState keeper)
    {
        WorldFacts world = context.State.World;
        string rosette = "show_rosette";

        if (keeper.Inventory.HasRoom(context.Catalog.Items[rosette]))
        {
            context.Give(keeper, rosette);
            return;
        }

        world.Letters.Add(new Letter { Id = world.NextId++, From = "The Valley Show", Text = "Your rosette, which there was no room to hand you.", Gift = rosette, Day = world.Day + 1, To = keeper.Id });
        context.Toast(keeper.Id, "Your pack is full, so your rosette was sent by mail.");
    }

    private IEnumerable<string> Entries(ISimContext context)
        => context.State.MapOf("settlement")!.Objects.Values
            .Where(found => found is { Kind: ObjectKind.Placed, Item: "pedestal", Text: not null })
            .Select(found => found.Text!)
            .Distinct();

    // What was shown last time has been seen, and earns the least.
    private int Worth(ISimContext context, string item, List<string> seen)
        => seen.Contains(item) ? 1 : context.Catalog.Items[item].Price switch { >= 1000 => 4, >= 300 => 3, >= 100 => 2, _ => 1 };
}
