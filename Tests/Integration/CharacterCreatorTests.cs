namespace Markwardt.TownSim;

/// <summary>Smoke tests of the character creator, the controls it shares with the wardrobe page, and the way they are reached.</summary>
internal sealed class CharacterCreatorTests(Node testScene) : TestClass(testScene)
{
    private readonly Appearance start = new() { Body = BodyType.Masculine, Skin = 2, Hair = 3, HairColor = 2, Eyes = 1, Beard = 0, Outfit = 0, OutfitColor = 5, OutfitColor2 = 13, OutfitColor3 = 20 };
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Forgets what an earlier test locked.</summary>
    [Setup]
    public void Forget()
        => screens.Preferences.Save(new Settings());

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>The creator has every control, a preview and the buttons that finish it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorHasEveryControl()
    {
        CharacterCreator creator = await Open();

        foreach (string word in (string[])["Name", "Body", "Hair", "Hairstyle", "Parting", "Accessory", "Outfit", "Bottoms", "Shoes", "Neck", "Trousers", "Boots"])
        {
            creator.Words().ShouldContain(word);
        }

        foreach (string button in (string[])["Body", "Attire", "Hair", "Outfit", "Randomize", "Done", "Back"])
        {
            creator.Buttons(button).ShouldHaveSingleItem();
        }

        foreach (string button in (string[])["Turn", "Idle", "Walk", "Hoe", "Wave", "Swim"])
        {
            creator.Buttons(button).ShouldBeEmpty();
        }

        creator.Editor.Look.ShouldBe(start);
        creator.Editor.Preview.Look.ShouldBe(start);
        creator.Words().ShouldContain(Titled(Wardrobe.Hairs[3].Name));
        await Close(creator);
    }

    /// <summary>The character is named where they are made, and the arrows walk out of the name's box.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorAsksForAName()
    {
        List<Newcomer> made = [];
        CharacterCreator creator = new(screens, "Bo", start) { Done = made.Add };
        TestScene.AddChild(creator);
        await TestScene.Frames(2);
        LineEdit name = creator.All<LineEdit>().ShouldHaveSingleItem();
        name.Text.ShouldBe("Bo");
        name.MaxLength.ShouldBe(16);

        name.GrabFocus();
        name.Edit();
        creator.Editor._Input(new InputEventKey { Keycode = Key.Down, Pressed = true });
        creator.GetViewport().GuiGetFocusOwner().ShouldBeAssignableTo<BaseButton>();

        name.Text = "  Wren ";
        creator.Press("Done");
        name.Text = "   ";
        creator.Press("Done");

        made.Select(one => one.Name).ShouldBe(["Wren", "Bo"], "a name left empty keeps the one offered");
        made[0].Look.ShouldBe(start);
        await Close(creator);
    }

    /// <summary>Every choice and every swatch changes the part of the look it is for, and nothing else.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryControlChangesTheLook()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;

        (string Id, Func<Appearance, int> Get, int[] Allowed)[] choices =
        [
            ("Body", look => (int)look.Body, [.. Enumerable.Range(0, Wardrobe.Bodies.Count)]),
            ("Hairstyle", look => look.Hair, [.. Enumerable.Range(0, Wardrobe.Hairs.Count).Where(index => Wardrobe.Hairs[index].Matches(Presentation.Masculine, AttireConcepts.Warm))]),
            ("Beard", look => look.Beard, [.. Enumerable.Range(0, Wardrobe.Beards.Count)]),
            ("Outfit", look => look.Outfit, [.. Enumerable.Range(0, Wardrobe.Outfits.Count).Where(index => Wardrobe.Outfits[index].Matches(Presentation.Masculine, AttireConcepts.Warm))]),
        ];

        foreach ((string id, Func<Appearance, int> get, int[] allowed) in choices)
        {
            Appearance before = editor.Look;
            int at = Array.IndexOf(allowed, get(before));
            int next = allowed[(at + 1) % allowed.Length];
            int previous = allowed[(at + allowed.Length - 1) % allowed.Length];
            Press(editor, id + "_Next");
            get(editor.Look).ShouldBe(next, id);
            editor.Look.ShouldNotBe(before);
            Press(editor, id + "_Previous");
            editor.Look.ShouldBe(before, id);
            Press(editor, id + "_Previous");
            get(editor.Look).ShouldBe(previous, id);
            Press(editor, id + "_Next");
            editor.Look.ShouldBe(before, id);
        }

        (string Id, Func<Appearance, int> Get, int Count)[] swatches =
        [
            ("Skin", look => look.Skin, Wardrobe.SkinTones.Count),
            ("Hair_color", look => look.HairColor, Wardrobe.HairColors.Count),
            ("Eyes", look => look.Eyes, Wardrobe.EyeColors.Count),
            ("Hair_Accent", look => look.HairAccent, Wardrobe.ClothColors.Count),
            ("Outfit_Color_1", look => look.OutfitColor, Wardrobe.ClothColors.Count),
            ("Outfit_Color_2", look => look.OutfitColor2, Wardrobe.ClothColors.Count),
            ("Outfit_Color_3", look => look.OutfitColor3, Wardrobe.ClothColors.Count),
        ];

        // Every color is offered once the body no longer limits them.
        Press(editor, "MatchBody");

        foreach ((string id, Func<Appearance, int> get, int count) in swatches)
        {
            for (int index = 0; index < count; index++)
            {
                Press(editor, $"{id}_{index}");
                get(editor.Look).ShouldBe(index, id);
            }
        }

