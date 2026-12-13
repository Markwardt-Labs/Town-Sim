namespace Markwardt.TownSim;

/// <summary>Smoke tests of the character creator, the controls it shares with the wardrobe page, and the way they are reached.</summary>
internal sealed class CharacterCreatorTests(Node testScene) : TestClass(testScene)
{
    private readonly Appearance start = new() { Head = HeadShape.Round, Build = Build.Average, Skin = 2, Hair = 3, HairColor = 2, Eyes = 1, Beard = 0, Top = 0, TopColor = 5, Bottom = 0, BottomColor = 13, Shoes = 0, ShoeColor = 20, Accessory = 0 };
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>The creator has every control, a preview and the buttons that finish it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorHasEveryControl()
    {
        CharacterCreator creator = await Open();

        foreach (string word in (string[])["Make your character", "Name", "Head", "Build", "Skin", "Hairstyle", "Hair color", "Eyes", "Eyebrows", "Facial hair", "Top", "Top color", "Bottom", "Bottom color", "Shoes", "Shoe color", "Accessory"])
        {
            creator.Words().ShouldContain(word);
        }

        foreach (string button in (string[])["Randomize", "Done", "Back"])
        {
            creator.Buttons(button).ShouldHaveSingleItem();
        }

        foreach (string button in (string[])["Turn", "Idle", "Walk", "Hoe", "Wave", "Swim"])
        {
            creator.Buttons(button).ShouldBeEmpty();
        }

        creator.Editor.Look.ShouldBe(start);
        creator.Editor.Preview.Look.ShouldBe(start);
        creator.Words().ShouldContain(Wardrobe.HairStyles[3]);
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
            ("Head", look => (int)look.Head, Wardrobe.HeadShapes.Count),
            ("Eyebrows", look => (int)look.Brows, Wardrobe.BrowShapes.Count),
            ("Hairstyle", look => look.Hair, Wardrobe.HairStyles.Count),
            ("Facial_hair", look => look.Beard, Wardrobe.Beards.Count),
            ("Top", look => look.Top, Wardrobe.Tops.Count),
            ("Bottom", look => look.Bottom, Wardrobe.Bottoms.Count),
            ("Shoes", look => look.Shoes, Wardrobe.Shoes.Count),
            ("Accessory", look => look.Accessory, Wardrobe.Accessories.Count),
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
            ("Brow_color", look => look.BrowColor, Wardrobe.HairColors.Count),
            ("Top_color", look => look.TopColor, Wardrobe.ClothColors.Count),
            ("Bottom_color", look => look.BottomColor, Wardrobe.ClothColors.Count),
            ("Shoe_color", look => look.ShoeColor, Wardrobe.ClothColors.Count),
        ];

        foreach ((string id, Func<Appearance, int> get, int count) in swatches)
        {
            for (int index = 0; index < count; index++)
            {
                Press(editor, $"{id}_{index}");
                get(editor.Look).ShouldBe(index, id);
            }
        }

        foreach (Build build in Enum.GetValues<Build>())
        {
            Press(editor, "Build_" + build);
            editor.Look.Build.ShouldBe(build);
        }

        editor.Look.Child.ShouldBeFalse();
        Appearances.Valid(editor.Look).ShouldBeTrue();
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
        Press(editor, "Top_Previous");
        Press(editor, "Top_Previous");

        creator.Words().ShouldContain(Wardrobe.HairStyles[4]);
        creator.Words().ShouldContain(Wardrobe.Tops[Wardrobe.Tops.Count - 2]);
        editor.Preview.Look.ShouldBe(editor.Look);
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
        Press(creator.Editor, "Top_Next");
        creator.Press("Done");

        Appearance made = done.ShouldHaveSingleItem();
        made.Skin.ShouldBe(7);
        made.Top.ShouldBe(1);
        Appearance.Parse(made.Code).ShouldBe(made);
        await Close(creator);
    }

    /// <summary>Randomize makes a different person each time in the same clothes, accessory and facial hair, and Back leaves without one.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task RandomizeAndBack()
    {
        int left = 0;
        CharacterCreator creator = await Open();
        creator.Back = () => left++;
        Appearance outfit = start with { Top = 6, TopColor = 9, Bottom = 1, BottomColor = 2, Shoes = 3, ShoeColor = 4, Accessory = 2, Beard = 3 };
        creator.Editor.Update(outfit);
        HashSet<string> seen = [];

        for (int press = 0; press < 12; press++)
        {
            creator.Press("Randomize");
            Appearances.Valid(creator.Editor.Look).ShouldBeTrue();
            creator.Editor.Look.Child.ShouldBeFalse();
            Appearance made = creator.Editor.Look;
            made.ShouldBe(outfit with { Head = made.Head, Build = made.Build, Skin = made.Skin, Hair = made.Hair, HairColor = made.HairColor, Eyes = made.Eyes, Brows = made.Brows, BrowColor = made.BrowColor });
            seen.Add(made.Code);
        }

        seen.Count.ShouldBeGreaterThan(8);

        creator.Press("Back");
        left.ShouldBe(1);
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

    /// <summary>The creator fits the game's window.</summary>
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
        panel.GetCombinedMinimumSize().X.ShouldBeLessThanOrEqualTo(480);
        panel.GetCombinedMinimumSize().Y.ShouldBeLessThanOrEqualTo(270);
        new Rect2(0, 0, 480, 270).Encloses(panel.GetGlobalRect()).ShouldBeTrue(panel.GetGlobalRect().ToString());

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

        ((Button)editor.FindChild("Hairstyle_Next", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Hair.ShouldBe(4);

        ((Button)editor.FindChild("Skin_5", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Skin.ShouldBe(5);

        ((Button)editor.FindChild("Build_Slim", true, false)!).GrabFocus();
        editor._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        editor.Look.Build.ShouldBe(Build.Slim);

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

    /// <summary>The wardrobe is opened from the pack at home, and applying sends the look for the host to check.</summary>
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

        menu.Open(MenuPage.Pack);
        menu.Refresh(game.State, player, "");
        menu.Buttons("Change appearance").ShouldHaveSingleItem();
        menu.Buttons("Change look").ShouldBeEmpty();
        menu.Press("Change appearance");
        menu.Refresh(game.State, player, "");

        menu.Page.ShouldBe(MenuPage.Wardrobe);
        menu.Words().ShouldContain("Wardrobe");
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
        menu.Page.ShouldBe(MenuPage.Pack);

        game.Send(player, CommandKind.Customize, text: command.Text);
        player.Appearance.ShouldBe(editor.Look);
        menu.Refresh(game.State, player, "");
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The wardrobe is offered only at home.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeIsAtHome()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        GameMenu menu = new(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        game.Stand(player, new Cell(14, 34));

        menu.Open(MenuPage.Pack);
        menu.Refresh(game.State, player, "");

        menu.Buttons("Change appearance").ShouldBeEmpty();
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

    private void Press(Node root, string name)
    {
        Button button = root.FindChild(name, true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull($"There is no control '{name}'.");
        button.EmitSignal(BaseButton.SignalName.Pressed);
    }
}
