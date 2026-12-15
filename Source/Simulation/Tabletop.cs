namespace Markwardt.TownSim;

/// <summary>Table games, Acorns and Berries and Fences and Fields: got up at a game table or with a neighbor, and played turn by turn with no clock.</summary>
internal interface ITabletop
{
    /// <summary>Sits a farmer down at a game table, opening a game there or joining the one waiting.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map the table stands on.</param>
    /// <param name="table">The table.</param>
    void Sit(ISimContext context, PlayerState player, MapState map, Cell table);

    /// <summary>Takes on a neighbor being talked with, or the house at a table where nobody has joined.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="neighbor">The villager, or "house".</param>
    void Challenge(ISimContext context, PlayerState player, string neighbor);

    /// <summary>Makes a farmer's move, when it is their turn: a piece down a column, or a rail in the paddock.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="move">The column, from the left, or the rail.</param>
    void Drop(ISimContext context, PlayerState player, int move);

    /// <summary>Changes which game a farmer's table is playing, before the first move or once a round is over.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Change(ISimContext context, PlayerState player);

    /// <summary>Clears the frame for another round once one is over, the other side opening this time.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Again(ISimContext context, PlayerState player);

    /// <summary>Gets a farmer up from their game, which ends it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Leave(ISimContext context, PlayerState player);

    /// <summary>Picks the computer's move.</summary>
    /// <param name="match">The game.</param>
    /// <param name="side">The side to move.</param>
    /// <param name="cunning">How often it looks ahead, from 0 to 1.</param>
    /// <param name="random">Chance.</param>
    /// <returns>A column with room in it or an empty rail, or -1 when the board is full.</returns>
    int Choose(MatchState match, int side, float cunning, Random random);

