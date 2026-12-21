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
