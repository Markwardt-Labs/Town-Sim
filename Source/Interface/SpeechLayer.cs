namespace Markwardt.TownSim;

/// <summary>Everything said in the player's own talk or scene, shown as speech balloons over the heads of those who say it, so that the panel at the foot of the screen holds only what the player can answer with.</summary>
internal sealed partial class SpeechLayer(ScreenServices services) : Control
{
    private readonly Dictionary<string, (SpeechBalloon Balloon, float Alpha)> balloons = [];
    private readonly float fade = 0.8f;
    private string echo = "";
    private float echoLeft;
    private bool waiting;
    private string heard = "";

    /// <summary>Gets or sets how far down the screen a balloon may reach, which the panel of answers leaves clear.</summary>
    public float Floor { get; set; }

    /// <summary>Gets how tall the balloon of the line now being said is, or 0 while there is none.</summary>
    public float Tallness => balloons.Values.Where(known => known.Alpha >= 1).Select(known => known.Balloon.Size.Y).DefaultIfEmpty().Max();

    /// <summary>Gets the balloons now up, by whom they are for ("you" for the player), with how clearly each shows.</summary>
    public IReadOnlyDictionary<string, (SpeechBalloon Balloon, float Alpha)> Balloons => balloons;

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>Has the player say what they chose, over their own head until the answer comes.</summary>
    /// <param name="words">The words of the answer chosen.</param>
    public void Echo(string words)
        => (echo, echoLeft, waiting) = (words, 3, false);

    /// <summary>Brings the balloons up to date with the player's talk.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    /// <param name="world">The picture of the world, which knows where everyone stands.</param>
    /// <param name="shown">Whether the balloons may show, which they do not while a page covers the screen.</param>
    /// <param name="delta">The time passed.</param>
    public void Refresh(GameState state, PlayerState self, WorldView world, bool shown, float delta)
    {
        Visible = shown;
        echoLeft -= delta;
        (string Who, string Words, string Name, bool More)? now = Current(self);
        Vector2 view = GetViewportRect().Size;
        Rect2 screen = new(0, 4, view.X, MathF.Max(40, view.Y - Floor - 4));

        if (now is { } speaking)
        {
            if (!balloons.TryGetValue(speaking.Who, out (SpeechBalloon Balloon, float Alpha) known))
            {
                known = (new SpeechBalloon(services.Art, services.Bubbles) { ZIndex = balloons.Count }, 0);
                AddChild(known.Balloon);
            }

            known.Balloon.Say(speaking.Words, speaking.Name);
            known.Balloon.More = speaking.More;
            balloons[speaking.Who] = (known.Balloon, 1);

            if (speaking.Words != heard && speaking.Words != "...")
            {
                services.Sounds.Play("talk");
            }

            heard = speaking.Words;
        }

        foreach (string who in balloons.Keys.ToList())
        {
            (SpeechBalloon balloon, float alpha) = balloons[who];
            alpha = who == now?.Who ? 1 : alpha - (delta / (self.Conversation is null ? 0.25f : fade));

            if (alpha <= 0)
            {
                balloon.QueueFree();
                balloons.Remove(who);
                continue;
            }

            balloons[who] = (balloon, alpha);
            balloon.Modulate = Colors.White with { A = Math.Min(1, alpha * 1.5f) };
            (Vector2 head, Vector2 feet) = Where(who, world, view);
            balloon.Put(head, feet, screen, Figure(who == "you" ? self.Conversation?.Villager ?? "" : "you", world));
            balloon.ZIndex = who == now?.Who ? 2 : 1;

            if (who != now?.Who)
            {
                balloon.More = false;
            }
        }

        Clear(now?.Who, screen);

        if (now is null)
        {
            heard = "";
        }
    }

    private (string Who, string Words, string Name, bool More)? Current(PlayerState self)
    {
        if (self.Conversation is not { } talk || (talk.Staged && talk.Line.Length == 0))
        {
            echo = "";
            waiting = false;
            return null;
        }

        // What was chosen is said over the player's head until the answer to it comes, or a few seconds pass with none asked for.
        if (talk.Thinking)
        {
            waiting = true;
        }
        else if (waiting || echoLeft <= 0)
        {
            echo = "";
            waiting = false;
        }

        string who = talk.Speaker.Length > 0 && services.Catalog.Villager(talk.Speaker) is not null ? talk.Speaker : talk.Villager;
        string name = services.Catalog.Villager(who)?.Name ?? (talk.Encounter.Length > 0 ? talk.Speaker : "");

        if (talk.Thinking)
        {
            return echo.Length > 0 ? ("you", echo, self.Name, false) : (who, "...", name, false);
        }

        return (who, talk.Line, name, (talk.Staged || talk.Encounter.Length > 0) && talk.Choices is ["Continue"]);
    }

    private (Vector2 Head, Vector2 Feet) Where(string who, WorldView world, Vector2 view)
    {
        if (world.Locate(who, out Vector2 head, out Vector2 feet))
        {
            return (head, feet);
        }

        // Somebody out of the picture is heard from the top of the screen.
        return (new Vector2(view.X / 2, 40), new Vector2(view.X / 2, 40));
    }

    private Rect2 Figure(string who, WorldView world)
        => world.Locate(who, out Vector2 head, out Vector2 feet) ? new Rect2(feet.X - 6, head.Y, 12, feet.Y - head.Y) : default;

    // A balloon that is on its way out is pushed up clear of the one being read, so that the two never lie over one another.
    private void Clear(string? current, Rect2 screen)
    {
        if (current is null || !balloons.TryGetValue(current, out (SpeechBalloon Balloon, float Alpha) front))
        {
            return;
        }

        Rect2 taken = front.Balloon.Place.Box;

        foreach (SpeechBalloon balloon in balloons.Where(pair => pair.Key != current).Select(pair => pair.Value.Balloon))
        {
            Rect2 box = balloon.Place.Box;

            if (box.Intersects(taken))
            {
                float top = Math.Max(screen.Position.Y, taken.Position.Y - box.Size.Y - 2);
                balloon.Position = new Vector2(box.Position.X, top);

                // With no room above, the old words go at once rather than show through the new ones.
                if (top + box.Size.Y > taken.Position.Y)
                {
                    balloon.Modulate = Colors.Transparent;
                }
            }
        }
    }
}