    /// <summary>Ends games somebody has left, and lets the computer take its turns.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Tabletop(ISocial social) : ITabletop
{
    private readonly float thought = 0.9f;
    private readonly float houseCunning = 0.7f;
    private readonly float near = 3.5f;
    private readonly int friendship = 20;

    /// <inheritdoc />
    public void Sit(ISimContext context, PlayerState player, MapState map, Cell table)
    {
        if (Of(context, player.Id) is not null)
        {
            return;
        }

        player.Mounted = false;
        MatchState? there = context.State.Matches.FirstOrDefault(match => match.Map == map.Id && match.Table == table);

        if (there is null)
        {
            context.State.Matches.Add(new MatchState { Player = player.Id, Map = map.Id, Table = table });
        }
        else if (!there.Matched)
        {
            there.Rival = player.Id;
            context.Toast(there.Player, $"{player.Name} sits down across from you.");
        }
        else
        {
            context.Toast(player.Id, "That table is taken.");
            return;
        }

        context.Sound("knock", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Challenge(ISimContext context, PlayerState player, string neighbor)
    {
        MatchState? held = Of(context, player.Id);

        if (neighbor == "house")
        {
            if (held is { Table: not null, Matched: false })
            {
                held.Neighbor = neighbor;
            }

            return;
        }

        if (player.Conversation?.Villager != neighbor || !context.State.Villagers.TryGetValue(neighbor, out VillagerState? villager))
        {
            return;
        }

        player.Conversation = null;

        if (context.State.Matches.Any(match => match.Neighbor == neighbor))
        {
            context.Toast(player.Id, $"{context.Catalog.Villager(neighbor)!.Name} is in the middle of a game.");
            return;
        }

        // The cook and the diners are spoken for until the supper is over, though the host may still talk with them.
        if (context.State.Supper.Holds(neighbor))
        {
            context.Toast(player.Id, $"{context.Catalog.Villager(neighbor)!.Name} is busy with the supper.");
            return;
        }

        Leave(context, player);
        player.Mounted = false;
        context.State.Matches.Add(new MatchState { Player = player.Id, Map = villager.Map, Neighbor = neighbor });
        context.Sound("knock", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Drop(ISimContext context, PlayerState player, int move)
    {
        if (Of(context, player.Id) is { Matched: true, Result: 0 } match && match.SideOf(player.Id) == match.Turn)
        {
            Place(context, match, move);
        }
    }

    /// <inheritdoc />
    public void Change(ISimContext context, PlayerState player)
    {
        // A round under way is played out, so that nobody wriggles out of losing it.
        if (Of(context, player.Id) is not { } match || (match.Result == 0 && !match.IsBlank))
        {
            return;
        }

        if (match.Result != 0)
        {
            match.Opener = 3 - match.Opener;
        }

        match.Game = match.Game == TableGame.Acorns ? TableGame.Fences : TableGame.Acorns;
        Start(match);
        context.Sound("knock", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Again(ISimContext context, PlayerState player)
    {
        if (Of(context, player.Id) is not { Matched: true } match || match.Result == 0)
        {
            return;
        }

        match.Opener = 3 - match.Opener;
        Start(match);
    }

    /// <inheritdoc />
    public void Leave(ISimContext context, PlayerState player)
    {
        if (Of(context, player.Id) is not { } match)
        {
            return;
        }

        context.State.Matches.Remove(match);
        string? other = match.Player == player.Id ? match.Rival : match.Player;

        if (other is not null)
        {
            context.Toast(other, $"{player.Name} left the table.");
        }
    }

    /// <inheritdoc />
    public int Choose(MatchState match, int side, float cunning, Random random)
    {
        if (match.Game == TableGame.Fences)
        {
            return Rail(match, cunning, random);
        }

        List<int> open = [.. Enumerable.Range(0, MatchState.Columns).Where(column => match.Landing(column) >= 0)];

        if (open.Count == 0)
        {
            return -1;
        }

        // Even the dreamiest player seldom misses four of their own.
        if (random.NextSingle() < 0.5f + (cunning / 2) && Winning(match, open, side) is { } win)
        {
            return win;
        }

        if (random.NextSingle() < cunning && Winning(match, open, 3 - side) is { } block)
        {
            return block;
        }

        // A move that lets the other side finish on top of it is one a careful player passes over.
        if (random.NextSingle() < cunning && open.Where(column => !Gives(match, column, side)).ToList() is { Count: > 0 } safe)
        {
            open = safe;
        }

        return random.NextSingle() < cunning
            ? open.MaxBy(column => Worth(match, match.Landing(column), side) + random.Next(3))
            : open[random.Next(open.Count)];
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (MatchState match in context.State.Matches.ToList())
        {
            if (!Stands(context, match))
            {
                context.State.Matches.Remove(match);
                continue;
            }

            if (match.Neighbor is { } neighbor && match.Turn == 2 && match.Result == 0 && (match.Thinking -= seconds) <= 0)
            {
                float cunning = context.Catalog.Villager(neighbor)?.Cunning / 100f ?? houseCunning;
                Place(context, match, Choose(match, 2, cunning, context.Random));
            }
        }
    }

    private MatchState? Of(ISimContext context, string player)
        => context.State.Matches.FirstOrDefault(match => match.Holds(player));

    // A game breaks up when anyone in it goes off, falls asleep or is knocked down, or its table is taken up.
    private bool Stands(ISimContext context, MatchState match)
    {
        float x;
        float y;

        if (match.Table is { } table)
        {
            if (!context.State.Maps.TryGetValue(match.Map, out MapState? map) || map.ObjectAt(table) is not { Item: "game_table" })
            {
                return false;
            }

            (x, y) = (table.X + 0.5f, table.Y + 0.5f);
        }
        else
        {
            if (match.Neighbor is null || !context.State.Villagers.TryGetValue(match.Neighbor, out VillagerState? villager) || villager.Map != match.Map)
            {
                return false;
            }

            (x, y) = (villager.X, villager.Y);
        }

        return Seated(match.Player) && (match.Rival is null || Seated(match.Rival));

        bool Seated(string id)
            => context.State.Players.TryGetValue(id, out PlayerState? player) && player.Connected && player.Map == match.Map
                && player.Activity == PlayerActivity.Idle && MathF.Abs(player.X - x) < near && MathF.Abs(player.Y - y) < near;
    }

    // A fresh board for the game in hand, the opener to move.
    private void Start(MatchState match)
    {
        match.Clear();
        match.Turn = match.Opener;
        match.Last = -1;
        match.Result = 0;
        match.Round++;
        match.Thinking = thought;
    }

    // Closing a field earns another rail; the fuller paddock wins once the last is closed.
    private void Lay(ISimContext context, MatchState match, int rail)
    {
        if (!match.CanLay(rail))
        {
            return;
        }

        int closed = match.Lay(rail, match.Turn);
        match.Last = rail;
        int acorns = match.Tally(1);
        int berries = match.Tally(2);

        if (acorns + berries == MatchState.Fields * MatchState.Fields)
        {
            match.Result = acorns > berries ? 1 : berries > acorns ? 2 : 3;
            Finish(context, match);
            return;
        }

        if (closed == 0)
        {
            match.Turn = 3 - match.Turn;
        }

        match.Thinking = closed == 0 ? thought : thought / 2;
    }

    // A field with three sides is seldom left lying, and a careful player gives no third side away until they must.
    private int Rail(MatchState match, float cunning, Random random)
    {
        List<int> open = [.. Enumerable.Range(0, MatchState.Rails).Where(match.CanLay)];

        if (open.Count == 0)
        {
            return -1;
        }

        List<int> closing = [.. open.Where(rail => match.Beside(rail).Any(field => match.Sides(field) == 3))];

        if (closing.Count > 0 && random.NextSingle() < 0.5f + (cunning / 2))
        {
            return closing[random.Next(closing.Count)];
        }

        if (random.NextSingle() >= cunning)
        {
            return open[random.Next(open.Count)];
        }

        List<int> safe = [.. open.Where(rail => match.Beside(rail).All(field => match.Sides(field) < 2))];

        return safe.Count > 0
            ? safe[random.Next(safe.Count)]
            : open.MinBy(rail => Given(match, rail) + (random.NextSingle() / 2));
    }

    // How many fields the other side could close one after another once a rail is laid.
    private int Given(MatchState match, int rail)
    {
        MatchState trial = match with { Board = [.. match.Board] };
        trial.Lay(rail, 1);
        int given = 0;

        while (Enumerable.Range(0, MatchState.Rails).Where(next => trial.CanLay(next) && trial.Beside(next).Any(field => trial.Sides(field) == 3)).Select(next => (int?)next).FirstOrDefault() is { } closer)
        {
            given += trial.Lay(closer, 2);
        }

        return given;
    }

    private void Place(ISimContext context, MatchState match, int column)
    {
        if (match.Game == TableGame.Fences)
        {
            Lay(context, match, column);
            return;
        }

        int place = match.Landing(column);

        if (place < 0)
        {
            return;
        }

        match.Board[place] = match.Turn;
        match.Last = place;

        if (match.Run(place, match.Turn).Count > 0)
        {
            match.Result = match.Turn;
        }
        else if (match.Board.All(piece => piece != 0))
        {
            match.Result = 3;
        }
        else
        {
            match.Turn = 3 - match.Turn;
            match.Thinking = thought;
        }

        if (match.Result != 0)
        {
            Finish(context, match);
        }
    }

    // A game finished with a neighbor warms them to the farmer, win or lose, once a day.
    private void Finish(ISimContext context, MatchState match)
    {
        if (match.Neighbor is not { } neighbor || context.Catalog.Villager(neighbor) is not { } info || !context.State.Players.TryGetValue(match.Player, out PlayerState? player))
        {
            return;
        }

        WorldFacts world = context.State.World;

        if (match.Result == 1)
        {
            world.Count("table_wins");
        }

        string played = $"played_{player.Id}_{neighbor}";

        if (world.Total(played) != world.Day)
        {
            world.Count(played, world.Day - world.Total(played));
            social.Befriend(player, neighbor, friendship);
            context.Toast(player.Id, $"{info.Name} enjoyed the game. (+friendship)");
        }
    }

    private int? Winning(MatchState match, List<int> open, int side)
        => open.Where(column => match.Run(match.Landing(column), side).Count > 0).Select(column => (int?)column).FirstOrDefault();

    private bool Gives(MatchState match, int column, int side)
    {
        int place = match.Landing(column);

        if (place < MatchState.Columns)
        {
            return false;
        }

        match.Board[place] = side;
        bool gives = match.Run(place - MatchState.Columns, 3 - side).Count > 0;
        match.Board[place] = 0;
        return gives;
    }

    // Every run of four through a place counts for more the nearer it is to being somebody's, and the middle counts for itself.
    private int Worth(MatchState match, int place, int side)
    {
        int column = place % MatchState.Columns;
        int row = place / MatchState.Columns;
        int worth = 3 - Math.Abs(3 - column);

        foreach ((int across, int down) in (ReadOnlySpan<(int, int)>)[(1, 0), (0, 1), (1, 1), (1, -1)])
        {
            for (int start = -3; start <= 0; start++)
            {
                int mine = 0;
                int theirs = 0;
                bool inside = true;

                for (int step = start; step < start + 4; step++)
                {
                    int x = column + (across * step);
                    int y = row + (down * step);

                    if (x < 0 || x >= MatchState.Columns || y < 0 || y >= MatchState.Rows)
                    {
                        inside = false;
                        break;
                    }

                    int piece = match.Board[(y * MatchState.Columns) + x];
                    mine += piece == side ? 1 : 0;
                    theirs += piece == 3 - side ? 1 : 0;
                }

                if (inside && theirs == 0)
                {
                    worth += mine switch { 0 => 1, 1 => 4, _ => 16 };
                }
                else if (inside && mine == 0)
                {
                    worth += theirs switch { 1 => 2, _ => 10 };
                }
            }
        }

        return worth;
    }
}
