namespace Markwardt.TownSim;

/// <summary>Tests of how a character gets their appearance on joining and how they change it afterwards.</summary>
internal sealed class CustomizeTests(Node testScene) : TestClass(testScene)
{
    private readonly Appearance sailor = new() { Body = BodyType.Masculine, Skin = 7, Hair = 8, HairChoices = new("1"), HairColor = 12, Beard = 4, Outfit = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Sailor"), OutfitChoices = new("01"), OutfitColor = 13, OutfitColor2 = 3, OutfitColor3 = 4 };

    /// <summary>Each new farmer is dressed in something valid, grown and unlike the others.</summary>
    [Test]
    public void NewFarmersLookDifferent()
    {
        TestGame game = new(7, "A", "B", "C", "D", "E", "F", "G", "H");

        game.State.Players.Values.ShouldAllBe(player => player.Dressed && Appearances.Valid(player.Appearance) && !player.Appearance.Child);
        game.State.Players.Values.Select(player => player.Appearance.Code).Distinct().Count().ShouldBe(8);
        game.State.Players.Values.Select(player => (player.Appearance.Skin, player.Appearance.Hair, player.Appearance.HairColor, player.Appearance.Outfit, player.Appearance.OutfitColor)).Distinct().Count().ShouldBe(8);
    }

    /// <summary>A player who brings a look is given it, as a grown person, and a character already in the game keeps theirs.</summary>
    [Test]
    public void ACharacterIsMadeAsChosen()
    {
        TestGame game = new(7, "Ada");

        PlayerState made = game.Simulation.Join("Bo", "bo-key", Attires.Dressed(sailor with { Child = true }));
        game.Simulation.Leave(made.Id);
        PlayerState again = game.Simulation.Join("Bo", "bo-key", Attires.Dressed(new Appearance()));

        made.Attires.Warm.ShouldBe(sailor);
        again.ShouldBeSameAs(made);
        again.Attires.Warm.ShouldBe(sailor);
    }

    /// <summary>Clothes and hair are changed to a look the wardrobe has, anywhere, and the change is seen at once.</summary>
    [Test]
    public void ALookIsChanged()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Stand(player, new Cell(14, 34));

        game.Send(player, CommandKind.Customize, text: Attires.Dressed(sailor).Code);

        player.Attires.Warm.ShouldBe(sailor);
        player.Dressed.ShouldBeTrue();
    }

    /// <summary>Locks are kept with the character that set them, only as parts there are, and not shared with the others in the game.</summary>
    [Test]
    public void LocksBelongToTheCharacter()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState ada = game.State.Players.Values.First();
        PlayerState bo = game.State.Players.Values.Last();

        game.Send(ada, CommandKind.Lock, number: (int)(AppearancePart.Body | AppearancePart.Eyes));
        game.Send(bo, CommandKind.Lock, number: -1);

