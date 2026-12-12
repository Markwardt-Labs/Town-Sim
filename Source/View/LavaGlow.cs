namespace Markwardt.TownSim;

/// <summary>The light lava gives off once the day dims: the molten tiles keep their own brightness and warm the ground along their banks.</summary>
internal sealed partial class LavaGlow : Node2D
{
    private readonly List<(Vector2 At, bool[] Banked)> molten = [];
    private readonly GradientTexture2D halo = new()
    {
        Width = 48,
        Height = 48,
        Fill = GradientTexture2D.FillEnum.Radial,
        FillFrom = new Vector2(0.5f, 0.5f),
        FillTo = new Vector2(1, 0.5f),
        Gradient = new Gradient { Colors = [new Color(1, 0.4f, 0.08f, 0.13f), new Color(1, 0.25f, 0.05f, 0)], Offsets = [0, 1] },
    };

    /// <summary>Creates a glow that is dark until it is lit.</summary>
    public LavaGlow()
    {
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        Visible = false;
    }

    /// <summary>Gets how many tiles of lava there are to glow.</summary>
    public int Count => molten.Count;

    /// <summary>Takes note of where the lava lies on a map.</summary>
    /// <param name="map">The map being shown.</param>
    public void Show(MapState map)
    {
        molten.Clear();

        for (int index = 0; index < map.Width * map.Height; index++)
        {
            Cell cell = map.CellAt(index);

            if (map.GroundAt(cell) == Ground.Lava)
            {
                // Left, right, above and below.
                bool[] banked = [.. ((Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)]).Select(side => map.GroundAt(side) != Ground.Lava)];
                molten.Add((new Vector2(cell.X * 16, cell.Y * 16), banked));
            }
        }

        QueueRedraw();
    }

    /// <summary>Sets how strongly the lava glows.</summary>
    /// <param name="strength">From nothing in daylight to one in the evening.</param>
    public void Light(float strength)
    {
        Visible = strength > 0 && molten.Count > 0;
        Modulate = new Color(1, 1, 1, strength);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach ((Vector2 at, bool[] banked) in molten)
        {
            // Inside the rounded banks, so that the crust along the edge stays dark.
            float bank = 3;
            Vector2 from = at + new Vector2(banked[0] ? bank : 0, banked[2] ? bank : 0);
            Vector2 to = at + new Vector2(banked[1] ? 16 - bank : 16, banked[3] ? 16 - bank : 16);
            DrawRect(new Rect2(from, to - from), new Color(0.3f, 0.15f, 0.01f));

            if (banked[0] || banked[1] || banked[2] || banked[3])
            {
                DrawTexture(halo, at + new Vector2(-16, -16));
            }
        }
    }
}
