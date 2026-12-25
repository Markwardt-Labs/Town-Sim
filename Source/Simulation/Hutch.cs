namespace Markwardt.TownSim;

/// <summary>Keeping slimes: jarring them, housing them in the hutch, feeding them and breeding new colours.</summary>
internal interface IHutch
{
    /// <summary>Gets how many slimes the hutch holds.</summary>
    int Room { get; }

    /// <summary>Uses an empty jar to catch or take up a slime, or lets a jarred one go.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, who holds the jar.</param>
    /// <param name="target">The tile.</param>
    void Use(ISimContext context, PlayerState player, Cell target);

    /// <summary>Collects from or greets the hutch slime at a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    /// <returns>False when no hutch slime sits there.</returns>
    bool Tend(ISimContext context, PlayerState player, Cell target);

    /// <summary>At the hutch door: stores the held fiber, lets a held slime in, or says how things stand.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Visit(ISimContext context, PlayerState player);

    /// <summary>Feeds the slimes at the start of a day, readies what they give and sees whether a young one was born.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Lets the slimes hop about their pen.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Hutch(IMovement movement, ISkills skills, ICombat combat) : IHutch
{
    private readonly string jar = "slime_jar";
    private readonly string filled = "jar_";
    private readonly string feed = "slime_feed";

    // The pen below the hutch, as its corners in tiles, which are laid out in the settlement's own coordinates.
    private readonly Cell first = new(32, 34);
    private readonly Cell last = new(40, 37);

    // The pen's corners: the exterior of the hutch's construction area, wherever it stands.
    private (Cell First, Cell Last) Pen(ISimContext context)
    {
        MapState farm = context.State.MapOf("settlement")!;

        if (farm.Buildings.FirstOrDefault(raised => raised.Id == "hutch") is { } hutch)
        {
            Footprint area = context.Catalog.Projects.First(known => known.Id == "hutch").AreaOf(hutch);
            return (new Cell(area.X, hutch.Y + hutch.Height), new Cell(area.X + area.Width - 1, area.Y + area.Height - 1));
        }

        return (farm.At("settlement", first.X, first.Y), farm.At("settlement", last.X, last.Y));
    }

    /// <inheritdoc />
    public int Room => 8;

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, Cell target)
    {
        if (player.Held == jar)
        {
            if (!CatchWild(context, player, target) && !TakeUp(context, player, target))
            {
                context.Refuse(player, "There is no slime there.");
            }

            return;
        }

        if (player.Held?.StartsWith(filled, StringComparison.Ordinal) != true)
        {
            return;
        }

        if (context.State.AreaOf(player) != "settlement" || !context.State.World.Projects.Contains("hutch")
            || (!InPen(context, target) && context.State.MapOf("settlement")!.BuildingAt(target)?.Id != "hutch"))
        {
            context.Refuse(player, context.State.World.Projects.Contains("hutch") ? "A slime goes in the hutch pen." : "A slime needs a hutch.");
            return;
        }

        Release(context, player, InPen(context, target) ? target : null);
    }

    /// <inheritdoc />
    public bool Tend(ISimContext context, PlayerState player, Cell target)
    {
        // The door is the door, however close a slime is sitting to it.
        if (IsDoor(context, target) || At(context, player, target) is not { } slime)
        {
            return false;
        }

        SlimeInfo info = Info(context, slime.Colour);

        if (slime.Ready)
        {
            ItemInfo product = context.Catalog.Items[info.Product];

            if (!player.Inventory.HasRoom(product))
            {
                context.Refuse(player, "Your pack is full.");
                return true;
            }

            slime.Ready = false;
            context.Give(player, info.Product, info.Count);
            context.State.World.Count("slime_goods", info.Count);
            skills.Practice(context, player, SkillKind.Farming, 3);
            context.Toast(player.Id, $"The {info.Name.ToLowerInvariant()} left you {product.Name.ToLowerInvariant()}{(info.Count > 1 ? $" x{info.Count}" : "")}.");
            context.Sound("pick", player.Map, slime.X, slime.Y);
        }
        else if (!slime.Fed)
        {
            context.Refuse(player, $"The {info.Name.ToLowerInvariant()} is waiting for fiber.");
        }
        else
        {
            context.Effect("heart", player.Map, slime.X, slime.Y - 1);
            context.Sound("splash", player.Map, slime.X, slime.Y);
        }

        return true;
    }

