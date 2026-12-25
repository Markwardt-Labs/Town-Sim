namespace Markwardt.TownSim;

/// <summary>Tests of the three attires: what each offers, how they are kept, and which one the host has a character wear.</summary>
internal sealed class AttireTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    private readonly Cell here = TestAt.Of("settlement", 14, 34);

    /// <summary>Every attire has plenty to choose from for both bodies: outfits, and hairstyles that suit it, and only the combat attire has helmets.</summary>
    [Test]
    public void EveryAttireHasPlentyOfChoice()
    {
        foreach (Presentation body in new[] { Presentation.Masculine, Presentation.Feminine })
        {
            foreach ((AttireKind kind, int outfits, int hairs) in new[] { (AttireKind.Warm, 20, 20), (AttireKind.Cold, 15, 20), (AttireKind.Combat, 12, 12) })
            {
                Wardrobe.Outfits.Count(outfit => (outfit.Fit & body) != Presentation.None && outfit.Suits(body, kind.Concept)).ShouldBeGreaterThanOrEqualTo(outfits, $"{kind} {body} outfits");
                Wardrobe.Hairs.Count(hair => (hair.Fit & body) != Presentation.None && hair.Suits(body, kind.Concept)).ShouldBeGreaterThanOrEqualTo(hairs, $"{kind} {body} hairstyles");
            }
        }

        Wardrobe.Helmets.Count.ShouldBeGreaterThanOrEqualTo(8);
        Wardrobe.Helmets.Skip(1).ShouldAllBe(helmet => helmet.Concepts == AttireConcepts.Combat);
    }

    /// <summary>The warm attire offers nothing heavy and the cold attire nothing bare, every attire offers every hairstyle and every way of wearing it, and every attire's default is something it offers.</summary>
    [Test]
    public void EachAttireOffersWhatSuitsIt()
    {
        Wardrobe.Outfits.Single(outfit => outfit.Name == "Winter parka").Concepts.ShouldBe(AttireConcepts.Cold);
        Wardrobe.Outfits.Single(outfit => outfit.Name == "Sundress").Concepts.ShouldBe(AttireConcepts.Warm);
        Wardrobe.Outfits.Single(outfit => outfit.Name == "Plate armor").Concepts.ShouldBe(AttireConcepts.Combat);

        OutfitInfo sundress = Wardrobe.Outfits.Single(outfit => outfit.Name == "Sundress");
        int shoes = sundress.AxisOf("Shoes");
        sundress.Offers(shoes, sundress.Axes[shoes].Options.ToList().FindIndex(option => option.Name == "Sandals"), AttireConcepts.Warm).ShouldBeTrue();
        sundress.Offers(shoes, sundress.Axes[shoes].Options.ToList().FindIndex(option => option.Name == "Sandals"), AttireConcepts.Cold).ShouldBeFalse();

        Wardrobe.Hairs.ShouldAllBe(hair => hair.Concepts == AttireConcepts.All && hair.Axes.All(axis => axis.Options.All(option => option.Concepts == AttireConcepts.All)));

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Attires made = Attires.Dressed(Appearances.Plain with { Body = body });

            Appearances.Valid(made).ShouldBeTrue(body.ToString());
            made.Warm.Helmet.ShouldBe(0);
            made.Cold.Helmet.ShouldBe(0);
            made.Combat.Helmet.ShouldBeGreaterThan(0);
            new[] { made.Warm.Outfit, made.Cold.Outfit, made.Combat.Outfit }.Distinct().Count().ShouldBe(3);
        }
    }

    /// <summary>The usual way of wearing an outfit is offered, on every axis, in an attire the outfit suits, so that none is left without the piece that makes it: a lab coat has its coat in the warm attire, its only one, and slippers go with pajamas in the cold one too.</summary>
    [Test]
    public void AnOutfitsUsualWayIsOfferedInOneOfItsAttires()
    {
        foreach (OutfitInfo outfit in Wardrobe.Outfits)
        {
            outfit.Axes.ShouldAllBe(axis => (axis.Options[0].Concepts & outfit.Concepts) != AttireConcepts.None, outfit.Name);
        }

        OutfitInfo coat = Wardrobe.Outfits.Single(outfit => outfit.Name == "Lab coat");
        OutfitInfo pajamas = Wardrobe.Outfits.Single(outfit => outfit.Name == "Pajamas");

        coat.Picked(coat.AxisOf("Layer"), coat.Fitted(Choices.Usual, Presentation.Both, AttireConcepts.Warm)).Name.ShouldBe("Coat");
        pajamas.Picked(pajamas.AxisOf("Shoes"), pajamas.Fitted(Choices.Usual, Presentation.Both, AttireConcepts.Cold)).Name.ShouldBe("Slippers");
    }

    /// <summary>Attires are read back from their code, whatever they hold, and share everything but outfit, hair and helmet.</summary>
    [Test]
    public void TheCodeRoundTripsAndSharesWhatIsShared()
    {
        Random random = new(11);

        for (int round = 0; round < 40; round++)
        {
            Attires made = Appearances.Reroll(random, Attires.Dressed(Appearances.Pleasant(random, [])));

            Attires.Parse(made.Code).ShouldBe(made);
            Appearances.Valid(made).ShouldBeTrue(made.Code);
            new[] { made.Cold, made.Combat }.ShouldAllBe(look => look.Body == made.Warm.Body && look.Skin == made.Warm.Skin && look.Eyes == made.Warm.Eyes && look.HairColor == made.Warm.HairColor && look.Beard == made.Warm.Beard);
        }

        Attires.Parse(null).ShouldBeNull();
        Attires.Parse("").ShouldBeNull();
        Attires.Parse("1.2.3|4|5").ShouldBeNull();
        Attires.Parse(Appearances.Plain.Code).ShouldBeNull();
        Attires.Parse($"{Appearances.Plain.Code}|{Appearances.Plain.Code}|{Appearances.Plain.Code}|x").ShouldBeNull();
    }

    /// <summary>A change made in one attire changes that attire's outfit and hair only, and a shared trait changes all three.</summary>
    [Test]
    public void AnEditChangesOneAttireOrAllOfThem()
    {
        Attires start = Attires.Dressed(Appearances.Plain);
        Appearance cold = start.Cold with { Outfit = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Hoodie"), OutfitChoices = Choices.Usual, Skin = 6, Eyes = 5 };
        Attires changed = start.With(AttireKind.Cold, cold);

        changed.Cold.Outfit.ShouldBe(cold.Outfit);
        changed.Warm.Outfit.ShouldBe(start.Warm.Outfit);
        changed.Combat.Outfit.ShouldBe(start.Combat.Outfit);
        new[] { changed.Warm, changed.Cold, changed.Combat }.ShouldAllBe(look => look.Skin == 6 && look.Eyes == 5);
    }

    /// <summary>The cold attire is worn in winter, in snow and in the cold places, never in the warm ones, and a building is as cold as the place it stands in.</summary>
    [Test]
    public void ColdIsDecidedByPlaceSeasonAndWeather()
    {
        TestGame game = new();
        GameState state = game.State;

        void Season(Season season, Weather weather)
        {
            state.World.Day = 1 + ((int)season * 28);
            state.World.Weather = weather;
        }

        Season(TownSim.Season.Spring, Weather.Sunny);
        state.IsCold("settlement", "settlement").ShouldBeFalse();
        state.IsCold("home", "settlement").ShouldBeFalse();
        state.IsCold("settlement", "frostpeak").ShouldBeTrue("always cold on Frostpeak");
        state.IsCold("mine35", "settlement").ShouldBeTrue("cold mine floors");
        state.IsCold("mine5", "settlement").ShouldBeFalse();

        Season(TownSim.Season.Summer, Weather.Snow);
        state.IsCold("settlement", "settlement").ShouldBeTrue("snow falls");
        state.IsCold("barn", "settlement").ShouldBeTrue("the barn is as the settlement");
        state.IsCold("settlement", "dunes").ShouldBeFalse("warm south");
        state.IsCold("settlement", "volcano").ShouldBeFalse();

        Season(TownSim.Season.Winter, Weather.Sunny);

        foreach (string cold in new[] { "settlement", "forest", "river", "coast", "highlands", "hollow", "marsh", "frostpeak", "headland" })
        {
            state.IsCold("settlement", cold).ShouldBeTrue(cold);
        }

        foreach (string warm in new[] { "dunes", "isle", "volcano", "corsair", "mangrove", "cinder", "skyholm" })
        {
            state.IsCold("settlement", warm).ShouldBeFalse(warm);
        }

        foreach (string interior in new[] { "home", "tavern_room", "greenhouse", "coop", "barn", "house_rowan" })
        {
            state.IsCold(interior, "dunes").ShouldBeTrue(interior + " matches the settlement outside");
        }

        state.IsCold("arena", "dunes").ShouldBeTrue("the arena is as the forest");
        state.IsCold("seacave", "dunes").ShouldBeTrue("the sea cave is as the headland");
        state.IsCold("reef", "settlement").ShouldBeFalse();
        state.IsCold("barrow2", "settlement").ShouldBeFalse();
        state.IsCold("mine5", "settlement").ShouldBeFalse("a mine keeps its own air");
    }

    /// <summary>The host puts a player in the cold attire in winter and back in the warm one in spring, with nobody asking.</summary>
    [Test]
    public void ThePlayerIsDressedForTheSeason()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.State.World.Day = 1;
        game.Run(0.2f);

        player.Worn.ShouldBe(AttireKind.Warm);

        game.State.World.Day = 85;
        game.Run(0.2f);
        player.Worn.ShouldBe(AttireKind.Cold);
        player.Appearance.ShouldBe(player.Attires.Cold);

        game.State.World.Day = 29;
        game.Run(0.2f);
        player.Worn.ShouldBe(AttireKind.Warm);
    }

    /// <summary>The combat attire goes on and off by choice out of a fight, the helmet comes on only in a fight unless it is always worn, and the choice is kept through a fight.</summary>
    [Test]
    public void TheCombatAttireIsChosenOutOfAFight()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.Run(0.2f);
        player.CombatKnown = true;

        game.Send(player, CommandKind.Arm);
        game.Run(0.2f);
        player.Worn.ShouldBe(AttireKind.Combat);
        player.HelmetOn.ShouldBeFalse("auto: only in a fight");
        player.Appearance.Helmet.ShouldBe(0);

        player.Attires = player.Attires with { Mode = HelmetMode.Always };
        game.Run(0.2f);
        player.HelmetOn.ShouldBeTrue();
        player.Appearance.Helmet.ShouldBeGreaterThan(0);

        game.Send(player, CommandKind.Arm);
        game.Run(0.2f);
        player.Worn.ShouldBe(AttireKind.Warm);
        player.Armed.ShouldBeFalse();
    }

    /// <summary>An awake enemy nearby puts a player in the combat attire for good until it is gone for a while, refuses to take it off, and returns them to what they had chosen.</summary>
    [Test]
    public void AFightLocksTheCombatAttireOn()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, here, 8);
        game.Stand(player, here);
        game.Run(0.2f);
        player.Worn.ShouldBe(AttireKind.Warm);

        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(here.X + 3, here.Y));
        EnemyState enemy = game.State.Enemies[^1];
        enemy.Dozing = 0;
        game.Run(0.2f);

        player.Fighting.ShouldBeTrue();
        player.Worn.ShouldBe(AttireKind.Combat);
        player.HelmetOn.ShouldBeTrue("auto: on in a fight");

        game.Send(player, CommandKind.Arm);
        player.Armed.ShouldBeFalse("refused in a fight");
        game.Messages.ShouldContain("Not in a fight.");
        player.Worn.ShouldBe(AttireKind.Combat);

        game.State.Enemies.Remove(enemy);
        game.Run(1);
        player.Worn.ShouldBe(AttireKind.Combat, "the fight lingers a few seconds");
        game.Run(8);
        player.Fighting.ShouldBeFalse();
        player.Worn.ShouldBe(AttireKind.Warm, "back to what was chosen");
        player.HelmetOn.ShouldBeFalse();
    }

    /// <summary>A villager wears the combat attire where there is fighting and the warm or cold one by the place otherwise.</summary>
    [Test]
    public void VillagersWearTheAttireOfTheMoment()
    {
        TestGame game = new();
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        game.State.World.Day = 1;
        game.State.Attire(rowan).ShouldBe(AttireKind.Warm);

        game.State.World.Day = 85;
        game.State.Attire(rowan).ShouldBe(AttireKind.Cold);

        rowan.Map = "arena";
        game.State.Attire(rowan).ShouldBe(AttireKind.Combat);
        rowan.Map = "overworld";
        rowan.X = here.X + 0.5f;
        rowan.Y = here.Y + 0.5f;
        game.Clear(game.Farm, here, 6);
        game.State.Attire(rowan).ShouldBe(AttireKind.Cold);

        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(here.X + 2, here.Y));
        game.State.Enemies[^1].Dozing = 0;
        EnemyState near = game.State.Enemies[^1];
        game.State.Attire(rowan).ShouldBe(AttireKind.Combat, $"{near.Map} {near.X} {near.Y} {near.Health} {near.Dozing} vs {rowan.Map} {rowan.X} {rowan.Y}");
    }

    /// <summary>A change that asks for the wrong thing in an attire is brought to what the attire offers, and a helmet outside the combat attire is dropped.</summary>
    [Test]
    public void ACustomizeIsKeptToTheConcepts()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Attires asked = Attires.Dressed(Appearances.Plain);
        int armour = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Plate armor");
        asked = asked with { Warm = asked.Warm with { Outfit = armour, OutfitChoices = Choices.Usual, Helmet = 3, HelmetChoices = Choices.Usual }, Cold = asked.Cold with { Hair = 2, Helmet = 2 } };

        player.ColdKnown = true;
        game.Send(player, CommandKind.Customize, text: asked.Code);

        Appearances.Valid(player.Attires).ShouldBeTrue();
        player.Attires.Warm.Helmet.ShouldBe(0);
        player.Attires.Cold.Helmet.ShouldBe(0);
        Wardrobe.Outfits[player.Attires.Warm.Outfit].Concepts.HasFlag(AttireConcepts.Warm).ShouldBeTrue();
    }

    /// <summary>A joiner who brings attires that break the rules of their concepts, or text that is not attires at all, is dressed with ones that do not.</summary>
    [Test]
    public void AJoinerIsDressedWithWhatTheWardrobeAllows()
    {
        TestGame game = new(7, "Ada");
        Attires dressed = Attires.Dressed(Appearances.Plain);
        Attires broken = dressed with { Warm = dressed.Warm with { Outfit = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Plate armor"), OutfitChoices = Choices.Usual, Helmet = 4, HelmetChoices = Choices.Usual }, Combat = dressed.Combat with { Child = true } };

        PlayerState joined = game.Simulation.Join("Bo", "bo-key", broken);

        Appearances.Valid(joined.Attires).ShouldBeTrue(joined.Attires.Code);
        joined.Attires.Warm.Child.ShouldBeFalse();
        joined.Attires.Warm.Helmet.ShouldBe(0);

        services.Json.Read<PlayerState>("{\"Id\":\"x\",\"Attires\":\"1|2|3|4\"}").Attires.ShouldBe(Attires.Dressed(new Appearance()));
    }

    /// <summary>The cold and combat attires are not the player's to change until the weather has called for the one and a fight for the other, and the combat attire cannot be put on before that fight.</summary>
    [Test]
    public void AnAttireIsKnownOnceItHasBeenWorn()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        player.ColdKnown.ShouldBeFalse();
        player.CombatKnown.ShouldBeFalse();
        player.Known.ShouldBe([AttireKind.Warm]);

        Attires before = player.Attires;
        Attires asked = before with { Cold = before.Cold with { Hair = 2 }, Combat = before.Combat with { Hair = 3 }, Mode = HelmetMode.Always };
        game.Send(player, CommandKind.Customize, text: asked.Code);
        player.Attires.Cold.ShouldBe(before.Cold, "the cold attire is not changed before it is known");
        player.Attires.Combat.ShouldBe(before.Combat);
        player.Attires.Mode.ShouldBe(before.Mode);

        game.Send(player, CommandKind.Arm);
        game.Run(0.2f);
        player.Armed.ShouldBeFalse("there has been no fight");
        player.CombatKnown.ShouldBeFalse();
        player.Worn.ShouldBe(AttireKind.Warm);

        game.Clear(game.Farm, here, 8);
        game.Stand(player, here);
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(here.X + 3, here.Y));
        game.State.Enemies[^1].Dozing = 0;
        game.Run(0.2f);
        player.CombatKnown.ShouldBeTrue();
        player.ColdKnown.ShouldBeFalse();
        player.Known.ShouldBe([AttireKind.Warm, AttireKind.Combat]);
    }

    /// <summary>An attire is first worn with the hair, any hairstyle there is, and the first colour of the outfit as the warm one has them by then, and keeps what is chosen for it from then on.</summary>
    [Test]
    public void AnAttireStartsWithTheHairAndColorOfTheWarmOne()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.State.World.Day = 1;
        int hair = Wardrobe.Hairs.ToList().FindIndex(style => style.Name == "Long wavy");
        player.Attires = player.Attires.With(AttireKind.Warm, player.Attires.Warm with { Hair = hair, HairChoices = Choices.Usual, HairAccent = 7, OutfitColor = 9 });

        foreach ((AttireKind kind, int day) in new[] { (AttireKind.Cold, 85), (AttireKind.Combat, 1) })
        {
            game.State.World.Day = day;

            if (kind == AttireKind.Combat)
            {
                game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(here.X + 3, here.Y));
                game.State.Enemies[^1].Dozing = 0;
            }

            game.Run(0.2f);
            Appearance worn = player.Attires.Of(kind);
            (worn.Hair, worn.HairChoices, worn.HairAccent).ShouldBe((hair, player.Attires.Warm.HairChoices, 7), kind.ToString());
            worn.OutfitColor.ShouldBe(9, kind.ToString());
        }

        player.Attires = player.Attires.With(AttireKind.Cold, player.Attires.Cold with { Hair = 1 });
        game.State.Enemies.Clear();
        game.State.World.Day = 85;
        game.Run(10);
        player.Worn.ShouldBe(AttireKind.Cold);
        player.Attires.Cold.Hair.ShouldBe(1);
    }

    /// <summary>The default cold and combat attires take the first colour of the warm one, so that a new character is the same person in all three, unless that colour is one the default outfit already has for its other parts.</summary>
    [Test]
    public void TheDefaultAttiresKeepTheColorOfTheWarmOne()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Attires made = Attires.Dressed(Appearances.Starting with { Body = body });

            made.Warm.Outfitting.Name.ShouldBe("Farmhand");
            made.Cold.Outfitting.Name.ShouldBe("Winter parka");
            made.Combat.Outfitting.Name.ShouldBe("Chain mail");
            (made.Cold.OutfitColor, made.Combat.OutfitColor).ShouldBe((made.Warm.OutfitColor, made.Warm.OutfitColor));
            (made.Cold.OutfitChoices, made.Combat.OutfitChoices).ShouldBe((made.Cold.Outfitting.Repaired(Choices.Usual, AttireConcepts.Cold), made.Combat.Outfitting.Repaired(Choices.Usual, AttireConcepts.Combat)), "plainly worn");
            (made.Cold.Hair, made.Combat.Hair).ShouldBe((made.Warm.Hair, made.Warm.Hair));
        }

        OutfitInfo parka = Wardrobe.Outfits.Single(outfit => outfit.Name == "Winter parka");
        Attires furred = Attires.Dressed(Appearances.Starting with { OutfitColor = parka.Colors[1] });

        furred.Cold.OutfitColor.ShouldBe(parka.Colors[0], "a parka of the colour of its own fur would lose it");
        (furred.Cold.OutfitColor2, furred.Cold.OutfitColor3).ShouldBe((parka.Colors[1], parka.Colors[2]));
    }

    /// <summary>A joiner's cold and combat attires are the defaults whatever they send, since they have not been worn.</summary>
    [Test]
    public void AJoinerStartsWithDefaultColdAndCombatAttires()
    {
        TestGame game = new(7, "Ada");
        Attires dressed = Attires.Dressed(Appearances.Plain);
        Attires sent = dressed with { Combat = dressed.Combat with { Hair = 3 }, Mode = HelmetMode.Always };
        PlayerState joined = game.Simulation.Join("Bo", "bo-key", sent);
        joined.Attires.Combat.ShouldBe(dressed.WithDefaults(AttireKind.Cold).WithDefaults(AttireKind.Combat).Combat);
        joined.Attires.Mode.ShouldBe(HelmetMode.Auto);
        joined.Known.ShouldBe([AttireKind.Warm]);
    }
}