        editor.Look.Child.ShouldBeFalse();
        Appearances.Valid(editor.Look).ShouldBeTrue();
        await Close(creator);
    }

    /// <summary>The axis and colour rows follow what is chosen: a choice with no axes shows none, the accent row shows only for a hairdo with something to colour and is named for it, and the outfit's colours are named for its parts, as many as it has.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RowsFollowTheChoice()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;

        Visible(editor, "Hair_Parting").ShouldBeFalse("the hair tab is not shown yet");
        Press(editor, "Tab_Hair");
        Visible(editor, "Hair_Parting").ShouldBeTrue();
        Visible(editor, "Hair_Accessory").ShouldBeTrue();
        Visible(editor, "Hairstyle_Accent_Open").ShouldBeFalse();

        editor.Update(editor.Look with { Hair = 0, HairChoices = Choices.Usual });
        editor.FindChild("Hair_Parting", true, false).ShouldBeNull("a row with no axis is not named for one");
        editor.FindChild("Hair_Accessory", true, false).ShouldBeNull();
        editor.All<Control>().Where(control => control.Name.ToString().StartsWith("Hair_Axis_")).ShouldAllBe(row => !row.IsVisibleInTree());

        int ponytail = Wardrobe.Hairs.ToList().FindIndex(style => style.Name == "Ponytail");
        editor.Update(editor.Look with { Hair = ponytail, HairChoices = Choices.Usual });
        Visible(editor, "Hairstyle_Accent_Open").ShouldBeTrue();
        Press(editor, "Hairstyle_Accent_Open");
        Visible(editor, "Hair_Accent_Choices").ShouldBeTrue();
        Tip(editor, "Hairstyle_Accent_Open").ShouldBe(editor.Look.Hairdo.Accent);

        Press(editor, "Tab_Outfit");
        int summer = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Concepts.HasFlag(AttireConcepts.Warm) && outfit.Parts.Count == 2);
        editor.Update(editor.Look.Dressed(summer));
        Visible(editor, "Outfit_Color_1_Open").ShouldBeTrue();
        Visible(editor, "Outfit_Color_2_Open").ShouldBeTrue();
        Visible(editor, "Outfit_Color_3_Open").ShouldBeFalse();
        Press(editor, "Outfit_Color_2_Open");
        Tip(editor, "Outfit_Color_2_Open").ShouldBe(Wardrobe.Outfits[summer].Parts[1]);
        await Close(creator);
    }

    /// <summary>The outfit and the hairstyle each show one picker for every axis they have, named for it, that goes through the options of the axis, and nothing for an axis they do not have.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryAxisHasAPicker()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Outfit");

        foreach (VariantAxis axis in Wardrobe.Outfits[0].Axes)
        {
            Visible(editor, "Outfit_" + axis.Name).ShouldBeTrue();
            List<string> seen = [];

            do
            {
                seen.Add(Shown(editor, "Outfit_" + axis.Name));
                Press(editor, $"Outfit_{axis.Name}_Next");
            }
            while (Shown(editor, "Outfit_" + axis.Name) != seen[0] && seen.Count <= axis.Options.Count);

            seen.Distinct().Count().ShouldBeGreaterThan(1, axis.Name);
            seen.ShouldAllBe(name => axis.Options.Any(option => Titled(option.Name) == name));
            seen.Count.ShouldBeLessThanOrEqualTo(axis.Options.Count, "stepping all the way round comes back");
        }

        editor.FindChild("Outfit_Legwear", true, false).ShouldBeNull();
        int hosed = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Concepts.HasFlag(AttireConcepts.Warm) && outfit.Axes.Any(axis => axis.Name == "Legwear"));
        editor.Update(editor.Look.Dressed(hosed));
        Visible(editor, "Outfit_Legwear").ShouldBeTrue();
        int bare = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Concepts.HasFlag(AttireConcepts.Warm) && outfit.Axes.All(axis => axis.Name != "Design"));
        editor.Update(editor.Look.Dressed(bare));
        editor.FindChild("Outfit_Design", true, false).ShouldBeNull("an outfit with no design axis has no picker for one");
        await Close(creator);
    }

    /// <summary>Stepping an axis changes it and no other, and the usual option of an axis is shown first.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AnOptionChangesOnlyItsAxis()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Outfit");
        Shown(editor, "Outfit_Bottoms").ShouldBe(Titled(Wardrobe.Outfits[0].Axes[0].Options[0].Name));

        Step(editor, "Outfit_Shoes", 2);
        editor.Look.OutfitChoices.ShouldBe(new Choices("03"), "the tall boots in between are not worn in the warm attire");
        Step(editor, "Outfit_Bottoms", 2);
        editor.Look.OutfitChoices.ShouldBe(new Choices("23"));
        Shown(editor, "Outfit_Bottoms").ShouldBe(Titled(Wardrobe.Outfits[0].Axes[0].Options[2].Name));
        editor.Preview.Look.ShouldBe(editor.Look);
        editor.Look.Clothes.Bottom.ShouldBe(1);
        editor.Look.Clothes.Shoes.ShouldBe(2);

        // A masculine body is offered nothing to wear in the hair while matching.
        Press(editor, "MatchBody");
        Press(editor, "Tab_Hair");
        Step(editor, "Hair_Parting", 1);
        Step(editor, "Hair_Accessory", 1);
        editor.Look.HairChoices.ShouldBe(new Choices("11"));
        editor.Look.OutfitChoices.ShouldBe(new Choices("23"));
        editor.Look.Hairdo.Mirrored.ShouldBeTrue();
        await Close(creator);
    }

    /// <summary>An option that does not go with what is worn is skipped when stepping, and is reached again when the other choice is changed.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OptionsThatDoNotGoTogetherAreSkipped()
    {
        AppearanceEditor editor = await OpenEditor();
        Press(editor, "Attire_Cold");
        Press(editor, "Tab_Outfit");
        int hoodie = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Hoodie");
        editor.Update(editor.Look.Dressed(hoodie));

        Step(editor, "Outfit_Shoes", 1);
        editor.Look.OutfitChoices[1].ShouldBe(1);
        Step(editor, "Outfit_Shoes", 1);
        editor.Look.OutfitChoices[1].ShouldNotBe(2, "tall boots do not go with wide trousers");
        editor.Look.OutfitChoices[1].ShouldNotBe(1);

        Step(editor, "Outfit_Shoes", 8);
        editor.Look.OutfitChoices[1].ShouldNotBe(2);

        editor.Update(editor.Look with { OutfitChoices = editor.Look.OutfitChoices.With(1, 0) });
        bool reached = false;

        for (int turn = 0; turn < 8 && !reached; turn++)
        {
            Step(editor, "Outfit_Bottoms", 1);

            for (int shoes = 0; shoes < 8 && !reached; shoes++)
            {
                Step(editor, "Outfit_Shoes", 1);
                reached = editor.Look.OutfitChoices[1] == 2;
            }
        }

        reached.ShouldBeTrue("other trousers go with tall boots");

        for (int step = 0; step < 6; step++)
        {
            Step(editor, "Outfit_Bottoms", 1);
            editor.Look.OutfitChoices[0].ShouldNotBe(0, "what does not go with tall boots is skipped");
        }

        await Close(editor);
    }

    /// <summary>Whatever is worn, the creator keeps its size inside the game's window, however many axes the outfit or hairstyle has.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorKeepsItsSizeForEveryOutfitAndHairstyle()
    {
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(3);
        PanelContainer panel = creator.All<PanelContainer>().First();
        Vector2 size = panel.GetCombinedMinimumSize();

        for (int tab = 0; tab < 3; tab++)
        {
            creator.Editor.Go(tab);
            await TestScene.Frames(1);

            for (int index = 0; index < Math.Max(Wardrobe.Outfits.Count, Wardrobe.Hairs.Count); index++)
            {
                creator.Editor.Update((creator.Editor.Look with { Hair = index % Wardrobe.Hairs.Count, HairChoices = Choices.Usual }).Dressed(index % Wardrobe.Outfits.Count));
                await TestScene.Frames(1);
                panel.GetCombinedMinimumSize().ShouldBe(size, $"tab {tab}, outfit {index % Wardrobe.Outfits.Count}, hair {index % Wardrobe.Hairs.Count}");
                new Rect2(0, 0, 480, 270).Encloses(panel.GetGlobalRect()).ShouldBeTrue(panel.GetGlobalRect().ToString());
            }
        }

        window.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The words beside a choice name what is chosen, and the preview follows the look.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ChoicesAreNamedAndShown()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;

        Press(editor, "Hairstyle_Next");
        Press(editor, "Outfit_Previous");
        Press(editor, "Outfit_Previous");

        int[] warm = [.. Enumerable.Range(0, Wardrobe.Outfits.Count).Where(index => Wardrobe.Outfits[index].Matches(Presentation.Masculine, AttireConcepts.Warm))];
        OutfitInfo second = Wardrobe.Outfits[warm[(Array.IndexOf(warm, start.Outfit) + warm.Length - 2) % warm.Length]];

        creator.Words().ShouldContain(Titled(Wardrobe.Hairs[editor.Look.Hair].Name));
        creator.Words().ShouldContain(Titled(second.Name));
        Tip(editor, "Outfit_Color_1_Open").ShouldBe(second.Parts[0]);
        editor.Preview.Look.ShouldBe(editor.Look);
        await Close(creator);
    }

    /// <summary>The three attires are chosen between at the top, each with only the outfits and hairstyles that suit it, shared things change in all of them, and only the combat attire has a helmet and its mode.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheAttiresAreEditedOneAtATime()
    {
        AppearanceEditor editor = await OpenEditor();

        editor.Kind.ShouldBe(AttireKind.Warm);
        Visible(editor, "Tab_Helmet").ShouldBeFalse("only the combat attire has a helmet");
        Press(editor, "Skin_7");
        new[] { editor.Attires.Warm, editor.Attires.Cold, editor.Attires.Combat }.ShouldAllBe(look => look.Skin == 7);

        Attires before = editor.Attires;
        Press(editor, "Attire_Cold");
        editor.Kind.ShouldBe(AttireKind.Cold);
        Wardrobe.Outfits[editor.Look.Outfit].Concepts.HasFlag(AttireConcepts.Cold).ShouldBeTrue();
        Press(editor, "Outfit_Next");
        Wardrobe.Outfits[editor.Look.Outfit].Concepts.HasFlag(AttireConcepts.Cold).ShouldBeTrue("the cold attire is only offered cold outfits");
        editor.Attires.Warm.ShouldBe(before.Warm, "the warm attire is left alone");
        editor.Attires.Combat.ShouldBe(before.Combat);

        Press(editor, "Attire_Combat");
        editor.Kind.ShouldBe(AttireKind.Combat);
        Visible(editor, "Tab_Helmet").ShouldBeTrue();
        Wardrobe.Outfits[editor.Look.Outfit].Concepts.HasFlag(AttireConcepts.Combat).ShouldBeTrue();
        Press(editor, "Tab_Helmet");
        int helmet = editor.Look.Helmet;
        Press(editor, "Helmet_Next");
        editor.Look.Helmet.ShouldNotBe(helmet);
        editor.Attires.Mode.ShouldBe(HelmetMode.Auto);
        Press(editor, "Helmet_Mode_Next");
        editor.Attires.Mode.ShouldBe(HelmetMode.Always);
        editor.Attires.Warm.Helmet.ShouldBe(0);
        editor.Attires.Cold.Helmet.ShouldBe(0);
        Appearances.Valid(editor.Attires).ShouldBeTrue();
        await Close(editor);
    }

    /// <summary>A new character is made in the warm attire alone: the cold and combat attires have no button, and randomizing changes nothing of them but what is shared.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANewCharacterSeesOnlyTheWarmAttire()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.FindChild("Attire_Cold", true, false).ShouldBeNull();
        editor.FindChild("Attire_Combat", true, false).ShouldBeNull();
        editor.FindChild("Attire_Warm", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull().Text.ShouldBe("Attire", "an only attire is not named");
        Words(editor, "AllAttires").ShouldBeEmpty();
        Visible(editor, "Tab_Helmet").ShouldBeFalse();

        Attires before = editor.Attires;
        editor.Randomize();
        editor.Attires.Cold.Outfit.ShouldBe(before.Cold.Outfit);
        editor.Attires.Combat.Helmet.ShouldBe(before.Combat.Helmet);
        editor.Attires.Combat.Outfit.ShouldBe(before.Combat.Outfit);
        await Close(creator);
    }

    /// <summary>Stepping through every outfit keeps the colours chosen, even past an outfit with fewer parts, and starts each in its usual way of wearing, as far as the attire offers it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task SwitchingOutfitsKeepsTheColors()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Step(editor, "Outfit_Bottoms", 1);
        Press(editor, "Outfit_Color_1_7");
        Press(editor, "Outfit_Color_2_3");
        Press(editor, "Outfit_Color_3_9");

        for (int step = 0; step < Wardrobe.Outfits.Count(outfit => outfit.Matches(Presentation.Masculine, AttireConcepts.Warm)); step++)
        {
            Press(editor, "Outfit_Next");
            (editor.Look.OutfitColor, editor.Look.OutfitColor2, editor.Look.OutfitColor3).ShouldBe((7, 3, 9), Wardrobe.Outfits[editor.Look.Outfit].Name);
            editor.Look.OutfitChoices.ShouldBe(Wardrobe.Outfits[editor.Look.Outfit].Repaired(Choices.Usual, AttireConcepts.Warm), "the usual way of wearing it that the attire offers");
        }

        editor.Look.Outfit.ShouldBe(start.Outfit);
        await Close(creator);
    }

    /// <summary>Done hands back the look chosen, as the code the host will read.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task DoneReturnsTheChosenLook()
    {
        List<Appearance> done = [];
        CharacterCreator creator = await Open(done.Add);

        Press(creator.Editor, "Skin_7");
        Press(creator.Editor, "Outfit_Next");
        creator.Press("Done");

        Appearance made = done.ShouldHaveSingleItem();
        made.Skin.ShouldBe(7);
        made.Outfit.ShouldBe(1);
        (made.OutfitColor, made.OutfitColor2, made.OutfitColor3).ShouldBe((start.OutfitColor, start.OutfitColor2, start.OutfitColor3), "changing the outfit keeps the colours");
        Appearance.Parse(made.Code).ShouldBe(made);
        await Close(creator);
    }

    /// <summary>Matching the body is on to begin with and the body unlocked: randomizing draws either body and only what suits the one drawn.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RandomizeKeepsToTheBody()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.MatchesBody.ShouldBeTrue();
        editor.Locked.ShouldBe(AppearancePart.None);
        HashSet<BodyType> bodies = [];

        for (int press = 0; press < 40; press++)
        {
            creator.Press("Randomize");
            bodies.Add(editor.Look.Body);
            editor.Attires.ShouldBe(editor.Attires.Matched());
        }

        bodies.Count.ShouldBe(2);
        await Close(creator);
    }

    /// <summary>A locked body keeps its type alone; with matching off, randomizing draws what is for either body, and so do the pickers and colors.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MatchingOffOffersEverything()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Visible(editor, "Hair_color_11").ShouldBeFalse();
        Press(editor, "Hair_color_Open");
        Visible(editor, "Hair_color_15").ShouldBeFalse("not for a masculine body");
        Press(editor, "MatchBody");
        editor.MatchesBody.ShouldBeFalse();
        editor.Look.ShouldBe(start, "offering more changes nothing");
        Visible(editor, "Hair_color_15").ShouldBeTrue();

        int sundress = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Sundress");

        for (int press = 0; press < Wardrobe.Outfits.Count && editor.Look.Outfit != sundress; press++)
        {
            Press(editor, "Outfit_Next");
        }

        editor.Look.Outfit.ShouldBe(sundress, "a masculine body may wear it, and keeps it");

        Press(editor, "Body_Lock");
        bool unsuited = false;

        for (int press = 0; press < 30; press++)
        {
            creator.Press("Randomize");
            editor.Look.Body.ShouldBe(BodyType.Masculine);
            unsuited |= editor.Attires != editor.Attires.Matched();
        }

        unsuited.ShouldBeTrue();
        await Close(creator);
    }

    /// <summary>Changing the body, or turning matching on, changes what does not suit it, and going straight back puts it as it was.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WhatDoesNotSuitTheBodyIsChanged()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        List<bool> told = [];
        editor.Matching = told.Add;
        Press(editor, "Body_Next");
        editor.Update(editor.Look.Dressed(Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Sundress")) with { Hair = Wardrobe.Hairs.ToList().FindIndex(hair => hair.Name == "Bob"), HairChoices = Choices.Usual, HairColor = 15 });
        Attires feminine = editor.Attires;
        Visible(editor, "Beard_Next").ShouldBeTrue();
        ((Button)editor.FindChild("Beard_Next", true, false)!).Disabled.ShouldBeTrue("a feminine body is offered no facial hair");

        Press(editor, "Body_Next");
        editor.Look.Body.ShouldBe(BodyType.Masculine);
        editor.Attires.ShouldBe(editor.Attires.Matched());
        editor.Look.HairColor.ShouldNotBe(15);
        Press(editor, "Body_Next");
        editor.Attires.ShouldBe(feminine, "going straight back loses nothing");

        Press(editor, "MatchBody");
        Press(editor, "Body_Next");
        editor.Look.Outfit.ShouldBe(feminine.Warm.Outfit, "nothing but the body changes with matching off");
        Attires mixed = editor.Attires;
        Press(editor, "MatchBody");
        editor.Attires.ShouldBe(mixed.Matched());
        editor.Attires.ShouldNotBe(mixed);
        Press(editor, "MatchBody");
        editor.Attires.ShouldBe(mixed);
        told.ShouldBe([false, true, false]);
        await Close(creator);
    }

    /// <summary>The creator comes before a character exists to keep locks for, so each one starts with nothing locked and matching on.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorKeepsNoLocksBetweenVisits()
    {
        CharacterCreator creator = await Open();
        creator.Editor.Toggle(AppearancePart.Body);
        creator.Editor.ToggleMatch();
        await Close(creator);

        CharacterCreator again = await Open();
        again.Editor.Locked.ShouldBe(AppearancePart.None);
        again.Editor.MatchesBody.ShouldBeTrue();
        await Close(again);
    }

    /// <summary>The wardrobe starts with the locks the character has in the game and tells the host about each change.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeLocksBelongToTheCharacter()
    {
        List<PlayerCommand> sent = [];
        TestGame game = new();
        PlayerState player = game.Player;
        player.Locks = AppearancePart.Hair;
        player.AnyBody = true;
        game.Stand(player, new Cell(5, 5), "home");
        GameMenu menu = new(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();

        menu.Open(MenuPage.Wardrobe);
        menu.Refresh(game.State, player, "");
        AppearanceEditor editor = menu.All<AppearanceEditor>().ShouldHaveSingleItem();
        editor.Locked.ShouldBe(AppearancePart.Hair);

        editor.Toggle(AppearancePart.Eyes);

        PlayerCommand command = sent.ShouldHaveSingleItem();
        command.Kind.ShouldBe(CommandKind.Lock);
        command.Number.ShouldBe((int)(AppearancePart.Hair | AppearancePart.Eyes));

        editor.MatchesBody.ShouldBeFalse();
        editor.ToggleMatch();
        sent[^1].Kind.ShouldBe(CommandKind.Match);
        sent[^1].Number.ShouldBe(1);
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Randomize draws every part of the look again, never with no eyebrows or one joined across, and Back leaves without one.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RandomizeAndBack()
    {
        int left = 0;
        CharacterCreator creator = await Open();
        creator.Back = () => left++;
        Appearance first = creator.Editor.Look;
        HashSet<string> seen = [];
        List<Appearance> made = [];

        for (int press = 0; press < 40; press++)
        {
            creator.Press("Randomize");
            Appearances.Valid(creator.Editor.Look).ShouldBeTrue();
            creator.Editor.Look.Child.ShouldBeFalse();
            made.Add(creator.Editor.Look);
            seen.Add(creator.Editor.Look.Code);
        }

        seen.Count.ShouldBeGreaterThan(30);

        foreach ((string part, Func<Appearance, int> get) in Parts())
        {
            made.ShouldContain(look => get(look) != get(first), part);
        }

        creator.Press("Back");
        left.ShouldBe(1);
        await Close(creator);
    }

    /// <summary>A part that is locked is kept as it is when the rest is randomized, until it is unlocked.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task LockedPartsAreKept()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Outfit_Lock");
        Press(editor, "Skin_Lock");
        Press(editor, "Beard_Lock");
        editor.Locked.ShouldBe(AppearancePart.Outfit | AppearancePart.Skin | AppearancePart.Beard);
        Appearance kept = editor.Look;

        for (int press = 0; press < 20; press++)
        {
            creator.Press("Randomize");
            editor.Look.Outfit.ShouldBe(kept.Outfit);
            editor.Look.OutfitChoices.ShouldBe(kept.OutfitChoices);
            editor.Look.Skin.ShouldBe(kept.Skin);
            editor.Look.Beard.ShouldBe(kept.Beard);
        }

        Press(editor, "Skin_Lock");
        editor.Locked.ShouldBe(AppearancePart.Outfit | AppearancePart.Beard);
        HashSet<int> skins = [];

        for (int press = 0; press < 20; press++)
        {
            creator.Press("Randomize");
            skins.Add(editor.Look.Skin);
        }

        skins.Count.ShouldBeGreaterThan(1);
        await Close(creator);
    }

    /// <summary>The body and the two tabs of an attire show one at a time, picked by their own buttons or turned with the shoulder buttons.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheChoicesAreOnTabs()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.Showing.ShouldBe(0);
        Visible(editor, "Body_Next").ShouldBeTrue();
        Visible(editor, "Hairstyle_Next").ShouldBeFalse();
        Visible(editor, "Outfit_Next").ShouldBeFalse();
        Visible(editor, "Tab_Hair").ShouldBeFalse("an attire's tabs are under the attire");

        Press(editor, "Attire_Warm");
        editor.Showing.ShouldBe(1);
        Visible(editor, "Tab_Outfit").ShouldBeTrue();
        Visible(editor, "AllAttires").ShouldBeFalse();
        Press(editor, "Tab_Body");
        Visible(editor, "Tab_Outfit").ShouldBeFalse();

        Press(editor, "Tab_Hair");
        editor.Showing.ShouldBe(1);
        Visible(editor, "Hairstyle_Next").ShouldBeTrue();
        Visible(editor, "Body_Next").ShouldBeFalse();

        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.RightShoulder, Pressed = true });
        editor.Showing.ShouldBe(2);
        Visible(editor, "Outfit_Next").ShouldBeTrue();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.RightShoulder, Pressed = true });
        editor.Showing.ShouldBe(0);
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.LeftShoulder, Pressed = true });
        editor.Showing.ShouldBe(2);
        editor.Look.ShouldBe(start);
        await Close(creator);
    }

    /// <summary>The preview does nothing but stand and blink, going round the frames of idle.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePreviewStandsAndBlinks()
    {
        CharacterCreator creator = await Open();
        CharacterPreview preview = creator.Editor.Preview;
        CharacterPainter painter = new();
        int frames = painter.Find("idle")!.Frames;
        HashSet<int> shown = [];

        for (int step = 0; step < frames * 2; step++)
        {
            preview._Process(1.0 / painter.Find("idle")!.Fps);
            await creator.Frames(2);
            preview.Frame.ShouldBeInRange(0, frames - 1);
            shown.Add(preview.Frame);
        }

        shown.Count.ShouldBeGreaterThan(1);
        await Close(creator);
    }

    /// <summary>The preview draws each frame as the whole cell the sheet holds it in, so that the figure neither slides nor is cut off.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePreviewDrawsWholeCells()
    {
        CharacterCreator creator = await Open();
        CharacterPreview preview = creator.Editor.Preview;

        for (int step = 0; step < 6; step++)
        {
            preview._Process(0.4);
            await creator.Frames(2);
            preview.Cell.Size.ShouldBe(new Vector2(CharacterStrip.CellWidth, 32));
            (preview.Cell.Position.X % CharacterStrip.CellWidth).ShouldBe(0);
            preview.Cell.Position.X.ShouldBe(preview.Frame * CharacterStrip.CellWidth);
        }

        await Close(creator);
    }

    /// <summary>The preview keeps still until turning is turned on, then goes round front, side, back and side until it is turned off, and the buttons beside turn it by hand either way.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePreviewTurnsRound()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        CharacterPreview preview = editor.Preview;
        preview.Turning.ShouldBeFalse();
        preview.SetProcess(false);
        preview._Process(5);
        preview.Facing.ShouldBe(Direction.Down);
        Press(editor, "Rotate_Auto");
        preview.Turning.ShouldBeTrue();
        preview.Rotate(1);
        preview.Rotate(-1);
        List<Direction> faced = [preview.Facing];

        for (int turn = 0; turn < 4; turn++)
        {
            preview._Process(1.6);
            faced.Add(preview.Facing);
        }

        faced.ShouldBe([Direction.Down, Direction.Left, Direction.Up, Direction.Right, Direction.Down]);

        Press(editor, "Rotate_Auto");
        preview.Turning.ShouldBeFalse();
        preview._Process(5);
        preview.Facing.ShouldBe(Direction.Down);
        Press(editor, "Rotate_Left");
        preview.Facing.ShouldBe(Direction.Left);
        Press(editor, "Rotate_Right");
        Press(editor, "Rotate_Right");
        preview.Facing.ShouldBe(Direction.Right);
        await creator.Frames(2);
        preview.Cell.Position.Y.ShouldBe((int)Direction.Right * 32);
        Press(editor, "Rotate_Auto");
        preview.Turning.ShouldBeTrue();
        await Close(creator);
    }

    /// <summary>The number keys show the creator's tabs by their position.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task NumberKeysShowTheTabs()
    {
        CharacterCreator creator = new(screens, "Bo", start);
        TestScene.AddChild(creator);
        await TestScene.Frames(2);

        creator._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key3 });
        creator.Editor.Showing.ShouldBe(2);
        creator._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key1 });
        creator.Editor.Showing.ShouldBe(0);
        creator._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key7 });
        creator.Editor.Showing.ShouldBe(0, "there is no seventh tab");

        creator.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The creator fits the game's window on every tab, and keeps its size as they are turned.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorFitsTheWindow()
    {
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(3);

        PanelContainer panel = creator.All<PanelContainer>().First();
        Vector2 size = panel.GetCombinedMinimumSize();

        for (int tab = 0; tab < 3; tab++)
        {
            creator.Editor.Turn(1);
            await TestScene.Frames(2);
            panel.GetCombinedMinimumSize().ShouldBe(size);
            panel.GetCombinedMinimumSize().X.ShouldBeLessThanOrEqualTo(480);
            panel.GetCombinedMinimumSize().Y.ShouldBeLessThanOrEqualTo(270);
            new Rect2(0, 0, 480, 270).Encloses(panel.GetGlobalRect()).ShouldBeTrue(panel.GetGlobalRect().ToString());
        }

        window.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A color shows as a block beside a picker's entry and opens to all of them under that row when pressed, which closes the one that was open, and a color is chosen from an open one.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ColorsOpenOneAtATime()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Body");
        Visible(editor, "Skin_Open").ShouldBeTrue();
        Visible(editor, "Skin_Choices").ShouldBeFalse();
        Visible(editor, "Skin_3").ShouldBeFalse("colors are shown only for the one open");

        Press(editor, "Skin_Open");
        Visible(editor, "Skin_Choices").ShouldBeTrue();
        Visible(editor, "Skin_3").ShouldBeTrue();
        Press(editor, "Skin_3");
        editor.Look.Skin.ShouldBe(3);
        Visible(editor, "Skin_Choices").ShouldBeTrue("choosing keeps it open");

        Press(editor, "Eyes_Open");
        Visible(editor, "Eyes_Choices").ShouldBeTrue();
        Visible(editor, "Skin_Choices").ShouldBeFalse("opening another closes the first");

        Press(editor, "Eyes_Open");
        Visible(editor, "Eyes_Choices").ShouldBeFalse();
        Tip(editor, "Skin_Open").ShouldBe("Skin");
        Tip(editor, "Hair_color_Open").ShouldBe("Hair Color");
        editor.All<Control>().Where(control => control.Name.ToString().EndsWith("_Choices")).SelectMany(row => row.All<Label>()).ShouldBeEmpty("an open color has no label");
        await Close(creator);
    }

    /// <summary>Each row holds one picker, and the colors of what it shows are blocks inside it, so that no color has a row of its own.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ColorsSitInsideThePickerTheyColor()
    {
        AppearanceEditor editor = await OpenEditor();
        Press(editor, "Attire_Combat");

        foreach ((string row, string[] blocks) in (ReadOnlySpan<(string, string[])>)[("Body", ["Skin_Open", "Eyes_Open", "Hair_color_Open"]), ("Beard", []), ("Hairstyle", ["Hairstyle_Accent_Open"]), ("Outfit", ["Outfit_Color_1_Open", "Outfit_Color_2_Open", "Outfit_Color_3_Open"])])
        {
            Node entry = editor.FindChild(row, true, false)!.FindChild("Entry", true, false)!;
            entry.GetChildren().OfType<Button>().Select(button => button.Name.ToString()).ShouldBe(blocks, row);
        }

        editor.All<HBoxContainer>().ShouldAllBe(row => row.GetChildren().OfType<PanelContainer>().Count() <= 1);
        Press(editor, "Tab_Body");
        Press(editor, "Hair_color_Open");
        Visible(editor, "Hair_color_Choices").ShouldBeTrue();
        Opened(editor, "Hair_color_Choices").ShouldBe(Below(editor, "Body"), "the colors open under the row pressed");

        Press(editor, "Tab_Helmet");
        editor.Update(editor.Look with { Helmet = 1 });
        Visible(editor, "Helmet_Plume_Accent_Open").ShouldBeFalse();
        Step(editor, "Helmet_Plume", 1);
        Visible(editor, "Helmet_Plume_Accent_Open").ShouldBeTrue();
        Press(editor, "Helmet_Plume_Accent_Open");
        Tip(editor, "Helmet_Plume_Accent_Open").ShouldBe("Plume");
        Opened(editor, "Hair_Accent_Choices").ShouldBe(Below(editor, "Helmet_Plume"));
        Press(editor, "Helmet_Plume_Previous");
        Visible(editor, "Hair_Accent_Choices").ShouldBeFalse("colors are put away with the block that opened them");
        await Close(editor);
    }

    /// <summary>A gamepad or the keys take hold of the controls, and the mouse lets go of them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheControlsCanBeWalkedWithAPad()
    {
        List<Appearance> done = [];
        CharacterCreator creator = await Open(done.Add);
        AppearanceEditor editor = creator.Editor;
        editor.All<BaseButton>().ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.None);

        editor._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        BaseButton focused = editor.GetViewport().GuiGetFocusOwner().ShouldBeAssignableTo<BaseButton>().ShouldNotBeNull();
        editor.IsAncestorOf(focused).ShouldBeTrue();

        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.RightShoulder, Pressed = true });
        editor.GetViewport().GuiGetFocusOwner().ShouldNotBeNull();
        ((Button)editor.FindChild("Hairstyle_Next", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Hair.ShouldBe(4);

        Press(editor, "Tab_Body");
        Press(editor, "Skin_Open");
        ((Button)editor.FindChild("Skin_5", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Skin.ShouldBe(5);

        ((Button)editor.FindChild("Body_Next", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Body.ShouldBe(BodyType.Feminine);

        ((Button)editor.FindChild("Accept", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        done.ShouldHaveSingleItem().Skin.ShouldBe(5);

        editor._Input(new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left });
        editor.All<BaseButton>().ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.None);

        InputEventKey arrow = new() { Keycode = Key.Down, Pressed = true };
        editor._Input(arrow);
        editor.All<BaseButton>().ShouldContain(button => button.FocusMode == Control.FocusModeEnum.All);
        await Close(creator);
    }

    /// <summary>The wardrobe is opened from the pack, and applying sends the look for the host to check and goes back to the pack.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobePageSendsTheLook()
    {
        List<PlayerCommand> sent = [];
        TestGame game = new();
        PlayerState player = game.Player;
        game.Stand(player, new Cell(5, 5), "home");
        GameMenu menu = new(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();

        menu.Open(MenuPage.Self);
        menu.Refresh(game.State, player, "");
        menu.Buttons("Customize").ShouldHaveSingleItem();
        menu.Buttons("Change look").ShouldBeEmpty();
        menu.Press("Customize");
        menu.Refresh(game.State, player, "");

        menu.Page.ShouldBe(MenuPage.Wardrobe);
        menu.Words().ShouldContain("Body");
        AppearanceEditor editor = menu.All<AppearanceEditor>().ShouldHaveSingleItem();
        editor.Look.ShouldBe(player.Appearance);

        Press(editor, "Hairstyle_Next");
        Press(editor, "Skin_9");
        menu.Refresh(game.State, player, "");
        menu.All<AppearanceEditor>().ShouldHaveSingleItem().ShouldBeSameAs(editor);
        sent.ShouldBeEmpty();

        menu.Press("Apply");

        PlayerCommand command = sent.ShouldHaveSingleItem();
        command.Kind.ShouldBe(CommandKind.Customize);
        Attires.Parse(command.Text).ShouldBe(editor.Attires);
        editor.Look.Skin.ShouldBe(9);
        menu.Page.ShouldBe(MenuPage.Self);

        game.Send(player, CommandKind.Customize, text: command.Text);
        player.Appearance.ShouldBe(editor.Look);
        menu.Refresh(game.State, player, "");
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The wardrobe can be opened anywhere, from the pack, and Back or Apply return to the page it was opened from.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeIsEverywhere()
    {
        List<PlayerCommand> sent = [];
        TestGame game = new();
        PlayerState player = game.Player;
        GameMenu menu = new(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        game.Stand(player, new Cell(14, 34));

        menu.Open(MenuPage.Self);
        menu.Refresh(game.State, player, "");
        menu.Buttons("Customize").ShouldHaveSingleItem();

        menu.Press("Customize");
        menu.Refresh(game.State, player, "");
        menu.Page.ShouldBe(MenuPage.Wardrobe);
        menu.Press("Back");
        menu.Page.ShouldBe(MenuPage.Self);
        sent.ShouldBeEmpty();
        menu.Refresh(game.State, player, "");

        menu.Press("Customize");
        menu.Refresh(game.State, player, "");
        AppearanceEditor editor = menu.All<AppearanceEditor>().ShouldHaveSingleItem();
        menu.Turn(1);
        editor.Showing.ShouldBe(1, "the shoulder buttons turn the wardrobe's tabs, not the menu's pages");
        menu.Page.ShouldBe(MenuPage.Wardrobe);
        Press(editor, "Hairstyle_Next");
        menu.Press("Apply");
        sent.ShouldHaveSingleItem().Kind.ShouldBe(CommandKind.Customize);
        menu.Page.ShouldBe(MenuPage.Self);
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The wardrobe page is wide, fits the window, and the pack is narrow again after it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeFitsTheWindow()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        GameMenu menu = new(screens, _ => { }) { IsHost = true };
        window.AddChild(menu);
        await TestScene.Frames();

        menu.Open(MenuPage.Wardrobe);
        menu.Refresh(game.State, player, "");
        await TestScene.Frames(3);

        PanelContainer panel = menu.All<PanelContainer>().First();
        new Rect2(0, 0, 480, 270).Encloses(panel.GetGlobalRect()).ShouldBeTrue(panel.GetGlobalRect().ToString());
        panel.GetCombinedMinimumSize().Y.ShouldBeLessThanOrEqualTo(262);

        window.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A dyed outfit shows in the preview as it does in the world, and a plain one does not change it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePreviewTakesTheOutfitDye()
    {
        AppearanceEditor editor = new(screens, start, "Apply", () => { }) { Dye = "40a0ff" };
        TestScene.AddChild(editor);
        await TestScene.Frames(2);

        editor.Preview.Dye.ShouldBe("40a0ff");
        screens.Characters.Strip(start, "idle", out CharacterStrip plain);
        screens.Characters.Strip(start, "idle", out CharacterStrip dyed, "40a0ff");
        dyed.Pixels.ShouldNotBe(plain.Pixels);
        await Close(editor);
    }

    private async Task<AppearanceEditor> OpenEditor()
    {
        AppearanceEditor editor = new(screens, start, "Done") { Known = [AttireKind.Warm, AttireKind.Cold, AttireKind.Combat] };
        TestScene.AddChild(editor);
        await TestScene.Frames(2);
        return editor;
    }

    private async Task<CharacterCreator> Open(Action<Appearance>? done = null)
    {
        CharacterCreator creator = new(screens, "Bo", start) { Done = made => done?.Invoke(made.Look!.Warm) };
        TestScene.AddChild(creator);
        await TestScene.Frames(2);
        return creator;
    }

    private async Task Close(Node node)
    {
        node.QueueFree();
        await TestScene.Frames();
    }

    private bool Visible(Node root, string name)
        => root.FindChild(name, true, false).ShouldBeAssignableTo<Control>().ShouldNotBeNull().IsVisibleInTree();

    private (string Part, Func<Appearance, int> Get)[] Parts()
        =>
        [
            ("body", look => (int)look.Body),
            ("skin", look => look.Skin),
            ("hair", look => look.Hair),
            ("hair color", look => look.HairColor),
            ("eyes", look => look.Eyes),
            ("beard", look => look.Beard),
            ("hair accent", look => look.HairAccent),
            ("outfit", look => look.Outfit),
            ("outfit choices", look => look.OutfitChoices.GetHashCode()),
            ("first color", look => look.OutfitColor),
            ("second color", look => look.OutfitColor2),
            ("third color", look => look.OutfitColor3),
        ];

    private void Step(Node root, string row, int times)
    {
        for (int step = 0; step < times; step++)
        {
            Press(root, row + "_Next");
        }
    }

    private string Shown(Node root, string row)
        => root.FindChild(row, true, false).ShouldBeAssignableTo<Control>().ShouldNotBeNull().FindChild("Value", true, false).ShouldBeAssignableTo<Label>().ShouldNotBeNull().Text;

    private string Titled(string words)
        => new([.. words.Select((letter, index) => index == 0 || words[index - 1] is ' ' or '-' ? char.ToUpperInvariant(letter) : letter)]);

    private string Tip(Node root, string name)
        => root.FindChild(name, true, false).ShouldBeAssignableTo<Control>().ShouldNotBeNull().TooltipText;

    private string Words(Node root, string name)
        => root.FindChild(name, true, false).ShouldBeAssignableTo<Label>().ShouldNotBeNull().Text;

    // Where the colors opened stand among the rows of their page, and where they should, after the row whose block was pressed. Shut color rows that stand between are passed over.
    private (Node Page, int Index) Opened(Node root, string name)
        => Place(root.FindChild(name, true, false)!);

    private (Node Page, int Index) Below(Node root, string row)
    {
        (Node page, int index) = Place(root.FindChild(row, true, false)!);
        return (page, index + 1);
    }

    private (Node Page, int Index) Place(Node node)
        => (node.GetParent(), node.GetParent().GetChildren().OfType<Control>().Where(child => child.Visible || child == node).ToList().IndexOf((Control)node));

    private void Press(Node root, string name)
    {
        Button button = root.FindChild(name, true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull($"There is no control '{name}'.");
        button.EmitSignal(BaseButton.SignalName.Pressed);
    }
}
