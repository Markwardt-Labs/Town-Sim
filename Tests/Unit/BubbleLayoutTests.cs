namespace Markwardt.TownSim;

/// <summary>Tests of the sums of speech bubbles: wrapping, sizes and staying on the screen.</summary>
internal sealed class BubbleLayoutTests(Node testScene) : TestClass(testScene)
{
    private readonly BubbleLayout layout = new();

    /// <summary>A short line is one row, and a longer one breaks between words into rows that all fit.</summary>
    [Test]
    public void LinesBreakBetweenWords()
    {
        layout.Wrap("Hello there", Width).ShouldBe(["Hello there"]);

        IReadOnlyList<string> rows = layout.Wrap(string.Join(' ', Enumerable.Repeat("seeds today", 12)), Width);

        rows.Count.ShouldBeGreaterThan(1);
        rows.ShouldAllBe(row => Width(row) <= layout.Widest * 1.6f - (layout.MarginX * 2));
        string.Join(' ', rows).ShouldBe(string.Join(' ', Enumerable.Repeat("seeds today", 12)));
    }

    /// <summary>A last word that would stand alone takes the one before it down.</summary>
    [Test]
    public void NoWordIsLeftAlone()
    {
        float room = layout.Widest - (layout.MarginX * 2);

        layout.Wrap("one two three four", row => row.Length * room / 14).ShouldBe(["one two", "three four"]);
    }

    /// <summary>A word wider than a row is cut, so that nothing runs out of the balloon.</summary>
    [Test]
    public void ALongWordIsCut()
    {
        IReadOnlyList<string> rows = layout.Wrap(new string('x', 120), Width);

        rows.Count.ShouldBeGreaterThan(1);
        rows.ShouldAllBe(row => Width(row) <= layout.Widest * 1.6f - (layout.MarginX * 2));
        string.Concat(rows).ShouldBe(new string('x', 120));
    }

    /// <summary>A speech that would stand tall is given a broader balloon, and a short one the usual.</summary>
    [Test]
    public void LongSpeechesGetBroaderBalloons()
    {
        string speech = string.Join(' ', Enumerable.Repeat("A very long thing to say.", 14));
        Vector2 usual = layout.Size(layout.Wrap("Seeds today?", Width), Width);
        Vector2 broad = layout.Size(layout.Wrap(speech, Width), Width);

        usual.X.ShouldBeLessThan(layout.Widest + 1);
        broad.X.ShouldBeGreaterThan(layout.Widest + 20);
        layout.Wrap(speech, Width).Count.ShouldBeLessThanOrEqualTo(8);
    }

    /// <summary>A name takes a row of its own, and a wide name widens the balloon.</summary>
    [Test]
    public void ANameTakesARow()
    {
        IReadOnlyList<string> rows = ["Hi"];

        Vector2 plain = layout.Size(rows, Width);
        Vector2 named = layout.Size(rows, Width, 40);

        named.Y.ShouldBe(plain.Y + layout.LineHeight);
        named.X.ShouldBeGreaterThan(plain.X);
    }

    /// <summary>A balloon sits centred over the head with its tail on the head, above it when it can.</summary>
    [Test]
    public void ABalloonSitsOverTheHead()
    {
        BubblePlace place = layout.Place(new Vector2(60, 20), new Vector2(200, 100), new Vector2(200, 118), new Rect2(0, 0, 480, 270));

        place.Below.ShouldBeFalse();
        place.Box.Position.X.ShouldBe(170);
        place.Box.End.Y.ShouldBeLessThan(100);
        place.TailX.ShouldBe(200);
    }

    /// <summary>A balloon is kept in from every edge of the screen, with its tail still reaching toward the speaker.</summary>
    [Test]
    public void ABalloonStaysOnTheScreen()
    {
        Rect2 screen = new(0, 4, 480, 200);
        Vector2 size = new(100, 30);

        BubblePlace left = layout.Place(size, new Vector2(5, 100), new Vector2(5, 118), screen);
        BubblePlace right = layout.Place(size, new Vector2(478, 100), new Vector2(478, 118), screen);
        BubblePlace far = layout.Place(size, new Vector2(900, 100), new Vector2(900, 118), screen);

        left.Box.Position.X.ShouldBeGreaterThanOrEqualTo(0);
        right.Box.End.X.ShouldBeLessThanOrEqualTo(480);
        far.Box.End.X.ShouldBeLessThanOrEqualTo(480);
        left.TailX.ShouldBeInRange(left.Box.Position.X, left.Box.End.X);
        far.TailX.ShouldBeInRange(far.Box.Position.X, far.Box.End.X);
    }

    /// <summary>With no room above the head the balloon hangs below the feet, and with room nowhere it is clamped into the screen.</summary>
    [Test]
    public void ABalloonHangsBelowWhenThereIsNoRoomAbove()
    {
        Rect2 screen = new(0, 4, 480, 200);

        BubblePlace below = layout.Place(new Vector2(80, 40), new Vector2(200, 20), new Vector2(200, 38), screen);
        BubblePlace cramped = layout.Place(new Vector2(80, 120), new Vector2(200, 20), new Vector2(200, 190), screen);

        below.Below.ShouldBeTrue();
        below.Box.Position.Y.ShouldBeGreaterThan(38);
        cramped.Box.Position.Y.ShouldBeGreaterThanOrEqualTo(screen.Position.Y);
        cramped.Box.End.Y.ShouldBeLessThanOrEqualTo(screen.End.Y);
    }

    /// <summary>A balloon that would hide whoever is spoken to from above the head hangs below the feet instead.</summary>
    [Test]
    public void ABalloonHangsBelowRatherThanHideTheListener()
    {
        Rect2 screen = new(0, 4, 480, 260);

        BubblePlace hiding = layout.Place(new Vector2(80, 30), new Vector2(200, 100), new Vector2(200, 118), screen, new Rect2(194, 60, 12, 30));
        BubblePlace clear = layout.Place(new Vector2(80, 30), new Vector2(200, 100), new Vector2(200, 118), screen, new Rect2(260, 100, 12, 30));

        hiding.Below.ShouldBeTrue();
        clear.Below.ShouldBeFalse();
    }

    /// <summary>How long a line is read: a couple of seconds at the least, longer for longer lines, and not forever.</summary>
    [Test]
    public void ReadingTakesAsLongAsTheLine()
    {
        VillagerState villager = new() { Id = "x" };

        villager.ReadingSeconds("Hi").ShouldBeGreaterThanOrEqualTo(2.5f);
        villager.ReadingSeconds(new string('a', 100)).ShouldBeGreaterThan(villager.ReadingSeconds("Hi"));
        villager.ReadingSeconds(new string('a', 5000)).ShouldBeLessThanOrEqualTo(12);

        villager.Say("A line");
        villager.Bubble.ShouldBe("A line");
        villager.BubbleSeconds.ShouldBe(villager.ReadingSeconds("A line"));
    }

    private float Width(string row)
        => row.Length * 5;
}
