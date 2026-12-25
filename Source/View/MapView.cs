namespace Markwardt.TownSim;

/// <summary>A small picture of the map a player is on, with whose face is where and where the ways lead.</summary>
internal sealed partial class MapView(GameState state, PlayerState first, ScreenServices services) : Control
{
    private readonly string selfId = first.Id;
    private Rect2 shown;
    private (MapState? Map, int Open) framed;
    private readonly float outline = 3;
    private readonly float mark = 6;
    // Room above the ground for the name of a way out that lies along the top edge.
    private readonly float headroom = 9;
    private readonly Vector2 faceSize = new(12, 12);
    private readonly Vector2 dotSize = new(4, 4);
    // How far a face may stand from its owner: past this a village's worth of faces would cover the village.
    private readonly float drift = 18;
    // Every step a face may be moved off its owner, nearest first.
    private readonly Vector2[] nudges = [.. Enumerable.Range(-8, 17).SelectMany(x => Enumerable.Range(-8, 17).Select(y => new Vector2(x * 2, y * 2))).OrderBy(nudge => nudge.LengthSquared())];

    private PlayerState Self => state.Players.GetValueOrDefault(selfId) ?? first;

    /// <summary>Gets where the text of a label starts, so that it and its outline lie wholly inside the view.</summary>
    /// <param name="spot">The point the label is for.</param>
    /// <param name="width">The width of the text.</param>
    /// <param name="ascent">How far the text rises above its baseline.</param>
    /// <param name="descent">How far the text drops below its baseline.</param>
    /// <returns>The left end of the baseline.</returns>
    public Vector2 Place(Vector2 spot, float width, float ascent, float descent)
        => new(
            Math.Clamp(spot.X - (width / 2), outline, MathF.Max(outline, Size.X - width - outline)),
            Math.Clamp(spot.Y - 3, ascent + outline, MathF.Max(ascent + outline, Size.Y - descent - outline)));

    /// <summary>Gets where on the view a point of the player's map is drawn.</summary>
    /// <param name="x">The column, in tiles.</param>
    /// <param name="y">The row, in tiles.</param>
    /// <returns>The point of the view.</returns>
    public Vector2 Locate(float x, float y)
    {
        if (state.Maps.TryGetValue(Self.Map, out MapState? map))
        {
            Frame(map);
        }

        return Point(x, y);
    }

    /// <summary>Names whoever's face, or whichever passing sight's mark, is at a point of the view.</summary>
    /// <param name="atPosition">The point.</param>
    /// <returns>The name, or empty where there is neither.</returns>
    public override string _GetTooltip(Vector2 atPosition)
    {
        if (!state.Maps.TryGetValue(Self.Map, out MapState? map))
        {
            return "";
        }

        Frame(map);
        return Faces(map).LastOrDefault(face => face.Frame.HasPoint(atPosition)).Name ?? Sights(map).FirstOrDefault(sight => sight.Area.HasPoint(atPosition)).Name ?? "";
    }

    /// <summary>Gets the areas of a map that show: those with no obstacle left in the way, and the one the player stands in.</summary>
    /// <param name="map">The map.</param>
    /// <returns>The identifiers of the areas shown.</returns>
    public HashSet<string> Opened(MapState map)
    {
        if (map.Areas.Count < 2)
        {
            return [.. map.AreaIds];
        }

        HashSet<string> gated = [.. services.Catalog.Obstacles.Where(obstacle => !state.World.Cleared.Contains(obstacle.Id)).Select(obstacle => obstacle.Area)];
        HashSet<string> open = [.. map.AreaIds.Where(area => !gated.Contains(area))];
        open.Add(map.AreaAt(Self.X, Self.Y));
        return open;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!state.Maps.TryGetValue(Self.Map, out MapState? map))
        {
            return;
        }

