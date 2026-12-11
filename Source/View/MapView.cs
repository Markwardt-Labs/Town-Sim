namespace Markwardt.TownSim;

/// <summary>A small picture of the map a player is on, with where everyone is and where the ways lead.</summary>
internal sealed partial class MapView(GameState state, PlayerState self) : Control
{
    private readonly float outline = 3;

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

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!state.Maps.TryGetValue(self.Map, out MapState? map))
        {
            return;
        }

        float scale = MathF.Min(Size.X / map.Width, Size.Y / map.Height);
        Vector2 origin = new((Size.X - (map.Width * scale)) / 2, 0);
        Vector2 At(float x, float y) => origin + new Vector2(x * scale, y * scale);

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);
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
                Ground.Snow => new Color(0.9f, 0.93f, 0.97f),
                Ground.Ice => new Color(0.65f, 0.82f, 0.92f),
                Ground.Spring => new Color(0.3f, 0.75f, 0.75f),
                Ground.Seabed => new Color(0.34f, 0.55f, 0.6f),
                Ground.Chasm => new Color(0.06f, 0.12f, 0.24f),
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
                    ObjectKind.Scenery when found.Item.StartsWith("tree", StringComparison.Ordinal) => new Color(0.17f, 0.34f, 0.19f),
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

        foreach (BuildingState building in map.Buildings)
        {
            DrawRect(new Rect2(At(building.X, building.Y), new Vector2(building.Width * scale, building.Height * scale)), new Color(0.62f, 0.27f, 0.22f));
        }

        // The lamp shows on the map once it is lit for the night.
        if (map.Id == "headland" && state.World.BeaconLit && map.Buildings.FirstOrDefault(tower => tower.Id == "lighthouse") is { } lighthouse)
        {
            DrawCircle(At(lighthouse.X + (lighthouse.Width / 2f), lighthouse.Y + 0.6f), 3.5f, new Color(1, 0.9f, 0.4f));
        }

        // One name for each way out, however wide it is.
        foreach (IGrouping<string, Warp> way in map.Warps.GroupBy(warp => warp.Map))
        {
            Cell from = way.First().From;
            string name = map.Id == "reef" ? "Surface" : way.Key.IsMine ? "Mine" : way.Key.IsBarrow ? "Barrow" : way.Key == "settlement" ? state.World.Name : way.Key == "isle" ? "Gull Isle" : way.Key == "headland" ? "Gannet Head" : way.Key == "seacave" ? "Sea cave" : way.Key == "hollow" ? "Steaming Hollow" : char.ToUpperInvariant(way.Key[0]) + way.Key[1..];
            Vector2 spot = At(from.X + 0.5f, from.Y + 0.5f);
            DrawCircle(spot, 2.5f, new Color(1, 0.9f, 0.4f));
            Font font = ThemeDB.FallbackFont;
            float width = font.GetStringSize(name, HorizontalAlignment.Left, -1, 7).X;
            Vector2 label = Place(spot, width, font.GetAscent(7), font.GetDescent(7));
            DrawStringOutline(font, label, name, HorizontalAlignment.Left, -1, 7, 3, Colors.Black);
            DrawString(font, label, name, HorizontalAlignment.Left, -1, 7);
        }

        if (map.Id == "settlement")
        {
            foreach (AnimalState animal in state.Animals)
            {
                DrawCircle(At(animal.X, animal.Y), 1.5f, new Color(0.95f, 0.95f, 0.9f));
            }

            foreach (SlimeState slime in state.Slimes)
            {
                DrawCircle(At(slime.X, slime.Y), 1.5f, new Color(0.55f, 0.95f, 0.55f));
            }
        }

        foreach (TreasureState hunt in state.Players.Values.Where(player => player.Connected).Select(player => player.Treasure).OfType<TreasureState>().Where(hunt => hunt.Map == map.Id))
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

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id))
        {
            DrawCircle(At(villager.X, villager.Y), 2.2f, new Color(0.95f, 0.55f, 0.85f));
        }

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map.Id))
        {
            DrawCircle(At(player.X, player.Y), 3.5f, Colors.Black);
            DrawCircle(At(player.X, player.Y), 2.5f, player == self ? Colors.White : new Color(0.4f, 0.85f, 1));
        }
    }
}
