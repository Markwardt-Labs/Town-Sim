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

    /// <summary>At the largest text a name of the greatest length is seen whole in its box.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALongNameShowsWholeAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bartholomew Wren", start);
        window.AddChild(creator);
        await TestScene.Frames(4);

        LineEdit name = creator.All<LineEdit>().Single();
        float needed = name.GetThemeFont("font").GetStringSize(name.Text, HorizontalAlignment.Left, -1, name.GetThemeFontSize("font_size")).X;
        float room = name.Size.X - name.GetThemeStylebox("normal").GetMinimumSize().X;
        Rect2 box = name.GetGlobalRect();
        screens.Art.Access.Apply(new Settings());

        room.ShouldBeGreaterThanOrEqualTo(needed);
        box.End.X.ShouldBeLessThanOrEqualTo(480);
        await Close(window);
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

    /// <summary>The row of an axis tells what holds options back and which they are, a long list of them over several lines. A piece that covers what another axis chose can still be put on: what it hides is then written faintly, and the options it hides are not stepped to. Stepping never rests on a combination that is refused.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WhatIsHeldBackSaysWhy()
    {
        AppearanceEditor editor = await OpenEditor();
        Press(editor, "Attire_Cold");
        Press(editor, "Tab_Outfit");
        editor.Update(editor.Look.Dressed(Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Hoodie")));

        Line(editor, "Outfit_Shoes").TooltipText.ShouldBe("Incompatible With Wide Trousers:\nTall Boots, Riding Boots, Wellingtons", "names that do not fit beside the reason go under it");
        Tip(editor, "Outfit_Shoes_Next").ShouldBe(Line(editor, "Outfit_Shoes").TooltipText);
        Tip(editor, "Outfit_Shoes_Previous").ShouldBe(Line(editor, "Outfit_Shoes").TooltipText);
        Line(editor, "Outfit_Bottoms").TooltipText.ShouldBeEmpty();
        Value(editor, "Outfit_Shoes").Modulate.A.ShouldBe(1f);

        Press(editor, "Attire_Warm");
        editor.Update(editor.Look.Dressed(Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Graphic tee")));
        Value(editor, "Outfit_Design").Text.ShouldBe("Star");

        for (int step = 0; step < 8 && Value(editor, "Outfit_Layer").Text != "Apron"; step++)
        {
            Step(editor, "Outfit_Layer", 1);
        }

        Value(editor, "Outfit_Layer").Text.ShouldBe("Apron", "an apron goes on over a print");
        Value(editor, "Outfit_Design").Text.ShouldBe("Star");
        Value(editor, "Outfit_Design").Modulate.A.ShouldBeLessThan(1f, "what does not show is written faintly");
        Line(editor, "Outfit_Design").TooltipText.ShouldStartWith("Hidden By Apron: Star, Heart, Sun, Moon,\n");
        Line(editor, "Outfit_Design").TooltipText.Split('\n').ShouldAllBe(line => line.Length <= 40);
        Step(editor, "Outfit_Design", 1);
        Value(editor, "Outfit_Design").Text.ShouldBe("Band", "the heart would not show under the apron");
        Value(editor, "Outfit_Design").Modulate.A.ShouldBe(1f);

        for (int step = 0; step < 30; step++)
        {
            Step(editor, "Outfit_Design", 1);
            Value(editor, "Outfit_Design").Text.ShouldNotBe("Star", "it is reached again once the apron is off");
        }

        Random random = new(4);

        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit += 8)
        {
            editor.Update(editor.Look.Dressed(outfit));

            for (int step = 0; step < 12; step++)
            {
                VariantAxis axis = editor.Look.Outfitting.Axes[random.Next(editor.Look.Outfitting.Axes.Count)];
                Button arrow = editor.FindChild($"Outfit_{axis.Name.Replace(' ', '_')}_{(random.Next(2) == 0 ? "Next" : "Previous")}", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull();

                if (!arrow.Disabled)
                {
                    arrow.EmitSignal(BaseButton.SignalName.Pressed);
                }

                editor.Look.Outfitting.Valid(editor.Look.OutfitChoices, editor.Kind.Concept).ShouldBeTrue(editor.Look.Code);
            }
        }

        await Close(editor);
    }

    /// <summary>What a rule hides on a hairstyle is told the same way: tips are not stepped to on hair cut short, and a length kept while the hair is tied up is written faintly under what hides it and is left out of what is drawn.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AHiddenHairChoiceSaysWhatHidesIt()
    {
        AppearanceEditor editor = await OpenEditor();
        int hair = Wardrobe.Hairs.ToList().FindIndex(info => info.Name == "Long straight");
        editor.Update(editor.Look with { Body = BodyType.Feminine, Hair = hair, HairChoices = Choices.Usual });
        Press(editor, "Tab_Hair");

        for (int step = 0; step < 8 && Value(editor, "Hair_Length").Text != "Short"; step++)
        {
            Step(editor, "Hair_Length", 1);
        }

        Value(editor, "Hair_Length").Text.ShouldBe("Short");
        Line(editor, "Hair_Streaks").TooltipText.ShouldBe("Hidden By Short Length: Accent Tips,\nPale Tips");

        for (int step = 0; step < 8; step++)
        {
            Step(editor, "Hair_Streaks", 1);
            Value(editor, "Hair_Streaks").Text.EndsWith("Tips").ShouldBeFalse("tips would not show on hair cut short");
        }

        for (int step = 0; step < 16 && Value(editor, "Hair_Ties").Text != "High Ponytail"; step++)
        {
            Step(editor, "Hair_Ties", 1);
        }

        Value(editor, "Hair_Ties").Text.ShouldBe("High Ponytail", "hair cut short can be tied up all the same");
        Value(editor, "Hair_Length").Text.ShouldBe("Short");
        Value(editor, "Hair_Length").Modulate.A.ShouldBeLessThan(1f, "what does not show is written faintly");
        Line(editor, "Hair_Length").TooltipText.ShouldBe("Hidden By High Ponytail: Short, Chin,\nShoulder, Chest, Waist");
        editor.Look.Hairstyle.Seen(editor.Look.HairChoices)[editor.Look.Hairstyle.AxisOf("Length")].ShouldBe(0, "the tail is drawn as on hair of its usual length");

        Line(editor, "Hair_Streaks").TooltipText.ShouldBeEmpty("a length that is itself hidden hides nothing");

        for (int step = 0; step < 8 && Value(editor, "Hair_Streaks").Text != "Accent Tips"; step++)
        {
            Step(editor, "Hair_Streaks", 1);
        }

        Value(editor, "Hair_Streaks").Text.ShouldBe("Accent Tips", "the tail has tips to show");
        Value(editor, "Hair_Streaks").Modulate.A.ShouldBe(1f);
        editor.Look.Hairstyle.Seen(editor.Look.HairChoices)[editor.Look.Hairstyle.AxisOf("Streaks")].ShouldBe(editor.Look.HairChoices[editor.Look.Hairstyle.AxisOf("Streaks")]);

        for (int step = 0; step < 16 && Value(editor, "Hair_Ties").Text != "Loose"; step++)
        {
            Press(editor, "Hair_Ties_Previous");
        }

        Value(editor, "Hair_Ties").Text.ShouldBe("Loose");
        Value(editor, "Hair_Streaks").Text.ShouldBe("Accent Tips", "let down, the hair keeps what was chosen");
        Value(editor, "Hair_Streaks").Modulate.A.ShouldBeLessThan(1f, "but the short hair shows again and hides the tips");
        Line(editor, "Hair_Streaks").TooltipText.ShouldBe("Hidden By Short Length: Accent Tips,\nPale Tips");
        await Close(editor);
    }

    /// <summary>However many things are in the way of the options of a row, each option is named once and no line of the reasons is longer than a tooltip may be.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ReasonsAreShortAndNameAnOptionOnce()
    {
        AppearanceEditor editor = await OpenEditor();
        int hair = Wardrobe.Hairs.ToList().FindIndex(info => info.Name == "Long wavy");
        HairInfo info = Wardrobe.Hairs[hair];
        Choices worn = Choices.Usual
            .With(info.AxisOf("Accessory"), info.Axes[info.AxisOf("Accessory")].Options.ToList().FindIndex(option => option.Name == "Headphones"))
            .With(info.AxisOf("Braids"), info.Axes[info.AxisOf("Braids")].Options.ToList().FindIndex(option => option.Name == "Side braid right"));
        info.Valid(worn, AttireConcepts.Warm).ShouldBeTrue();
        editor.Update(editor.Look with { Body = BodyType.Feminine, Hair = hair, HairChoices = worn });
        Press(editor, "Tab_Hair");

        string told = Line(editor, "Hair_Ties").TooltipText;
        told.Split('\n').ShouldAllBe(line => line.Length <= 40);

        // Put back on one line each, a reason is followed by the options it holds back.
        string[] reasons = told.Replace(",\n", ", ").Replace(":\n", ": ").Split('\n');
        reasons.Select(reason => reason[..reason.IndexOf(": ", StringComparison.Ordinal)]).ShouldBe(["Incompatible With Side Braid Right", "Incompatible With Headphones"], "the braid is in the way of the tails and buns, the headphones of what is left");
        string[] named = [.. reasons.SelectMany(reason => reason[(reason.IndexOf(": ", StringComparison.Ordinal) + 2)..].Split(", "))];
        named.ShouldBeUnique();
        named.ShouldContain("High Ponytail");
        reasons[1].ShouldBe("Incompatible With Headphones: Half-Up");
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
        (made.OutfitColor, made.OutfitColor2, made.OutfitColor3).ShouldBe((start.OutfitColor, start.OutfitColor2, start.OutfitColor3), "changing the outfit keeps the colors");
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

    /// <summary>The preview draws each frame as the whole cell the sheet holds it in, at twice the size it has in the game and on whole pixels, so that the figure neither slides nor is cut off.</summary>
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

        preview.Zoom.ShouldBe(2, "a wrist piece or a shoe is a pixel or two, which shows at twice the size");
        preview.Figure.Size.ShouldBe(preview.Cell.Size * preview.Zoom, "every art pixel is a whole square");
        preview.Figure.Position.ShouldBe(preview.Figure.Position.Floor());
        new Rect2(Vector2.Zero, preview.Size).Encloses(preview.Figure).ShouldBeTrue("the whole cell shows, with what reaches into its margins");
        await Close(creator);
    }

    /// <summary>The figure is drawn larger only where a look is chosen: beside the facts of the Self page it keeps the size it has in the game, and the page its room.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheSelfPageKeepsTheFigureSmall()
    {
        TestGame game = new();
        game.Stand(game.Player, new Cell(5, 5), "home");
        GameMenu menu = new(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        menu.Open(MenuPage.Self);
        menu.Refresh(game.State, game.Player, "");
        await TestScene.Frames();

        CharacterPreview shown = menu.All<CharacterPreview>().ShouldHaveSingleItem();
        shown.Zoom.ShouldBe(1);
        shown.CustomMinimumSize.ShouldBe(new Vector2(80, 48));
        menu.Press("Customize");
        menu.Refresh(game.State, game.Player, "");
        await TestScene.Frames();
        menu.All<AppearanceEditor>().ShouldHaveSingleItem().Preview.Zoom.ShouldBe(2);
        await Close(menu);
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

    /// <summary>At the largest text an outfit has more rows than the window holds, and only they scroll: the preview, the tabs and the buttons that finish stay where they are, and a row walked to is brought into sight.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OnlyTheRowsScrollAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(4);
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Outfit");
        await TestScene.Frames(3);

        ScrollContainer[] scrolls = [.. creator.All<ScrollContainer>()];
        ScrollContainer rows = editor.FindChild("Rows", true, false).ShouldBeAssignableTo<ScrollContainer>().ShouldNotBeNull();
        (double whole, double page) = (rows.GetVScrollBar().MaxValue, rows.GetVScrollBar().Page);
        Rect2 preview = editor.Preview.GetGlobalRect();
        editor._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        Button last = editor.All<Button>().Last(button => button.IsVisibleInTree() && rows.IsAncestorOf(button));
        bool hidden = !rows.GetGlobalRect().Intersects(last.GetGlobalRect());
        last.GrabFocus();
        await TestScene.Frames(3);
        int scrolled = rows.ScrollVertical;
        bool reached = rows.GetGlobalRect().Grow(0.5f).Encloses(last.GetGlobalRect());
        Rect2 after = editor.Preview.GetGlobalRect();
        Rect2[] fixedOnes = [.. ((string[])["Tab_Body", "Tab_Outfit", "Accept", "Back", "Randomize", "Rotate_Left"]).Select(name => ((Control)editor.FindChild(name, true, false)!).GetGlobalRect()), after];
        screens.Art.Access.Apply(new Settings());

        scrolls.ShouldBe([rows], "nothing around the editor scrolls");
        whole.ShouldBeGreaterThan(page, "the rows of an outfit are more than fit");
        hidden.ShouldBeTrue("the last row starts out of sight");
        scrolled.ShouldBeGreaterThan(0);
        reached.ShouldBeTrue("the row walked to is brought into sight");
        after.ShouldBe(preview, "the preview stays where it is");
        fixedOnes.ShouldAllBe(area => new Rect2(0, 0, 480, 270).Encloses(area));
        await Close(window);
    }

    /// <summary>Where the rows scroll, a gamepad or the keys walk down through every one of them and back up, each brought into sight as it is reached.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryRowIsWalkedToAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(4);
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Outfit");
        await TestScene.Frames(3);
        editor._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        ScrollContainer rows = editor.FindChild("Rows", true, false).ShouldBeAssignableTo<ScrollContainer>().ShouldNotBeNull();
        Control[] arrows = [.. editor.All<Button>().Where(button => button.IsVisibleInTree() && rows.IsAncestorOf(button) && button.Name.ToString().EndsWith("_Next", StringComparison.Ordinal))];
        List<Control> down = [arrows[0]];
        List<Control> up = [arrows[^1]];
        arrows[0].GrabFocus();
        await TestScene.Frames(3);

        foreach ((List<Control> walked, Side side) in ((List<Control>, Side)[])[(down, Side.Bottom), (up, Side.Top)])
        {
            walked[0].GrabFocus();
            await TestScene.Frames(3);

            for (int step = 1; step < arrows.Length && walked[^1].FindValidFocusNeighbor(side) is { } next && rows.IsAncestorOf(next); step++)
            {
                next.GrabFocus();
                await TestScene.Frames(3);
                walked.Add(next);
            }
        }

        bool sighted = rows.GetGlobalRect().Grow(0.5f).Encloses(arrows[0].GetGlobalRect());
        screens.Art.Access.Apply(new Settings());

        arrows.Length.ShouldBeGreaterThan(6);
        down.Select(arrow => arrow.Name.ToString()).ShouldBe(arrows.Select(arrow => arrow.Name.ToString()));
        up.Select(arrow => arrow.Name.ToString()).ShouldBe(arrows.Reverse().Select(arrow => arrow.Name.ToString()));
        sighted.ShouldBeTrue("the first row is back in sight");
        await Close(window);
    }

    /// <summary>A window pulled to another shape gives the rows the height it now has: more of them show in a taller one, and the panel stays inside it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheRowsTakeTheHeightOfTheWindow()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(4);
        ScrollContainer rows = creator.Editor.FindChild("Rows", true, false).ShouldBeAssignableTo<ScrollContainer>().ShouldNotBeNull();
        PanelContainer panel = creator.All<PanelContainer>().First();
        float wide = rows.Size.Y;
        window.Size = new Vector2I(480, 360);
        await TestScene.Frames(4);
        float tall = rows.Size.Y;
        Rect2 frame = panel.GetGlobalRect();
        window.Size = new Vector2I(480, 270);
        await TestScene.Frames(4);
        float again = rows.Size.Y;
        Rect2 back = panel.GetGlobalRect();
        screens.Art.Access.Apply(new Settings());

        tall.ShouldBeGreaterThan(wide + 40);
        new Rect2(0, 0, 480, 360).Encloses(frame).ShouldBeTrue(frame.ToString());
        again.ShouldBe(wide);
        new Rect2(0, 0, 480, 270).Encloses(back).ShouldBeTrue(back.ToString());
        await Close(window);
    }

    /// <summary>The wardrobe page keeps the preview, the tabs and its buttons inside the panel at every text size, with only the editor's rows to scroll.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeKeepsThePreviewInSightAtLargeText()
    {
        TestGame game = new();
        game.Player.ColdKnown = true;
        game.Player.CombatKnown = true;

        foreach (int scale in (int[])[150, 200])
        {
            screens.Art.Access.Apply(new Settings { TextScale = scale });
            SubViewport window = new() { Size = new Vector2I(480, 270) };
            TestScene.AddChild(window);
            GameMenu menu = new(screens, _ => { }) { IsHost = true };
            window.AddChild(menu);
            await TestScene.Frames();
            menu.Open(MenuPage.Wardrobe);
            menu.Refresh(game.State, game.Player, "");
            await TestScene.Frames(3);
            AppearanceEditor editor = menu.All<AppearanceEditor>().Single();
            Press(editor, "Attire_Combat");
            Press(editor, "Tab_Outfit");
            await TestScene.Frames(3);

            Rect2 panel = menu.All<PanelContainer>().First().GetGlobalRect();
            ScrollContainer outer = menu.All<ScrollContainer>().First();
            (double whole, double page) = (outer.GetVScrollBar().MaxValue, outer.GetVScrollBar().Page);
            Rect2[] parts = [.. ((string[])["Tab_Body", "Attire_Combat", "Tab_Helmet", "Accept", "Back", "Randomize"]).Select(name => ((Control)editor.FindChild(name, true, false)!).GetGlobalRect()), editor.Preview.GetGlobalRect()];
            screens.Art.Access.Apply(new Settings());

            new Rect2(0, 0, 480, 270).Encloses(panel).ShouldBeTrue($"{scale}: {panel}");
            whole.ShouldBeLessThanOrEqualTo(page, $"{scale}: the page itself has nothing to scroll");
            parts.ShouldAllBe(area => panel.Encloses(area), $"{scale}");
            await Close(window);
        }
    }

    /// <summary>The entry of the hairstyle, the outfit and the helmet opens a picture of everything its arrows step through, and of nothing else, under its row. Pressing one puts it on as the arrows would and leaves the pictures open; the entry, or a color block, puts them away.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task PicturesChooseWhatTheArrowsStepThrough()
    {
        AppearanceEditor editor = await OpenEditor();
        Press(editor, "Attire_Warm");
        Press(editor, "Tab_Hair");
        Visible(editor, "Hairstyle_Pictures").ShouldBeFalse();
        Tip(editor, "Hairstyle_All").ShouldBe("Hairstyles");
        Press(editor, "Hairstyle_All");
        Visible(editor, "Hairstyle_Pictures").ShouldBeTrue();
        Opened(editor, "Hairstyle_Pictures").ShouldBe(Below(editor, "Hairstyle"), "the pictures open under the row pressed");

        int[] offered = [.. Enumerable.Range(0, Wardrobe.Hairs.Count).Where(index => index == editor.Look.Hair || Wardrobe.Hairs[index].Matches(Presentation.Masculine, AttireConcepts.Warm))];
        Button[] tiles = [.. editor.FindChild("Hairstyle_Pictures", true, false)!.GetChildren().OfType<Button>()];
        tiles.Length.ShouldBe(Wardrobe.Hairs.Count);
        Enumerable.Range(0, tiles.Length).Where(index => tiles[index].Visible).ShouldBe(offered, "what the arrows pass over has no picture");
        tiles[offered[1]].TooltipText.ShouldBe(Titled(Wardrobe.Hairs[offered[1]].Name));

        for (int frame = 0; frame < 120 && tiles.Any(tile => tile.Visible && tile.Icon is null); frame++)
        {
            await TestScene.Frames(1);
        }

        tiles.Where(tile => tile.Visible).ShouldAllBe(tile => tile.Icon != null && tile.Icon.GetSize() == new Vector2(16, 32));

        int other = offered.First(index => index != editor.Look.Hair);
        Press(editor, $"Hairstyle_Pictures_{other}");
        editor.Look.Hair.ShouldBe(other);
        editor.Look.HairChoices.ShouldBe(Wardrobe.Hairs[other].Fitted(Choices.Usual, Presentation.Masculine, AttireConcepts.Warm), "it is put on the way the arrows put it on");
        Shown(editor, "Hairstyle").ShouldBe(Titled(Wardrobe.Hairs[other].Name));
        Visible(editor, "Hairstyle_Pictures").ShouldBeTrue("they stay open for another to be tried");

        Press(editor, "MatchBody");
        Enumerable.Range(0, tiles.Length).Count(index => tiles[index].Visible).ShouldBeGreaterThan(offered.Length, "with matching off the hairstyles of the other body are among them");
        Press(editor, "MatchBody");

        Press(editor, "Tab_Outfit");
        Press(editor, "Outfit_All");
        Visible(editor, "Outfit_Pictures").ShouldBeTrue();
        Press(editor, "Tab_Hair");
        Visible(editor, "Hairstyle_Pictures").ShouldBeFalse("opening others shuts the first");
        Press(editor, "Tab_Outfit");
        Press(editor, "Outfit_Color_1_Open");
        Visible(editor, "Outfit_Pictures").ShouldBeFalse("colors take their place");
        Visible(editor, "Outfit_Color_1_Choices").ShouldBeTrue();
        Press(editor, "Outfit_All");
        Visible(editor, "Outfit_Color_1_Choices").ShouldBeFalse();
        Visible(editor, "Outfit_Pictures").ShouldBeTrue();
        Press(editor, "Outfit_All");
        Visible(editor, "Outfit_Pictures").ShouldBeFalse("the entry pressed again puts them away");

        Press(editor, "Attire_Combat");
        Press(editor, "Tab_Helmet");
        Press(editor, "Helmet_All");
        Visible(editor, "Helmet_Pictures_0").ShouldBeTrue("going without a helmet is one of them");
        Press(editor, "Helmet_Pictures_2");
        editor.Look.Helmet.ShouldBe(2);
        await Close(editor);
    }

    /// <summary>With a gamepad the pictures are walked from the one worn, line by line, and B puts them away and gives the focus back to the entry rather than leaving the screen. It does the same for colors that are open.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePicturesAreWalkedWithAPad()
    {
        int left = 0;
        CharacterCreator creator = await Open();
        creator.Back = () => left++;
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Hair");
        editor._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        Button opener = editor.FindChild("Hairstyle_All", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull();
        opener.GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        await TestScene.Frames(4);

        GridContainer grid = editor.FindChild("Hairstyle_Pictures", true, false).ShouldBeAssignableTo<GridContainer>().ShouldNotBeNull();
        Button[] tiles = [.. grid.GetChildren().OfType<Button>().Where(tile => tile.Visible)];
        int at = Array.FindIndex(tiles, tile => tile.Name == $"Hairstyle_Pictures_{editor.Look.Hair}");
        ScrollContainer rows = editor.FindChild("Rows", true, false).ShouldBeAssignableTo<ScrollContainer>().ShouldNotBeNull();
        editor.GetViewport().GuiGetFocusOwner().ShouldBe(tiles[at], "the walk goes on from the one worn");
        rows.GetGlobalRect().Grow(0.5f).Encloses(tiles[at].GetGlobalRect()).ShouldBeTrue();
        (at % grid.Columns).ShouldBeLessThan(grid.Columns - 1);
        tiles[at].FindValidFocusNeighbor(Side.Right).ShouldBe(tiles[at + 1]);
        tiles[at].FindValidFocusNeighbor(Side.Bottom).ShouldBe(tiles[at + grid.Columns]);
        tiles[at + grid.Columns].FindValidFocusNeighbor(Side.Top).ShouldBe(tiles[at]);

        tiles[at + 1].GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        tiles[at + 1].Name.ToString().ShouldBe($"Hairstyle_Pictures_{editor.Look.Hair}");

        await Pad(JoyButton.B);
        grid.IsVisibleInTree().ShouldBeFalse("B puts the pictures away");
        left.ShouldBe(0, "and does not leave the screen");
        editor.GetViewport().GuiGetFocusOwner().ShouldBe(opener);

        Press(editor, "Tab_Body");
        Press(editor, "Skin_Open");
        await Pad(JoyButton.B);
        Visible(editor, "Skin_Choices").ShouldBeFalse("and colors");
        left.ShouldBe(0);
        await Pad(JoyButton.B);
        left.ShouldBe(1, "with nothing open it goes back");
        await Close(creator);
    }

    /// <summary>An arrow held down, with the mouse, a gamepad's button or the key that presses, steps as it goes down and then goes on stepping until it is let go.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AHeldArrowKeepsStepping()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Hair");
        await TestScene.Frames(2);
        Button next = editor.FindChild("Hairstyle_Next", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull();
        List<int> worn = [];
        editor.Changed = attires => worn.Add(attires.Warm.Hair);

        // Time is passed by hand, so that a slow frame steps nothing by itself.
        editor.SetProcess(false);
        Vector2 at = TestScene.GetViewport().GetFinalTransform() * next.GetGlobalRect().GetCenter();
        Input.ParseInputEvent(new InputEventMouseMotion { Position = at, GlobalPosition = at, Relative = new Vector2(2, 0) });
        await TestScene.Frames(2);
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = at, GlobalPosition = at });
        await TestScene.Frames(2);
        worn.Count.ShouldBe(1, "it steps as it goes down");
        editor._Process(0.3);
        worn.Count.ShouldBe(1, "a press that is not held is one step");
        editor._Process(0.1);
        worn.Count.ShouldBe(2, "held, it goes on stepping");
        editor._Process(0.2);
        editor._Process(0.2);
        worn.Count.ShouldBe(4);
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = at, GlobalPosition = at });
        await TestScene.Frames(2);
        editor._Process(1);
        Input.ParseInputEvent(new InputEventMouseMotion { Position = new Vector2(2, 2), GlobalPosition = new Vector2(2, 2), Relative = new Vector2(-9, -9) });
        worn.Count.ShouldBe(4, "let go, it stops");
        worn.ShouldBeUnique("each step goes on from the last");

        worn.Clear();
        await Pad(JoyButton.DpadDown);
        next.GrabFocus();
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        await TestScene.Frames(2);
        worn.Count.ShouldBe(1);
        editor._Process(0.4);
        editor._Process(0.2);
        worn.Count.ShouldBe(3, "a gamepad's button held does the same");
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = false });
        await TestScene.Frames(2);
        editor._Process(1);
        worn.Count.ShouldBe(3);

        worn.Clear();
        next.GrabFocus();
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.Enter, PhysicalKeycode = Key.Enter, Pressed = true });
        await TestScene.Frames(2);
        worn.Count.ShouldBe(1);
        editor._Process(0.4);
        editor._Process(0.2);
        worn.Count.ShouldBe(3, "and so does the key that presses");
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.Enter, PhysicalKeycode = Key.Enter, Pressed = false });
        await TestScene.Frames(2);
        editor._Process(1);
        worn.Count.ShouldBe(3);
        await Close(creator);
    }

    /// <summary>While matching, randomizing never draws a body that something locked does not suit, so that the locked part is kept and still suits: a locked beard keeps the body masculine until it is unlocked.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALockedPartKeepsTheBodyItSuits()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.Update(editor.Look with { Beard = 4 });
        Press(editor, "Beard_Lock");
        editor.MatchesBody.ShouldBeTrue();

        for (int press = 0; press < 20; press++)
        {
            creator.Press("Randomize");
            editor.Look.Beard.ShouldBe(4);
            editor.Look.Body.ShouldBe(BodyType.Masculine, "a feminine body is offered no facial hair");
            editor.Attires.ShouldBe(editor.Attires.Matched());
        }

        Press(editor, "Beard_Lock");
        HashSet<BodyType> bodies = [];

        for (int press = 0; press < 40; press++)
        {
            creator.Press("Randomize");
            bodies.Add(editor.Look.Body);
        }

        bodies.Count.ShouldBe(2, "unlocked, either body is drawn again");
        await Close(creator);
    }

    /// <summary>On the tab of the hair the preview wears no helmet, which would hide the hairstyle being chosen; on the other tabs it wears the look as it is.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHairTabShowsTheHeadBare()
    {
        AppearanceEditor editor = await OpenEditor();
        Press(editor, "Attire_Combat");
        editor.Update(editor.Look with { Helmet = 1 });
        Press(editor, "Tab_Helmet");
        editor.Preview.Look.ShouldBe(editor.Look);
        Press(editor, "Tab_Outfit");
        editor.Preview.Look.ShouldBe(editor.Look);
        Press(editor, "Tab_Hair");
        editor.Look.Helmet.ShouldBe(1, "the helmet is still worn");
        editor.Preview.Look.ShouldBe(editor.Look with { Helmet = 0, HelmetChoices = default });
        Press(editor, "Hairstyle_Next");
        editor.Preview.Look.Hair.ShouldBe(editor.Look.Hair);
        editor.Preview.Look.Helmet.ShouldBe(0);
        Press(editor, "Tab_Body");
        editor.Preview.Look.ShouldBe(editor.Look);
        await Close(editor);
    }

    /// <summary>A push of the right stick turns the preview a quarter round, once however long it is held, and leaves the focus where it is.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheRightStickTurnsThePreview()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.Preview.Facing.ShouldBe(Direction.Down);
        editor._Input(new InputEventJoypadMotion { Axis = JoyAxis.RightX, AxisValue = -0.9f });
        editor.Preview.Facing.ShouldBe(Direction.Left);
        editor._Input(new InputEventJoypadMotion { Axis = JoyAxis.RightX, AxisValue = -0.95f });
        editor.Preview.Facing.ShouldBe(Direction.Left, "one push is one turn");
        editor._Input(new InputEventJoypadMotion { Axis = JoyAxis.RightX, AxisValue = 0 });
        editor._Input(new InputEventJoypadMotion { Axis = JoyAxis.RightX, AxisValue = 0.9f });
        editor.Preview.Facing.ShouldBe(Direction.Down);
        editor.GetViewport().GuiGetFocusOwner().ShouldBeNull("the focus is left where it is");
        await Close(creator);
    }

    /// <summary>The right stick, pushed down or up, scrolls the rows that do not fit, as it scrolls a page of the menu, and they stay where they are once it is let go.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheRightStickScrollsTheRows()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        CharacterCreator creator = new(screens, "Bo", start);
        window.AddChild(creator);
        await TestScene.Frames(4);
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Tab_Outfit");
        await TestScene.Frames(3);
        ScrollContainer rows = (ScrollContainer)editor.FindChild("Rows", true, false)!;
        editor.SetProcess(false);
        List<int> scrolled = [];

        foreach (float tilt in (float[])[1, 0, -1, 0])
        {
            InputEventJoypadMotion stick = new() { Device = 7, Axis = JoyAxis.RightY, AxisValue = tilt };
            Input.ParseInputEvent(stick);
            Input.FlushBufferedEvents();
            editor._Input(stick);
            editor._Process(0.05);
            scrolled.Add(rows.ScrollVertical);
        }

        screens.Art.Access.Apply(new Settings());

        scrolled[0].ShouldBeGreaterThan(0);
        scrolled[1].ShouldBe(scrolled[0], "a stick at rest scrolls nothing");
        scrolled[2].ShouldBeLessThan(scrolled[1]);
        scrolled[3].ShouldBe(scrolled[2]);
        editor.Preview.Facing.ShouldBe(Direction.Down, "up and down turn nothing");
        await Close(window);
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

    /// <summary>The small pictures wear the dye the preview wears, so that an outfit looks in them as it will when it is put on.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePicturesTakeTheOutfitDye()
    {
        AppearanceEditor editor = new(screens, start, "Apply", () => { }) { Dye = "40a0ff" };
        TestScene.AddChild(editor);
        await TestScene.Frames(2);
        Press(editor, "Tab_Outfit");
        Press(editor, "Outfit_All");
        await TestScene.Frames(12);

        Button worn = (Button)editor.FindChild($"Outfit_Pictures_{editor.Look.Outfit}", true, false)!;
        worn.Icon.ShouldBeSameAs(screens.Characters.Standing(editor.Look, "40a0ff"));
        worn.Icon.GetImage().GetData().ShouldNotBe(screens.Characters.Standing(editor.Look).GetImage().GetData());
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

    // The row of a picker, found by a button of it: the row's own name can be one the engine changed, where another row had it a moment before.
    private Control Line(Node root, string row)
        => root.FindChild(row + "_Next", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull().GetParent<Control>();

    private Label Value(Node root, string row)
        => Line(root, row).FindChild("Value", true, false).ShouldBeAssignableTo<Label>().ShouldNotBeNull();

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

    private async Task Pad(JoyButton button)
    {
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        await TestScene.Frames();
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
        await TestScene.Frames();
    }
}
