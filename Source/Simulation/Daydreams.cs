namespace Markwardt.TownSim;

/// <summary>Looking up from a seat: what is made out in the clouds and among the stars, and who else gets to see it.</summary>
internal interface IDaydreams
{
    /// <summary>Shows a settled sitter something in the sky, once in each part of a day, when there is sky to be seen.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, who is sitting.</param>
    /// <param name="map">The map they are on.</param>
    void Gaze(ISimContext context, PlayerState player, MapState map);
}

/// <inheritdoc />
internal sealed class Daydreams(ISocial social) : IDaydreams
{
    private readonly float together = 6;
    private readonly float beside = 4;
    private readonly int shared = 10;

    /// <inheritdoc />
    public void Gaze(ISimContext context, PlayerState player, MapState map)
    {
        WorldFacts world = context.State.World;
        int part = (world.Day * 3) + (int)context.State.Phase + 1;

        // Only a clear sky over one's head has anything to show.
        if (player.Dreamt == part || map.IsIndoors || world.Weather != Weather.Sunny || context.State.Overhead == SkyEvent.Fog)
        {
            return;
        }

        bool evening = context.State.Phase == DayPhase.Evening;
        List<DaydreamInfo> sky = [.. context.Catalog.Daydreams.Where(shape => evening ? shape.Season == world.Season : !shape.Stars)];
        List<DaydreamInfo> unseen = [.. sky.Where(shape => !world.Daydreams.Contains(shape.Id))];
        List<DaydreamInfo> from = unseen.Count > 0 ? unseen : sky;
        DaydreamInfo seen = from[context.Random.Next(from.Count)];
        bool found = world.Daydreams.Add(seen.Id);

        if (found)
        {
            world.Count(seen.Stars ? "constellations" : "cloud_shapes");
        }

        // Friends sitting close by are looking at the same sky.
        foreach (PlayerState watcher in context.Active.Where(other => other == player || (other.Map == player.Map && other.Activity == PlayerActivity.Sitting && other.Dreamt != part && Away(player, other.X, other.Y) <= together)).ToList())
        {
            watcher.Dreamt = part;
            context.Effect("daydream_" + seen.Id, watcher.Map, watcher.X, watcher.Y - 2.6f);
            context.Toast(watcher.Id, found ? $"{seen.Line} (New in the journal.)" : seen.Line);
        }

        context.Sound("daydream", player.Map, player.X, player.Y);
        Share(context, player, seen);
    }

    // The nearest neighbor looks up too, and is glad of the company, once in a day however long the sit.
    private void Share(ISimContext context, PlayerState player, DaydreamInfo seen)
    {
        if (player.Gazed == context.State.World.Day)
        {
            return;
        }

        if (context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= beside)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault() is not { } company)
        {
            return;
        }

        player.Gazed = context.State.World.Day;
        social.Befriend(player, company.Id, shared);
        company.Bubble = seen.Stars ? "I see it! Right there." : "Oh! So it is.";
        company.BubbleSeconds = 6;
        context.Effect("heart", player.Map, company.X, company.Y - 1.4f);
    }

    private float Away(PlayerState player, float x, float y)
        => MathF.Max(MathF.Abs(x - player.X), MathF.Abs(y - player.Y));
}
