namespace Markwardt.TownSim;

/// <summary>A tooltip box beside whatever a gamepad or the keys have picked out, saying what the mouse would by pointing at it.</summary>
internal sealed partial class FocusHint(IUiKit ui) : PanelContainer
{
    private readonly float widest = 200;
    private readonly float usualSize = 8;
    private readonly float gap = 2;
    private Label words = null!;

    /// <summary>Gets what the box says, or nothing when it is put away.</summary>
    public string Text => Visible ? words.Text : "";

    /// <inheritdoc />
    public override void _Ready()
    {
        Theme = ui.Theme;
        AddThemeStyleboxOverride("panel", ui.Theme.GetStylebox("panel", "TooltipPanel"));
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 2;
        Visible = false;
        words = ui.Text("");
        words.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(words);
    }

    /// <summary>Tells of a control, or puts the box away when there is nothing to tell.</summary>
    /// <param name="target">The control picked out, or null.</param>
    /// <param name="root">The screen it is on; a control's words may be those of a row around it, up to this.</param>
    public void Point(Control? target, Control root)
    {
        string text = "";

        if (target is not null && root.IsAncestorOf(target) && InSight(target, root))
        {
            for (Node? at = target; at is Control control && control != root && text.Length == 0; at = at.GetParent())
            {
                text = control.TooltipText;
            }
        }

        if (text.Length == 0)
        {
            Visible = false;
            return;
        }

        if (words.Text != text || !Visible)
        {
            Say(text);
        }

        Place(target!.GetGlobalRect());
        Visible = true;
    }

    // A page scrolled by hand can carry what has the focus out of view, where a box would point at nothing.
    private bool InSight(Control target, Control root)
    {
        for (Node? at = target.GetParent(); at is Control control && control != root; at = at.GetParent())
        {
            if (control is ScrollContainer scroll && !scroll.GetGlobalRect().Intersects(target.GetGlobalRect()))
            {
                return false;
            }
        }

        return true;
    }

    private void Say(string text)
    {
        words.AutowrapMode = TextServer.AutowrapMode.Off;
        words.CustomMinimumSize = Vector2.Zero;
        words.Text = text;

        // Larger letters take a wider box, as far as the screen goes, or lines that were written to fit would each be broken again.
        float room = MathF.Min(widest * words.GetThemeFontSize("font_size") / usualSize, GetViewportRect().Size.X - (2 * gap) - GetThemeStylebox("panel").GetMinimumSize().X);

        if (words.GetMinimumSize().X > room)
        {
            words.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            words.CustomMinimumSize = new Vector2(room, 0);
        }
    }

    // Over the control, or under it where there is no room above, and never off the screen.
    private void Place(Rect2 at)
    {
        ResetSize();
        Vector2 room = GetViewportRect().Size;
        float x = Math.Clamp(at.GetCenter().X - (Size.X / 2), gap, MathF.Max(gap, room.X - Size.X - gap));
        float above = at.Position.Y - Size.Y - gap;
        float y = above >= gap ? above : MathF.Max(gap, MathF.Min(at.End.Y + gap, room.Y - Size.Y - gap));
        GlobalPosition = new Vector2(MathF.Floor(x), MathF.Floor(y));
    }
}
