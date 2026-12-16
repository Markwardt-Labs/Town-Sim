namespace Markwardt.TownSim;

/// <summary>Painting the view from an easel. A canvas is only used up on a picture that is finished.</summary>
internal interface IEasels
{
    /// <summary>Gets how long a picture takes to paint.</summary>
    float Seconds { get; }

    /// <summary>Gets how many pictures a farmer finishes in a day at most.</summary>
    int Daily { get; }

    /// <summary>Sets a farmer to painting at an easel, or tells them why not.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile of the easel, which is within reach.</param>
    void Start(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Takes the finished picture off the easel, provided it still stands there with its painter beside it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, whose time at the easel is up.</param>
    void Finish(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Easels(ISocial social) : IEasels
{
    private readonly float reach = 2.6f;
    private readonly float near = 3;
    private readonly int friendship = 10;
    private readonly int early = 5;

    /// <inheritdoc />
    public float Seconds { get; } = 6;

    /// <inheritdoc />
    public int Daily { get; } = 2;

    /// <inheritdoc />
    public void Start(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (player.Act == PlayerAct.Painting)
        {
            return;
        }

        if (!context.Catalog.Views.Any(view => view.Id == map.AreaAt(target)))
        {
            context.Toast(player.Id, "There is nothing here that wants painting.");
        }
        else if (context.Active.Any(other => other != player && other.Map == map.Id && other.Act == PlayerAct.Painting && other.Easel == target))
        {
            context.Toast(player.Id, "Someone is already painting at this easel.");
        }
        else if (player.PaintingDay == context.State.World.Day && player.Paintings >= Daily)
        {
            context.Toast(player.Id, "Your eye is tired. Paint again tomorrow.");
        }
        else if (player.Inventory.CountOf("canvas") == 0)
        {
            context.Toast(player.Id, "You need a blank canvas: Juniper sells them, or make one at a workbench.");
        }
        else if (!Room(player))
        {
            context.Toast(player.Id, "Your pack is full.");
        }
        else
        {
            player.Mounted = false;
            player.Moving = false;
            player.Easel = target;
            player.Do(PlayerAct.Painting, Seconds);
            context.Sound("pick", map.Id, target.X, target.Y);
        }
    }

    /// <inheritdoc />
    public void Finish(ISimContext context, PlayerState player)
    {
        MapState map = context.State.Maps[player.Map];
        Cell easel = player.Easel;
        ViewInfo? view = context.Catalog.Views.FirstOrDefault(known => known.Id == map.AreaAt(easel));

        // The easel may have been taken up, the canvas put away or the painter carried off since it was begun.
        if (view is null || player.Activity != PlayerActivity.Idle || map.ObjectAt(easel) is not { Kind: ObjectKind.Placed, Item: "easel" }
            || MathF.Abs(easel.X + 0.5f - player.X) > reach || MathF.Abs(easel.Y + 0.5f - player.Y) > reach
            || player.Inventory.CountOf("canvas") == 0)
        {
            return;
        }

        PaintingMood mood = Caught(context, view, map, easel);
        PaintingInfo painting = context.Catalog.Paintings[view.Painting(mood)];
        player.Inventory.Remove("canvas");

        if (!player.Inventory.Add(context.Catalog.Items[painting.Id]))
        {
            player.Inventory.Add(context.Catalog.Items["canvas"]);
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        WorldFacts world = context.State.World;
        player.Paintings = player.PaintingDay == world.Day ? player.Paintings + 1 : 1;
        player.PaintingDay = world.Day;
        world.Count("painted");
        context.Sound("pickup", map.Id, easel.X, easel.Y);
        context.Effect("fairy", map.Id, easel.X + 0.5f, easel.Y - 0.5f);
        context.Toast(player.Id, $"You painted {painting.Name.WithArticle}.");
        Collect(context, player, painting);
        Admire(context, player);
    }

    private PaintingMood Caught(ISimContext context, ViewInfo view, MapState map, Cell easel)
    {
        WorldFacts world = context.State.World;
        PaintingMood season = (PaintingMood)(int)world.Season;

        if (view.Indoors)
        {
            return season;
        }

        Weather falling = map.Falling(world.Weather, map.AreaAt(easel));

        return context.State.Overhead switch
        {
            SkyEvent.Rainbow when falling == Weather.Sunny => PaintingMood.Rainbow,
            SkyEvent.Aurora => PaintingMood.Aurora,
            _ when falling is Weather.Rain or Weather.Storm => PaintingMood.Rain,
            _ when context.State.Phase == DayPhase.Evening && world.Season != Season.Winter => PaintingMood.Dusk,
            _ => season,
        };
    }

    // The journal remembers every picture for the whole settlement, and Juniper takes an interest.
    private void Collect(ISimContext context, PlayerState player, PaintingInfo painting)
    {
        WorldFacts world = context.State.World;
        bool fresh = !context.Catalog.Views.Any(view => view.Id == painting.View.Id && view.Moods.Any(mood => world.Paintings.Contains(view.Painting(mood))));

        if (!world.Paintings.Add(painting.Id))
        {
            return;
        }

        world.Count("pictures_painted");

        if (!fresh)
        {
            context.Toast(player.Id, "A new picture for the gallery in your journal.");
            return;
        }

        world.Count("views_painted");
        context.Announce($"{player.Name} painted {painting.View.Name} for the first time.");

        if (world.Total("views_painted") == early)
        {
            Write(context, "Five views already! You will be running out of canvas, so here is some more.", "canvas", 3);
        }
        else if (world.Total("views_painted") == context.Catalog.Views.Count)
        {
            Write(context, "Every view in the valley, and I have cried over most of them. This belonged to a painter who stayed at my old inn.", "gilded_palette", 1);
        }
    }

    private void Write(ISimContext context, string words, string gift, int count)
    {
        WorldFacts world = context.State.World;
        world.Letters.Add(new Letter { Id = world.NextId++, From = "Juniper", Text = words, Gift = gift, Count = count, Day = world.Day });
        context.Toast(null, "You have mail.");
    }

    // Once a day a neighbor close by looks over the painter's shoulder.
    private void Admire(ISimContext context, PlayerState player)
    {
        if (player.Sketched == context.State.World.Day)
        {
            return;
        }

        VillagerState? neighbor = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager) <= near)
            .OrderBy(villager => Away(player, villager))
            .FirstOrDefault();

        if (neighbor is null)
        {
            return;
        }

        player.Sketched = context.State.World.Day;
        social.Befriend(player, neighbor.Id, friendship);
        neighbor.Bubble = "Oh, you have caught it exactly.";
        neighbor.BubbleSeconds = 6;
        context.Effect("heart", player.Map, neighbor.X, neighbor.Y - 1.4f);
    }

    private float Away(PlayerState player, VillagerState villager)
        => MathF.Max(MathF.Abs(villager.X - player.X), MathF.Abs(villager.Y - player.Y));

    // Whichever picture it turns out to be, there has to be somewhere to put it once the canvas is gone.
    private bool Room(PlayerState player)
        => player.Inventory.Any(slot => slot is null) || player.Inventory.Any(slot => slot is { Item: "canvas", Count: 1 });
}