    /// <inheritdoc />
    public void Visit(ISimContext context, PlayerState player)
    {
        if (!context.State.World.Projects.Contains("hutch"))
        {
            return;
        }

        if (player.Held?.StartsWith(filled, StringComparison.Ordinal) == true)
        {
            Release(context, player, null);
            return;
        }

        bool stored = false;

        if (player.Held == "fiber" && player.Inventory[player.Selected] is { } stack)
        {
            context.State.World.Count(feed, stack.Count);
            player.Inventory[player.Selected] = null;
            context.Sound("pick", player.Map, player.X, player.Y);
            stored = true;
        }

        string held = $"The hutch has {context.State.Slimes.Count} of {Room} slimes and {context.State.World.Total(feed)} fiber in the trough.";

        // Fiber going in is seen to go; a look at the hutch would otherwise show nothing.
        if (stored)
        {
            context.Toast(player.Id, held);
        }
        else
        {
            context.Read(player, "Slime Hutch", held);
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int hungry = 0;

        foreach (SlimeState slime in context.State.Slimes)
        {
            SlimeInfo info = Info(context, slime.Colour);
            slime.Fed = world.Total(feed) > 0;

            if (!slime.Fed)
            {
                hungry++;
            }
            else
            {
                world.Count(feed, -1);

                if (!slime.Ready && ++slime.Days >= info.Days)
                {
                    slime.Ready = true;
                    slime.Days = 0;
                }
            }

            Settle(context, slime, null);
        }

        if (hungry > 0)
        {
            context.Toast(null, $"{hungry} of your slimes {(hungry == 1 ? "is waiting for fiber. It carries" : "are waiting for fiber. They carry")} on once there is some in the hutch.");
        }

        Breed(context);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        if (context.State.Slimes.Count == 0)
        {
            return;
        }

        MapState map = context.State.MapOf("settlement")!;
        (Cell pen, Cell end) = Pen(context);

        foreach (SlimeState slime in context.State.Slimes)
        {
            slime.Moving = false;
            slime.StrollSeconds -= seconds;

            if (slime.StrollSeconds <= 0)
            {
                slime.StrollSeconds = 0.8f + (context.Random.NextSingle() * 2);
                bool pause = context.Random.Next(2) == 0;
                slime.DriftX = pause ? 0 : context.Random.Next(-1, 2) * 0.7f;
                slime.DriftY = pause ? 0 : context.Random.Next(-1, 2) * 0.7f;
            }

            if (slime.DriftX == 0 && slime.DriftY == 0)
            {
                continue;
            }

            (float x, float y) = movement.Move(map, slime.X, slime.Y, slime.DriftX * seconds, slime.DriftY * seconds);
            x = Math.Clamp(x, pen.X + 0.4f, end.X + 0.6f);
            y = Math.Clamp(y, pen.Y + 0.5f, end.Y + 0.8f);
            slime.Moving = x != slime.X || y != slime.Y;
            slime.FacingLeft = slime.DriftX == 0 ? slime.FacingLeft : slime.DriftX < 0;
            (slime.X, slime.Y) = (x, y);
        }
    }

    // A wild slime goes in the jar once it is worn down to half, or while a song has it dozing.
    private bool CatchWild(ISimContext context, PlayerState player, Cell target)
    {
        EnemyState? wild = context.State.Enemies
            .Where(enemy => enemy.Map == player.Map && context.Catalog.Slimes.Any(slime => slime.Wild == enemy.Kind)
                && MathF.Abs(enemy.X - target.X - 0.5f) < 1.2f && MathF.Abs(enemy.Y - target.Y - 0.6f) < 1.2f
                && MathF.Abs(enemy.X - player.X) < 2.5f && MathF.Abs(enemy.Y - player.Y) < 2.5f)
            .OrderBy(enemy => MathF.Abs(enemy.X - target.X - 0.5f) + MathF.Abs(enemy.Y - target.Y - 0.6f))
            .FirstOrDefault();

        if (wild is null)
        {
            return false;
        }

        EnemyInfo foe = context.Catalog.Enemies[wild.Kind];

        if (player.Map == "arena")
        {
            context.Refuse(player, "Sable's beasts are not for jarring.");
            return true;
        }

        if (wild.Health * 2 > (wild.Vigor > 0 ? wild.Vigor : foe.Health) && wild.Dozing <= 0)
        {
            context.Refuse(player, $"The {foe.Name.InSentence} is too lively.");
            return true;
        }

        SlimeInfo caught = context.Catalog.Slimes.First(slime => slime.Wild == wild.Kind && (slime.Underground is null || slime.Underground == player.Map.IsMine));

        if (Exchange(context, player, filled + caught.Id))
        {
            combat.Capture(context, wild);
            skills.Practice(context, player, SkillKind.Combat, 3);
            context.Toast(player.Id, $"Got it! {caught.Name.ToLowerInvariant().OpeningWithArticle} sits in your jar.");
            context.Sound("splash", player.Map, wild.X, wild.Y);
            context.Effect("heart", player.Map, wild.X, wild.Y - 1);
        }

        return true;
    }

    private bool TakeUp(ISimContext context, PlayerState player, Cell target)
    {
        if (At(context, player, target) is not { } slime)
        {
            return false;
        }

        // Whatever it had ready would be lost in the jar.
        if (slime.Ready)
        {
            context.Refuse(player, "It has something ready.");
            return true;
        }

        if (Exchange(context, player, filled + slime.Colour))
        {
            context.State.Slimes.Remove(slime);
            context.Sound("splash", player.Map, slime.X, slime.Y);
        }

        return true;
    }

    private void Release(ISimContext context, PlayerState player, Cell? spot)
    {
        if (context.Catalog.Slimes.FirstOrDefault(slime => filled + slime.Id == player.Held) is not { } info)
        {
            return;
        }

        if (context.State.Slimes.Count >= Room)
        {
            context.Refuse(player, "The hutch is full.");
            return;
        }

        if (!Exchange(context, player, jar))
        {
            return;
        }

        // A slime fresh out of its jar waits out its first full days like a newly fed one.
        SlimeState slime = new() { Id = context.State.World.NextId++, Colour = info.Id };
        Settle(context, slime, spot);
        context.State.Slimes.Add(slime);
        context.Announce($"{info.Name.ToLowerInvariant().OpeningWithArticle} has moved into the hutch.");
        context.Sound("splash", context.State.MapOf("settlement")!.Id, slime.X, slime.Y);
        Record(context, info);
    }

    // Turns one of what is held into one of something else, if there is somewhere to put it.
    private bool Exchange(ISimContext context, PlayerState player, string into)
    {
        ItemStack held = player.Inventory[player.Selected]!;
        ItemInfo made = context.Catalog.Items[into];

        if (held.Count > 1 && !player.Inventory.HasRoom(made))
        {
            context.Refuse(player, "Your pack is full.");
            return false;
        }

        if (--held.Count == 0)
        {
            player.Inventory[player.Selected] = new ItemStack { Item = into, Count = 1 };
        }
        else
        {
            player.Inventory.Add(made);
        }

        return true;
    }

    private void Breed(ISimContext context)
    {
        if (context.State.Slimes.Count >= Room || !context.State.World.Projects.Contains("hutch"))
        {
            return;
        }

        bool Fed(string colour) => context.State.Slimes.Any(slime => slime.Colour == colour && slime.Fed);

        // A pair has no young of a colour already about, so the pen never fills with one kind unasked.
        foreach (SlimeInfo young in context.Catalog.Slimes
            .Where(young => young.Parents.Count == 2 && context.State.Slimes.All(slime => slime.Colour != young.Id) && young.Parents.All(Fed))
            .OrderBy(young => context.State.World.SlimeColours.Contains(young.Id))
            .ThenBy(young => young.Chance)
            .ToList())
        {
            if (context.Random.Next(100) >= young.Chance)
            {
                continue;
            }

            SlimeState born = new() { Id = context.State.World.NextId++, Colour = young.Id };
            Settle(context, born, null);
            context.State.Slimes.Add(born);
            context.Announce($"A little {young.Name.ToLowerInvariant()} was born in the hutch overnight!");
            Record(context, young);
            return;
        }
    }

    private void Record(ISimContext context, SlimeInfo info)
    {
        if (context.State.World.SlimeColours.Add(info.Id))
        {
            context.State.World.Count("slime_kinds");
            context.Announce($"The hutch record has a new color: {info.Name}!");
        }
    }

    private SlimeState? At(ISimContext context, PlayerState player, Cell target)
        => context.State.AreaOf(player) != "settlement" ? null : context.State.Slimes
            .Where(slime => MathF.Abs(slime.X - target.X - 0.5f) < 0.9f && MathF.Abs(slime.Y - target.Y - 0.6f) < 1f
                && MathF.Abs(slime.X - player.X) < 2.2f && MathF.Abs(slime.Y - player.Y) < 2.2f)
            .OrderBy(slime => MathF.Abs(slime.X - target.X - 0.5f) + MathF.Abs(slime.Y - target.Y - 0.6f))
            .FirstOrDefault();

    private SlimeInfo Info(ISimContext context, string colour)
        => context.Catalog.Slimes.First(slime => slime.Id == colour);

    private bool IsDoor(ISimContext context, Cell cell)
        => context.State.MapOf("settlement")!.Buildings.Any(building => building.Id == "hutch" && building.Door == cell);

    private bool InPen(ISimContext context, Cell cell)
    {
        (Cell pen, Cell end) = Pen(context);
        return cell.X >= pen.X && cell.X <= end.X && cell.Y >= pen.Y && cell.Y <= end.Y;
    }

    // Where it was let go if that is free, and otherwise somewhere free in the pen.
    private void Settle(ISimContext context, SlimeState slime, Cell? wanted)
    {
        MapState map = context.State.MapOf("settlement")!;
        (Cell pen, Cell end) = Pen(context);
        List<Cell> free = [.. from y in Enumerable.Range(pen.Y, end.Y - pen.Y + 1) from x in Enumerable.Range(pen.X, end.X - pen.X + 1) let cell = new Cell(x, y) where !map.IsBlocked(cell) select cell];
        Cell spot = wanted is { } chosen && !map.IsBlocked(chosen) ? chosen : free.Count > 0 ? free[context.Random.Next(free.Count)] : pen;
        slime.X = spot.X + 0.5f;
        slime.Y = spot.Y + 0.6f;
        slime.Moving = false;
        slime.StrollSeconds = 0;
    }
}
