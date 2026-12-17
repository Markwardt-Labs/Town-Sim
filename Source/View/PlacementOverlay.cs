namespace Markwardt.TownSim;

/// <summary>The outline of a construction area held over the ground while its place is chosen: free tiles green, tiles in the way red, the building itself drawn faintly.</summary>
/// <param name="art">Where its pictures are.</param>
internal sealed partial class PlacementOverlay(IArt art) : Node2D
{
    private PlacementInfo? layout;
    private string[] sprites = [];

    /// <summary>Holds an area over the ground, or takes it away.</summary>
    /// <param name="info">Where the area lies and what is in its way, or null for none.</param>
    /// <param name="project">What is being built, whose building is drawn.</param>
    public void Hold(PlacementInfo? info, ProjectInfo? project)
    {
        layout = info;
        sprites = project is null ? [] : project.Id == "market" ? ["market_stall", "market_stall_b"] : [project.Id];
        Visible = info is not null;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (layout is not { } info)
        {
            return;
        }

        foreach (Cell cell in info.Area.Cells)
        {
            bool blocked = info.Blocked.Contains(cell);
            bool inside = info.Building.Contains(cell);
            Color tint = blocked ? new Color(0.95f, 0.2f, 0.18f, inside ? 0.6f : 0.45f) : new Color(0.3f, 0.9f, 0.4f, inside ? 0.42f : 0.28f);
            DrawRect(new Rect2(cell.X * 16, cell.Y * 16, 16, 16), tint);
            DrawRect(new Rect2((cell.X * 16) + 0.5f, (cell.Y * 16) + 0.5f, 15, 15), tint with { A = 0.7f }, false);
        }

        DrawRect(new Rect2(info.Area.X * 16, info.Area.Y * 16, info.Area.Width * 16, info.Area.Height * 16), new Color(1, 1, 1, 0.9f), false, 1.5f);
        DrawRect(new Rect2(info.Building.X * 16, info.Building.Y * 16, info.Building.Width * 16, info.Building.Height * 16), new Color(1, 0.9f, 0.5f, 0.95f), false, 1.5f);

        float across = info.Building.Width / (float)sprites.Length;

        for (int piece = 0; piece < sprites.Length; piece++)
        {
            if (!art.Has(sprites[piece]))
            {
                continue;
            }

            Rect2 region = art.Region(sprites[piece]);
            float middle = (info.Building.X + (across * (piece + 0.5f))) * 16;
            float feet = (info.Building.Y + info.Building.Height) * 16;
            DrawTextureRectRegion(art.Sheet, new Rect2(middle - (region.Size.X / 2), feet - region.Size.Y, region.Size), region, new Color(1, 1, 1, info.Valid ? 0.6f : 0.4f));
        }
    }
}
