namespace Markwardt.TownSim;

/// <summary>Checks the drawings that change a hairstyle: every one an option names exists, every row is sixteen columns of known letters, and a left drawing has its right.</summary>
internal sealed class HairPieceTests(Node testScene) : TestClass(testScene)
{
    private readonly HairPieces pieces = new();

    /// <summary>Every drawing an option of any hairstyle names is there.</summary>
    [Test]
    public void EveryNamedPieceExists()
    {
        HashSet<string> names = [.. pieces.Names];

        foreach (HairInfo info in Wardrobe.Hairs)
        {
            foreach (string piece in info.Axes.SelectMany(axis => axis.Options).Select(option => (option.Effects as HairEffects)?.Piece).OfType<string>())
            {
                names.ShouldContain(piece, info.Name);
            }
        }
    }

    /// <summary>Every row of every drawing is sixteen columns of letters the painter knows, and every drawing has some rows.</summary>
    [Test]
    public void EveryRowIsWellFormed()
    {
        foreach (string name in pieces.Names)
        {
            HairPatch patch = pieces.Find(name, "");
            IReadOnlyList<string>[] views = [patch.Front, patch.Side, patch.OtherSide, patch.Back, patch.Behind];

            (views.Any(rows => rows.Count > 0) || patch.Tip != '\0').ShouldBeTrue(name);

            foreach (string row in views.SelectMany(rows => rows))
            {
                row.Length.ShouldBe(16, $"{name} {row}");
                row.ShouldAllBe(letter => ".xLmdhaABgGosSz123456".Contains(letter), $"{name} {row}");
                (row[0] == '.' && row[15] == '.').ShouldBeTrue($"{name} {row} touches the outer columns");
            }
        }
    }

    /// <summary>A high or low ponytail hangs far enough past the head to be seen from the front, below the shoulders, where hair put up in a bun is not.</summary>
    [Test]
    public void APonytailShowsFromTheFront()
    {
        CharacterPainter painter = new();
        int style = Wardrobe.Hairs.ToList().FindIndex(hair => hair.Name == "Long straight");
        List<VariantAxis> axes = [.. Wardrobe.Hairs[style].Axes];
        int ties = axes.FindIndex(axis => axis.Name == "Ties");

        byte[] Below(BodyType body, string tie)
        {
            int option = axes[ties].Options.ToList().FindIndex(found => found.Name == tie);
            CharacterStrip strip = painter.Paint(new Appearance { Body = body, Hair = style, HairColor = 6, HairChoices = Choices.Usual.With(ties, option) }, "idle");
            int width = strip.Frames * CharacterStrip.CellWidth * 4;
            return [.. Enumerable.Range(17, 15).SelectMany(row => strip.Wide.AsSpan(row * width, CharacterStrip.CellWidth * 4).ToArray())];
        }

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (string tie in (string[])["High ponytail", "Low ponytail"])
            {
                Below(body, tie).SequenceEqual(Below(body, "Top bun")).ShouldBeFalse($"{body} {tie}");
            }
        }
    }

    /// <summary>Hair that hangs below the chin in one view reaches about as far from the front as from the side or behind, for every hairstyle at each length and way of tying it up.</summary>
    [Test]
    public void HairBelowTheChinShowsFromEveryView()
    {
        CharacterPainter painter = new();
        List<string> problems = [];

        for (int hair = 1; hair < Wardrobe.Hairs.Count; hair++)
        {
            HairInfo info = Wardrobe.Hairs[hair];
            BodyType body = (info.Fit & Presentation.Feminine) != Presentation.None ? BodyType.Feminine : BodyType.Masculine;
            IEnumerable<Choices> ways = info.Axes.SelectMany((axis, index) => axis.Name is "Length" or "Ties" ? Enumerable.Range(1, axis.Options.Count - 1).Select(option => Choices.Usual.With(index, option)) : []);
            Appearance bald = new() { Body = body };
            CharacterStrip without = painter.Paint(bald, "idle");
            int chin = Rig.For(bald).HeadTop + 11;

            foreach (Choices choices in ways.Prepend(Choices.Usual))
            {
                CharacterStrip strip = painter.Paint(bald with { Hair = hair, HairChoices = choices }, "idle");
                int width = strip.Frames * CharacterStrip.CellWidth * 4;

                // The lowest row of each view, front first, where the hair changes anything.
                int[] lowest = [.. Enumerable.Range(0, 4).Select(view => Enumerable.Range(0, 32).LastOrDefault(row => !strip.Wide.AsSpan(((view * 32) + row) * width, CharacterStrip.CellWidth * 4).SequenceEqual(without.Wide.AsSpan(((view * 32) + row) * width, CharacterStrip.CellWidth * 4))))];
                int others = lowest.Skip(1).Max();

                if (Math.Max(lowest[0], others) > chin && Math.Abs(lowest[0] - others) > 2)
                {
                    problems.Add($"{info.Name} {choices}: front to row {lowest[0]}, others to row {others}");
                }
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>A drawing for one side comes with its other side.</summary>
    [Test]
    public void LeftAndRightComeInPairs()
    {
        foreach (string name in pieces.Names.Where(name => name.EndsWith(" left", StringComparison.Ordinal)))
        {
            pieces.Names.ShouldContain(name[..^5] + " right");
        }
    }

    /// <summary>The hairstyles drawn whole or made from another have rows of sixteen columns in every view and cover the head from behind.</summary>
    [Test]
    public void EveryHairstyleCoversTheHeadFromBehind()
    {
        HairBook book = new(pieces);

        for (int style = 1; style < book.Styles.Count; style++)
        {
            string name = Wardrobe.Hairs[style].Name;

            foreach (string row in book.Styles[style].Front.Concat(book.Styles[style].Side).Concat(book.Styles[style].Back).Concat(book.Styles[style].Behind).Concat(book.Styles[style].OtherSide))
            {
                row.Length.ShouldBe(16, $"{name} {row}");
            }

            book.Styles[style].Back.Count.ShouldBeGreaterThan(8, name);
        }

        book.Styles.Count.ShouldBe(Wardrobe.Hairs.Count);
    }
}