        ada.Locks.ShouldBe(AppearancePart.Body | AppearancePart.Eyes);
        bo.Locks.ShouldBe(Appearances.Parts);
    }

    /// <summary>Whether the wardrobe keeps to the body is kept with the character, and it does until told otherwise.</summary>
    [Test]
    public void MatchingBelongsToTheCharacter()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState ada = game.State.Players.Values.First();
        PlayerState bo = game.State.Players.Values.Last();
        ada.AnyBody.ShouldBeFalse();

        game.Send(ada, CommandKind.Match, number: 0);

        ada.AnyBody.ShouldBeTrue();
        bo.AnyBody.ShouldBeFalse();
        game.Send(ada, CommandKind.Match, number: 1);
        ada.AnyBody.ShouldBeFalse();
    }

    /// <summary>A change is not a way to become a child, to wear something out of range or to change the dye of the outfit.</summary>
    [Test]
    public void OnlyAWardrobeLookIsAccepted()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        player.Outfit = "red";

        game.Send(player, CommandKind.Customize, text: Attires.Dressed(sailor with { Child = true }).Code);
        player.Attires.Warm.ShouldBe(sailor);
        game.Run(2);
        game.Send(player, CommandKind.Customize, text: string.Join('.', Enumerable.Repeat("500", 16)));

        Appearances.Valid(player.Attires).ShouldBeTrue();
        player.Attires.Warm.Child.ShouldBeFalse();
        player.Outfit.ShouldBe("red");
    }

    /// <summary>Words that are not a look change nothing, however long.</summary>
    [Test]
    public void GarbageChangesNothing()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Send(player, CommandKind.Customize, text: Attires.Dressed(sailor).Code);
        Attires before = player.Attires;

        foreach (string text in (string[])["", " ", "hello", "1.2.3", "a.b.c.d.e.f.g.h.i.j.k.l.m.n.o", "1.1.0.1.1.1.1.1.1.1.1.1.1", "1.1.0.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1", new string('9', 10000), string.Join('.', Enumerable.Repeat("1", 5000)), "\0\0\0"])
        {
            game.Run(2);
            game.Send(player, CommandKind.Customize, text: text);
            player.Attires.ShouldBe(before);
        }
    }

    /// <summary>A change cannot be made again at once, so it cannot be used to flood everyone with updates.</summary>
    [Test]
    public void ChangesAreRateLimited()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Appearance other = sailor with { Hair = 9 };

        game.Send(player, CommandKind.Customize, text: Attires.Dressed(sailor).Code);
        game.Send(player, CommandKind.Customize, text: Attires.Dressed(other).Code);
        player.Attires.Warm.ShouldBe(sailor);
        game.Messages.ShouldContain("Give it a moment before changing again.");

        game.Run(0.5f);
        game.Send(player, CommandKind.Customize, text: Attires.Dressed(other).Code);
        player.Attires.Warm.ShouldBe(sailor);

        game.Run(0.7f);
        game.Send(player, CommandKind.Customize, text: Attires.Dressed(other).Code);
        player.Attires.Warm.ShouldBe(other);
    }

    /// <summary>Each player's changes are limited apart from the others'.</summary>
    [Test]
    public void ChangesAreLimitedPerPlayer()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState ada = game.State.Players["ada"];
        PlayerState bo = game.State.Players["bo"];

        game.Send(ada, CommandKind.Customize, text: Attires.Dressed(sailor).Code);
        game.Send(bo, CommandKind.Customize, text: Attires.Dressed(sailor with { Hair = 2 }).Code);

        ada.Attires.Warm.ShouldBe(sailor);
        bo.Attires.Warm.Hair.ShouldBe(2);
    }

    /// <summary>The old way to change look does nothing now.</summary>
    [Test]
    public void TheOldDressCommandDoesNothing()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Stand(player, new Cell(5, 5), "home");
        Attires before = player.Attires;
        int look = player.Look;

        game.Send(player, CommandKind.Dress, number: 3);

        player.Attires.ShouldBe(before);
        player.Look.ShouldBe(look);
    }

    /// <summary>Thousands of random messages never leave a player with a look the wardrobe lacks, or as a child.</summary>
    [Test]
    public void FuzzedLooksStayValid()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Random random = new(99);
        string letters = "0123456789.-+ abc\0";

        for (int round = 0; round < 1500; round++)
        {
            string text = random.Next(3) switch
            {
                0 => new string([.. Enumerable.Range(0, random.Next(0, 80)).Select(_ => letters[random.Next(letters.Length)])]),
                1 => string.Join('.', Enumerable.Range(0, random.Next(10, 20)).Select(_ => random.Next(-300, 300))),
                _ => string.Join('|', Enumerable.Range(0, 4).Select(_ => string.Join('.', Enumerable.Range(0, 16).Select(_ => random.Next(-3, 40))))),
            };
            game.Simulation.Step(1.1f);
            game.Send(player, CommandKind.Customize, text: text);

            Appearances.Valid(player.Attires).ShouldBeTrue(text);
            player.Attires.Warm.Child.ShouldBeFalse(text);
        }
    }
}
