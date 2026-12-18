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

        foreach (string word in (string[])["Name", "Body type", "Skin", "Hairstyle", "Hair color", "Eyes", "Facial hair", "Outfit", "Variant", "Shirt", "Trousers", "Boots"])
        {
            creator.Words().ShouldContain(word);
        }

        foreach (string button in (string[])["Body", "Hair", "Outfit", "Randomize", "Done", "Back"])
        {
            creator.Buttons(button).ShouldHaveSingleItem();
        }

        foreach (string button in (string[])["Turn", "Idle", "Walk", "Hoe", "Wave", "Swim"])
        {
            creator.Buttons(button).ShouldBeEmpty();
        }

        creator.Editor.Look.ShouldBe(start);
        creator.Editor.Preview.Look.ShouldBe(start);
        creator.Words().ShouldContain(Wardrobe.Hairs[3].Name);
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

        (string Id, Func<Appearance, int> Get, int Count)[] choices =
        [
            ("Body_type", look => (int)look.Body, Wardrobe.Bodies.Count),
            ("Hairstyle", look => look.Hair, Wardrobe.Hairs.Count),
            ("Hair_Variant", look => look.HairVariant, Wardrobe.Hairs[3].Variants.Count),
            ("Facial_hair", look => look.Beard, Wardrobe.Beards.Count),
            ("Outfit", look => look.Outfit, Wardrobe.Outfits.Count),
            ("Outfit_Variant", look => look.OutfitVariant, Wardrobe.Outfits[0].Variants.Count),
        ];

        foreach ((string id, Func<Appearance, int> get, int count) in choices)
        {
            Appearance before = editor.Look;
            Press(editor, id + "_Next");
            get(editor.Look).ShouldBe((get(before) + 1) % count, id);
            editor.Look.ShouldNotBe(before);
            Press(editor, id + "_Previous");
            editor.Look.ShouldBe(before, id);
            Press(editor, id + "_Previous");
            get(editor.Look).ShouldBe((get(before) + count - 1) % count, id);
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

    /// <summary>The variant and colour rows follow what is chosen: a choice with one way of wearing it shows no variant, the accent row shows only for a hairdo with something to colour and is named for it, and the outfit's colours are named for its parts, as many as it has.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RowsFollowTheChoice()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;

        Visible(editor, "Hair_Variant").ShouldBeFalse("the hair tab is not shown yet");
        Press(editor, "Tab_Hair");
        Visible(editor, "Hair_Variant").ShouldBeTrue();
        Visible(editor, "Hair_Accent").ShouldBeFalse();

        editor.Update(editor.Look with { Hair = 0 });
        Visible(editor, "Hair_Variant").ShouldBeFalse();

        int ponytail = Wardrobe.Hairs.ToList().FindIndex(style => style.Name == "Ponytail");
        editor.Update(editor.Look with { Hair = ponytail });
        Visible(editor, "Hair_Accent").ShouldBeTrue();
        creator.Words().ShouldContain(Wardrobe.Hairs[ponytail].Variants[0].Accent!);

        Press(editor, "Tab_Outfit");
        int summer = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Parts.Count == 2);
        editor.Update(editor.Look.Dressed(summer));
        Visible(editor, "Outfit_Color_1").ShouldBeTrue();
        Visible(editor, "Outfit_Color_2").ShouldBeTrue();
        Visible(editor, "Outfit_Color_3").ShouldBeFalse();
        creator.Words().ShouldContain(Wardrobe.Outfits[summer].Parts[1]);
        await Close(creator);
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

        creator.Words().ShouldContain(Wardrobe.Hairs[4].Name);
        creator.Words().ShouldContain(Wardrobe.Outfits[^2].Name);
        creator.Words().ShouldContain(Wardrobe.Outfits[^2].Parts[0]);
        editor.Preview.Look.ShouldBe(editor.Look);
        await Close(creator);
    }

    /// <summary>Stepping through every outfit keeps the colours chosen, even past an outfit with fewer parts, and starts each in its usual variant.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task SwitchingOutfitsKeepsTheColors()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        Press(editor, "Outfit_Variant_Next");
        Press(editor, "Outfit_Color_1_7");
        Press(editor, "Outfit_Color_2_3");
        Press(editor, "Outfit_Color_3_9");

        for (int step = 0; step < Wardrobe.Outfits.Count; step++)
        {
            Press(editor, "Outfit_Next");
            (editor.Look.OutfitColor, editor.Look.OutfitColor2, editor.Look.OutfitColor3).ShouldBe((7, 3, 9), Wardrobe.Outfits[editor.Look.Outfit].Name);
            editor.Look.OutfitVariant.ShouldBe(0);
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

    /// <summary>There is no button for which bodies Randomize draws: it draws any, and keeps to a locked body's kind.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RandomizeFollowsTheLockedBody()
    {
        CharacterCreator creator = await Open();
        creator.Buttons("Draws: Both").ShouldBeEmpty();
        creator.FindChild("RandomBodies", true, false).ShouldBeNull();

        creator.Editor.Locked.ShouldBe(AppearancePart.Body);
        BodyType kept = creator.Editor.Look.Body;

        for (int press = 0; press < 30; press++)
        {
            creator.Press("Randomize");
            creator.Editor.Look.Body.ShouldBe(kept);
            creator.Editor.Look.Hairstyle.Fit.HasFlag(kept.Shown).ShouldBeTrue();
            creator.Editor.Look.Outfitting.Fit.HasFlag(kept.Shown).ShouldBeTrue();
        }

        await Close(creator);
    }

    /// <summary>The creator comes before a character exists to keep locks for, so each one starts with the body locked and nothing is kept on the computer.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorKeepsNoLocksBetweenVisits()
    {
        CharacterCreator creator = await Open();
        creator.Editor.Locked.ShouldBe(AppearancePart.Body);
        creator.Editor.Toggle(AppearancePart.Body);
        creator.Editor.Locked.ShouldBe(AppearancePart.None);
        await Close(creator);

        CharacterCreator again = await Open();
        again.Editor.Locked.ShouldBe(AppearancePart.Body);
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
        creator.Editor.Toggle(AppearancePart.Body);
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
        Press(editor, "Facial_hair_Lock");
        editor.Locked.ShouldBe(AppearancePart.Body | AppearancePart.Outfit | AppearancePart.Skin | AppearancePart.Beard);
        Appearance kept = editor.Look;

        for (int press = 0; press < 20; press++)
        {
            creator.Press("Randomize");
            editor.Look.Outfit.ShouldBe(kept.Outfit);
            editor.Look.OutfitVariant.ShouldBe(kept.OutfitVariant);
            editor.Look.Skin.ShouldBe(kept.Skin);
            editor.Look.Beard.ShouldBe(kept.Beard);
        }

        Press(editor, "Skin_Lock");
        editor.Locked.ShouldBe(AppearancePart.Body | AppearancePart.Outfit | AppearancePart.Beard);
        HashSet<int> skins = [];

        for (int press = 0; press < 20; press++)
        {
            creator.Press("Randomize");
            skins.Add(editor.Look.Skin);
        }

        skins.Count.ShouldBeGreaterThan(1);
        await Close(creator);
    }

    /// <summary>The choices are on three tabs: one shows at a time, picked by its own button or turned with the shoulder buttons.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheChoicesAreOnTabs()
    {
        CharacterCreator creator = await Open();
        AppearanceEditor editor = creator.Editor;
        editor.Showing.ShouldBe(0);
        Visible(editor, "Body_type_Next").ShouldBeTrue();
        Visible(editor, "Hairstyle_Next").ShouldBeFalse();
        Visible(editor, "Outfit_Next").ShouldBeFalse();

        Press(editor, "Tab_Hair");
        editor.Showing.ShouldBe(1);
        Visible(editor, "Hairstyle_Next").ShouldBeTrue();
        Visible(editor, "Body_type_Next").ShouldBeFalse();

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
        ((Button)editor.FindChild("Skin_5", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Skin.ShouldBe(5);

        ((Button)editor.FindChild("Body_type_Next", true, false)!).GrabFocus();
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
        menu.Words().ShouldContain("Body type");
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
        Appearance.Parse(command.Text).ShouldBe(editor.Look);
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

    private async Task<CharacterCreator> Open(Action<Appearance>? done = null)
    {
        CharacterCreator creator = new(screens, "Bo", start) { Done = made => done?.Invoke(made.Look!) };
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
            ("outfit variant", look => look.OutfitVariant),
            ("first color", look => look.OutfitColor),
            ("second color", look => look.OutfitColor2),
            ("third color", look => look.OutfitColor3),
        ];

    private void Press(Node root, string name)
    {
        Button button = root.FindChild(name, true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull($"There is no control '{name}'.");
        button.EmitSignal(BaseButton.SignalName.Pressed);
    }
}