        Frame(map);
        float scale = Zoom();
        Vector2 At(float x, float y) => Point(x, y);
        HashSet<string> open = Opened(map);

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);

            if (!open.Contains(map.AreaAt(cell)))
            {
                continue;
            }

            Color color = map.GroundAt(cell) switch
            {
                Ground.Grass => new Color(0.36f, 0.55f, 0.28f),
                Ground.Water => new Color(0.25f, 0.45f, 0.75f),
                Ground.Path or Ground.Bridge => new Color(0.74f, 0.62f, 0.42f),
                Ground.Dirt => new Color(0.55f, 0.4f, 0.27f),
                Ground.Sand => new Color(0.86f, 0.78f, 0.53f),
                Ground.Stone or Ground.Floor or Ground.Rug => new Color(0.6f, 0.58f, 0.55f),
                Ground.Cave => new Color(0.4f, 0.34f, 0.32f),
                Ground.Alpine => new Color(0.5f, 0.62f, 0.46f),
                Ground.Scree => new Color(0.58f, 0.56f, 0.54f),
                Ground.Mud => new Color(0.32f, 0.34f, 0.24f),
                Ground.Dune => new Color(0.89f, 0.69f, 0.4f),
                Ground.Sandstone => new Color(0.74f, 0.6f, 0.4f),
                Ground.Wall or Ground.CaveWall => new Color(0.2f, 0.16f, 0.18f),
                Ground.SandWall => new Color(0.28f, 0.19f, 0.14f),
                Ground.Plating => new Color(0.56f, 0.46f, 0.3f),
                Ground.Bulkhead => new Color(0.17f, 0.13f, 0.16f),
                Ground.Snow => new Color(0.9f, 0.93f, 0.97f),
                Ground.Ice => new Color(0.65f, 0.82f, 0.92f),
                Ground.Spring => new Color(0.3f, 0.75f, 0.75f),
                Ground.Seabed => new Color(0.34f, 0.55f, 0.6f),
                Ground.Chasm => map.Id == "skyholm" ? new Color(0.62f, 0.8f, 0.95f) : new Color(0.06f, 0.12f, 0.24f),
                Ground.Vent => new Color(0.82f, 0.97f, 1),
                Ground.Ash => new Color(0.42f, 0.37f, 0.38f),
                Ground.Crag => new Color(0.2f, 0.13f, 0.15f),
                Ground.Lava => new Color(0.98f, 0.45f, 0.1f),
                Ground.Basalt => new Color(0.24f, 0.22f, 0.28f),
                Ground.Heath => new Color(0.46f, 0.55f, 0.36f),
                Ground.Shingle => new Color(0.68f, 0.66f, 0.62f),
                Ground.Cliff => new Color(0.3f, 0.28f, 0.3f),
                Ground.Brine => new Color(0.32f, 0.42f, 0.5f),
                Ground.Tuff => new Color(0.74f, 0.66f, 0.6f),
                Ground.Onsen => new Color(0.4f, 0.8f, 0.82f),
                Ground.Bluff => new Color(0.34f, 0.24f, 0.22f),
                _ => Colors.Transparent,
            };

            if (map.ObjectAt(cell) is { } found)
            {
                color = found.Kind switch
                {
                    ObjectKind.Tree or ObjectKind.Bush or ObjectKind.FruitTree => new Color(0.17f, 0.34f, 0.19f),
                    ObjectKind.Scenery when found.Item.StartsWith("tree", StringComparison.Ordinal) || found.Item is "bush" or "rock" or "stump" or "reeds" => new Color(0.17f, 0.34f, 0.19f),
                    ObjectKind.Rock => new Color(0.5f, 0.5f, 0.52f),
                    ObjectKind.Ore => new Color(0.85f, 0.65f, 0.4f),
                    ObjectKind.Obstacle => new Color(0.75f, 0.3f, 0.25f),
                    ObjectKind.LadderDown => Colors.Black,
                    ObjectKind.Trap => new Color(0.62f, 0.3f, 0.2f),
                    ObjectKind.Urn => new Color(0.82f, 0.46f, 0.26f),
                    ObjectKind.GiantCrop => new Color(0.95f, 0.6f, 0.2f),
                    _ => color,
                };
            }

            DrawRect(new Rect2(At(cell.X, cell.Y), new Vector2(scale, scale)), color);
        }

        // Each building is a little house: a red roof over a pale front with its door.
        foreach (BuildingState building in map.Buildings.Where(building => open.Contains(map.AreaAt(building.X, building.Y))))
        {
            Vector2 corner = At(building.X, building.Y);
            Vector2 size = new(building.Width * scale, building.Height * scale);
            float roof = size.Y * 0.55f;
            DrawRect(new Rect2(corner - Vector2.One, size + new Vector2(2, 2)), new Color(0.2f, 0.1f, 0.08f));
            DrawRect(new Rect2(corner + new Vector2(0, roof), new Vector2(size.X, size.Y - roof)), new Color(0.93f, 0.82f, 0.62f));
            DrawRect(new Rect2(corner, new Vector2(size.X, roof)), new Color(0.72f, 0.28f, 0.2f));
            DrawRect(new Rect2(corner, new Vector2(size.X, roof * 0.35f)), new Color(0.88f, 0.42f, 0.28f));
            DrawRect(new Rect2(corner + new Vector2((size.X / 2) - 1, roof), new Vector2(2, size.Y - roof)), new Color(0.36f, 0.2f, 0.14f));
        }

        // The lamp shows on the map once it is lit for the night.
        if (state.World.BeaconLit && map.Buildings.FirstOrDefault(tower => tower.Id == "lighthouse") is { } lighthouse)
        {
            DrawCircle(At(lighthouse.X + (lighthouse.Width / 2f), lighthouse.Y + 0.6f), 3.5f, new Color(1, 0.9f, 0.4f));
        }

        foreach ((Vector2 spot, ObjectKind kind, _, _) in Sights(map))
        {
            if (kind == ObjectKind.RainbowEnd)
            {
                Bow(spot);
            }
            else
            {
                Toadstools(spot);
            }
        }

        foreach (AnimalState animal in state.Animals.Where(animal => animal.Map == map.Id && open.Contains(map.AreaAt(animal.X, animal.Y))))
        {
            DrawCircle(At(animal.X, animal.Y), 1.5f, new Color(0.95f, 0.95f, 0.9f));
        }

        if (map.Has("settlement"))
        {
            foreach (SlimeState slime in state.Slimes)
            {
                DrawCircle(At(slime.X, slime.Y), 1.5f, new Color(0.55f, 0.95f, 0.55f));
            }
        }

        foreach (TreasureState hunt in state.Players.Values.Where(player => player.Connected).Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == map.Id && open.Contains(map.AreaAt(hunt.X, hunt.Y))))
        {
            Vector2 cross = At(hunt.X + 0.5f, hunt.Y + 0.5f);
            Vector2 arm = new(3.5f, 3.5f);
            DrawLine(cross - arm, cross + arm, Colors.Black, 3);
            DrawLine(cross + new Vector2(-arm.X, arm.Y), cross + new Vector2(arm.X, -arm.Y), Colors.Black, 3);
            DrawLine(cross - arm, cross + arm, new Color(1, 0.25f, 0.2f), 1.5f);
            DrawLine(cross + new Vector2(-arm.X, arm.Y), cross + new Vector2(arm.X, -arm.Y), new Color(1, 0.25f, 0.2f), 1.5f);
        }

        foreach (PetState pet in state.Pets.Where(pet => pet.Map == map.Id))
        {
            DrawCircle(At(pet.X, pet.Y), 1.5f, new Color(0.85f, 0.6f, 0.35f));
        }

        List<(Rect2 Frame, Vector2 Spot, Texture2D? Face, Color Ring, string Name)> faces = Faces(map);

        foreach ((Rect2 frame, _, _, Color ring, _) in faces.Where(face => face.Face is null))
        {
            DrawRect(frame.Grow(1), new Color(0.16f, 0.08f, 0.06f));
            DrawRect(frame, ring);
        }

        // A face moved aside for others is tied to where its owner is, under every face.
        foreach ((Rect2 frame, Vector2 spot, _, Color ring, _) in faces.Where(face => !face.Frame.Grow(1).HasPoint(face.Spot)))
        {
            DrawLine(spot, frame.GetCenter(), new Color(0.16f, 0.08f, 0.06f), 2);
            DrawLine(spot, frame.GetCenter(), ring, 1);
            DrawCircle(spot, 1.5f, ring);
        }

        foreach ((Rect2 frame, _, Texture2D? face, Color ring, _) in faces.Where(face => face.Face is not null))
        {
            DrawRect(frame.Grow(1), new Color(0.16f, 0.08f, 0.06f));
            DrawRect(frame, ring);
            DrawTextureRect(face, frame, false);
        }

        Ways(map);
    }

    // Where the rainbow comes down and where fairy rings are up, each with the room its mark takes on the view.
    private IEnumerable<(Vector2 Spot, ObjectKind Kind, string Name, Rect2 Area)> Sights(MapState map)
    {
        HashSet<string> open = Opened(map);

        foreach ((int index, MapObject found) in map.Objects)
        {
            if (found.Kind is ObjectKind.RainbowEnd or ObjectKind.FairyRing && open.Contains(map.AreaAt(map.CellAt(index))))
            {
                Cell cell = map.CellAt(index);
                Vector2 spot = Point(cell.X + 0.5f, cell.Y + 0.5f).Clamp(new Vector2(mark + 1, mark + 1), (Size - new Vector2(mark + 1, mark + 1)).Max(new Vector2(mark + 1, mark + 1)));
                yield return (spot, found.Kind, found.Kind == ObjectKind.RainbowEnd ? "Rainbow's end" : "Fairy ring", new Rect2(spot - new Vector2(mark, mark), new Vector2(mark * 2, mark * 2)));
            }
        }
    }

    // A little bow of colors with its foot on the spot.
    private void Bow(Vector2 spot)
    {
        Vector2 middle = spot + new Vector2(0, 2);
        DrawArc(middle, 4.5f, MathF.PI, MathF.Tau, 12, new Color(0.16f, 0.08f, 0.06f), 6);
        DrawArc(middle, 6, MathF.PI, MathF.Tau, 12, new Color(1, 0.35f, 0.3f), 1.5f);
        DrawArc(middle, 4.5f, MathF.PI, MathF.Tau, 12, new Color(1, 0.86f, 0.3f), 1.5f);
        DrawArc(middle, 3, MathF.PI, MathF.Tau, 12, new Color(0.35f, 0.65f, 1), 1.5f);
    }

    // A circle of little caps.
    private void Toadstools(Vector2 spot)
    {
        DrawCircle(spot, mark, new Color(0.16f, 0.08f, 0.06f, 0.75f));

        for (int cap = 0; cap < 6; cap++)
        {
            DrawCircle(spot + (Vector2.FromAngle(cap * MathF.Tau / 6) * (mark - 2)), 1.4f, new Color(1, 0.62f, 0.72f));
        }
    }

    // One name for each way out, however wide it is, lettered last so that no face covers it.
    private void Ways(MapState map)
    {
        Font font = services.Art.Lettering(7);
        int size = services.Art.LetteringSize;

        foreach ((Vector2 spot, string name, Vector2 label, _) in Labels(map))
        {
            DrawCircle(spot, 2.5f, new Color(1, 0.9f, 0.4f));
            DrawStringOutline(font, label, name, HorizontalAlignment.Left, -1, size, 3, Colors.Black);
            DrawString(font, label, name, HorizontalAlignment.Left, -1, size);
        }
    }

    private IEnumerable<(Vector2 Spot, string Name, Vector2 Label, Rect2 Area)> Labels(MapState map)
    {
        Font font = services.Art.Lettering(7);
        int size = services.Art.LetteringSize;

        HashSet<string> open = Opened(map);

        // An updraft leads nowhere but here, so it is not named as a way out.
        foreach (IGrouping<string, Warp> way in map.Warps.Where(warp => warp.Map != map.Id && open.Contains(map.AreaAt(warp.From))).GroupBy(warp => warp.Map))
        {
            Cell from = way.First().From;
            string name = map.Id == "reef" ? "Surface" : way.Key.IsMine ? "Mine" : way.Key.IsBarrow ? "Barrow" : way.Key.IsVault ? "Undervault" : way.Key == "seacave" ? "Sea cave" : "";

            if (name.Length == 0)
            {
                continue;
            }

            Vector2 spot = Point(from.X + 0.5f, from.Y + 0.5f);
            float width = font.GetStringSize(name, HorizontalAlignment.Left, -1, size).X;
            float ascent = font.GetAscent(size);
            float descent = font.GetDescent(size);
            Vector2 label = Place(spot, width, ascent, descent);
            yield return (spot, name, label, new Rect2(label.X, label.Y - ascent, width, ascent + descent).Grow(1));
        }
    }

    // The tiles the view takes in: those of the areas that show, so that what is still shut does not shrink them into a corner. Taken once before a map is drawn or pointed at, as every point on the view is worked out from it.
    private void Frame(MapState map)
    {
        HashSet<string> open = Opened(map);

        // The pointer asks on every move and a large map has a great many tiles.
        if (framed == (map, open.Count))
        {
            return;
        }

        framed = (map, open.Count);
        shown = new Rect2(0, 0, map.Width, map.Height);

        if (map.Areas.Count < 2)
        {
            return;
        }

        Cell low = new(map.Width, map.Height);
        Cell high = new(-1, -1);

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);

            if (map.GroundAt(cell) != Ground.Void && open.Contains(map.AreaAt(cell)))
            {
                low = new Cell(Math.Min(low.X, cell.X), Math.Min(low.Y, cell.Y));
                high = new Cell(Math.Max(high.X, cell.X), Math.Max(high.Y, cell.Y));
            }
        }

        if (high.X >= low.X)
        {
            shown = new Rect2(low.X, low.Y, high.X - low.X + 1, high.Y - low.Y + 1);
        }
    }

    private float Zoom()
        => MathF.Min(Size.X / shown.Size.X, (Size.Y - headroom) / shown.Size.Y);

    private Vector2 Point(float x, float y)
        => new Vector2((Size.X - (shown.Size.X * Zoom())) / 2, (Size.Y + headroom - (shown.Size.Y * Zoom())) / 2) + ((new Vector2(x, y) - shown.Position) * Zoom());

    // Each a face in a frame of the color that tells them apart, listed as drawn: villagers, then farmers, this screen's own on top. They are placed in the reverse order, so that the most important stay nearest to where they are and none hides another or a way's name. A villager with no room nearby is a dot where they stand, with no face.
    private List<(Rect2 Frame, Vector2 Spot, Texture2D? Face, Color Ring, string Name)> Faces(MapState map)
    {
        HashSet<string> open = Opened(map);
        List<(Vector2 Spot, Texture2D Face, Color Ring, string Name, bool Farmer)> owners =
        [
            .. state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id && open.Contains(map.AreaAt(villager.X, villager.Y)))
                .Select(villager => (Point(villager.X, villager.Y), services.Characters.Face(state, services.Catalog.Villager(villager.Id)!), new Color(0.98f, 0.86f, 0.62f), services.Catalog.Villager(villager.Id)!.Name, false)),
            .. state.Players.Values.Where(player => player.Connected && player.Map == map.Id && open.Contains(map.AreaAt(player.X, player.Y))).OrderBy(player => player.Id == selfId)
                .Select(player => (Point(player.X, player.Y), services.Characters.Portrait(player.Appearance), player.Id == selfId ? Colors.White : new Color(0.4f, 0.85f, 1), player.Name, true)),
        ];

        List<Rect2> taken = [.. Labels(map).Select(label => label.Area), .. Sights(map).Select(sight => sight.Area)];
        Rect2 view = new(Vector2.Zero, Size);
        List<(Rect2 Frame, Vector2 Spot, Texture2D? Face, Color Ring, string Name)> faces = [];

        foreach ((Vector2 spot, Texture2D face, Color ring, string name, bool farmer) in Enumerable.Reverse(owners))
        {
            Rect2 own = new((spot - (faceSize / 2)).Clamp(Vector2.One, (Size - faceSize - Vector2.One).Max(Vector2.One)), faceSize);
            Rect2? room = nudges.TakeWhile(nudge => nudge.LengthSquared() <= drift * drift)
                .Select(nudge => new Rect2(own.Position + nudge, faceSize))
                // A sliver of map is left between frames, or those standing together read as one blot.
                .Where(candidate => view.Encloses(candidate.Grow(1)) && !taken.Any(other => other.Intersects(candidate.Grow(2))))
                .Select(candidate => (Rect2?)candidate)
                .FirstOrDefault();
            // A farmer is never a mere dot: with nowhere to go, their face stays where they are.
            Rect2 frame = room ?? (farmer ? own : new Rect2(spot - (dotSize / 2), dotSize));
            taken.Add(frame.Grow(1));
            faces.Add((frame, spot, room is not null || farmer ? face : null, ring, name));
        }

        faces.Reverse();
        return faces;
    }
}
