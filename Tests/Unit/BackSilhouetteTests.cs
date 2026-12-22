namespace Markwardt.TownSim;

/// <summary>Tests that in profile the back of every body is one straight line, whatever the stride or lean, so that no hip or pelvis sticks out behind the shoulder blades.</summary>
internal sealed class BackSilhouetteTests(Node testScene) : TestClass(testScene)
{
    private readonly PoseBook poses = new();
    private readonly HeadBook heads = new();
    private readonly TopPainter tops = new();
    private readonly LegPainter legs = new();
    private readonly OverPainter overs = new();

    /// <summary>The back of the cloth, from the shoulder blades down to the belt, is the same column in every frame of every gait, on both bodies, grown and child, in every outfit.</summary>
    [Test]
    public void TheBackOfTheTorsoIsStraightInEveryGait()
    {
        foreach (Scene scene in Scenes())
        {
            Layer torso = tops.Torso(scene);
            int belt = scene.TorsoTop + scene.TorsoRows - 1;
            int shoulder = BackOf(torso, scene.TorsoTop + 1);

            for (int y = scene.TorsoTop + 2; y <= belt; y++)
            {
                BackOf(torso, y).ShouldBe(shoulder, $"{Describe(scene)} row {y}");
            }
        }
    }

    /// <summary>A top that hangs below the belt, a dress and a skirt never reach back past the line of the back by more than the one column of a hem's flare.</summary>
    [Test]
    public void HemsAndSkirtsStayWithinAColumnOfTheBack()
    {
        foreach (Scene scene in Scenes())
        {
            int shoulder = BackOf(tops.Torso(scene), scene.TorsoTop + 1);

            foreach (Layer? layer in new[] { tops.Torso(scene), legs.Skirt(scene) })
            {
                for (int y = scene.TorsoTop + 1; layer is not null && y <= scene.TorsoTop + scene.TorsoRows + 4; y++)
                {
                    int back = BackOf(layer, y);

                    if (back != int.MaxValue)
                    {
                        back.ShouldBeGreaterThanOrEqualTo(shoulder - 1, $"{Describe(scene)} row {y}");
                    }
                }
            }
        }
    }

    /// <summary>Waistcoats, aprons, coats, ponchos and the like lie within the back of the torso in every gait; only a cape, cloak or shawl is draped behind it.</summary>
    [Test]
    public void GarmentsOverTheTopDoNotReachBehindTheBack()
    {
        foreach (Scene scene in Scenes().Where(scene => scene.Clothes.Over is not (Overwear.None or Overwear.Cape or Overwear.Cloak or Overwear.Shawl)))
        {
            int shoulder = BackOf(tops.Torso(scene), scene.TorsoTop + 1);
            Layer over = overs.Paint(scene)!;

            for (int y = scene.TorsoTop + 1; y <= scene.TorsoTop + scene.TorsoRows - 1; y++)
            {
                BackOf(over, y).ShouldBeGreaterThanOrEqualTo(shoulder, $"{Describe(scene)} row {y}");
            }
        }
    }

    /// <summary>Every gait stands upright in profile with the head over the torso, and no swinging, pumping or carrying arm reaches behind the back, any of which reads as a hunched back.</summary>
    [Test]
    public void EveryGaitStandsUprightWithItsArmsWithinTheBack()
    {
        ArmPainter arms = new(tops);

        foreach (Scene scene in Scenes())
        {
            scene.Lean.ShouldBe(0, Describe(scene));
            scene.HeadX.ShouldBe(0, Describe(scene));

            int back = BackOf(tops.Torso(scene), scene.TorsoTop + 1);
            Layer arm = arms.Arm(scene, true, false);

            for (int y = scene.TorsoTop - 1; y <= scene.TorsoTop + scene.TorsoRows + 1; y++)
            {
                BackOf(arm, y).ShouldBeGreaterThanOrEqualTo(back - (y <= scene.TorsoTop ? 1 : 0), $"{Describe(scene)} row {y}");
            }
        }
    }

    private static string Describe(Scene scene)
        => $"{scene.Appearance.Body}{(scene.Appearance.Child ? " child" : "")} {Wardrobe.Outfits[scene.Appearance.Outfit].Name} [{ChoiceCases.Name(Wardrobe.Outfits[scene.Appearance.Outfit], scene.Appearance.OutfitChoices)}] {scene.Pose.Mode} lean {scene.Lean} dy {scene.Dy}";

    private static int BackOf(Layer layer, int y)
        => Enumerable.Range(-2, 20).Where(x => layer.Has(x, y)).DefaultIfEmpty(int.MaxValue).Min();

    private IEnumerable<Scene> Scenes()
    {
        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            foreach (bool child in (bool[])[false, true])
            {
                for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
                {
                    OutfitInfo info = Wardrobe.Outfits[outfit];

                    foreach (Choices choices in ChoiceCases.Of(info))
                    {
                        Appearance look = new Appearance() with { Body = body, Child = child, Hair = 0, Outfit = outfit, OutfitChoices = choices, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };
                        Rig rig = Rig.For(look);
                        Palette palette = new(look);

                        foreach (string animation in (string[])["idle", "walk", "run", "sprint", "carry_walk", "carry_run", "carry_sprint"])
                        {
                            foreach (Pose pose in poses.Frames(animation)!)
                            {
                                yield return new Scene(look, rig, palette, pose, Facing.Side, heads);
                            }
                        }
                    }
                }
            }
        }
    }
}
