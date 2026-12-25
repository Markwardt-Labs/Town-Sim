namespace Markwardt.TownSim;

/// <summary>What the buildings the whole town raises are for: a farmer who comes to their door while they are open is served.</summary>
internal interface ICivics
{
    /// <summary>Serves a farmer at the door of a civic building.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who comes.</param>
    /// <param name="building">The building.</param>
    /// <returns>True when the building is one of the town's, so that nothing else is done with the visit.</returns>
    bool Visit(ISimContext context, PlayerState player, BuildingState building);
}

/// <inheritdoc />
internal sealed class Civics(ISkills skills) : ICivics
{
    private readonly SkillKind[] lessons = [SkillKind.Farming, SkillKind.Foraging, SkillKind.Mining, SkillKind.Fishing, SkillKind.Combat];

    /// <inheritdoc />
    public bool Visit(ISimContext context, PlayerState player, BuildingState building)
    {
        if (context.Catalog.CivicOf(building.Id) is not { } civic)
        {
            return false;
        }

        float now = context.State.Minutes;

        if (now < civic.Opens || now >= civic.Closes)
        {
            context.Refuse(player, civic.Shut);
            return true;
        }

        WorldFacts world = context.State.World;

        switch (civic.Service)
        {
            case "shop":
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = civic.Id });
                break;
            case "hall":
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenTown, Player = player.Id });
                break;
            case "read":
                Read(context, player, world);
                break;
            case "lesson":
                Lesson(context, player, world);
                break;
            case "heal":
                Heal(context, player, world, "Mended.");
                break;
            case "bath":
                Bathe(context, player, world);
                break;
            case "harbour":
                context.Read(player, "Harbor Office", $"Harbor office. {world.Total("rides")} crossings made. Fares {context.Catalog.FareOff(world)}% off.");
                break;
            case "lookout":
                context.Read(player, "Watchtower", $"From the tower: tomorrow is {world.Forecast.ToString().ToLowerInvariant()}.");
                break;
            case "stage":
                Perform(context, player, world);
                break;
        }

        return true;
    }

    private void Read(ISimContext context, PlayerState player, WorldFacts world)
    {
        int allowed = context.Catalog.Unlocked(world, "cult_stock") ? 2 : 1;
        string key = "civic_read_" + player.Id;

        if (world.Total(key) / 1000 == world.Day && world.Total(key) % 1000 >= allowed)
        {
            context.Refuse(player, "Nothing new on the shelves today.");
            return;
        }

        LoreInfo? page = context.Catalog.Chronicle.FirstOrDefault(known => known.Id.StartsWith("shelf_", StringComparison.Ordinal) && !world.Lore.Contains(known.Id));

        if (page is null)
        {
            context.Refuse(player, "Every shelf has been read.");
            return;
        }

        world.Totals[key] = (world.Day * 1000) + (world.Total(key) / 1000 == world.Day ? world.Total(key) % 1000 : 0) + 1;
        world.Lore.Add(page.Id);
        world.Count("library_reads");
        context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Lore Found" });
    }

    private void Lesson(ISimContext context, PlayerState player, WorldFacts world)
    {
        string key = "civic_lesson_" + player.Id;

        if (world.Total(key) == world.Day)
        {
            context.Refuse(player, "The lesson is done for today.");
            return;
        }

        world.Totals[key] = world.Day;
        SkillKind kind = lessons[world.Day % lessons.Length];
        skills.Practice(context, player, kind, 40);
        world.Count("lessons_taken");
        context.Sound("paper", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"A lesson in {kind.ToString().ToLowerInvariant()}.");
    }

    private void Heal(ISimContext context, PlayerState player, WorldFacts world, string done)
    {
        if (player.Health >= player.MaxHealth)
        {
            context.Refuse(player, "Nothing to mend.");
            return;
        }

        player.Health = player.MaxHealth;
        world.Count("mended");
        context.Sound("chime", player.Map, player.X, player.Y);
        context.Toast(player.Id, done);
    }

    private void Bathe(ISimContext context, PlayerState player, WorldFacts world)
    {
        if (world.Total("civic_bath") != world.Day)
        {
            world.Totals["civic_bath"] = world.Day;
            world.Count("rep_hospitality");
        }

        player.Health = player.MaxHealth;
        context.Sound("splash", player.Map, player.X, player.Y);
        context.Toast(player.Id, "Soaked and mended.");
    }

    private void Perform(ISimContext context, PlayerState player, WorldFacts world)
    {
        if (world.Total("civic_stage") == world.Day)
        {
            context.Refuse(player, "The boards have had their turn today.");
            return;
        }

        world.Totals["civic_stage"] = world.Day;
        world.Count("stage_turns");
        world.Count("rep_culture", 2);
        context.Sound("fanfare", player.Map, player.X, player.Y);
        context.Toast(player.Id, "A turn on the boards.");
    }
}
