namespace Markwardt.TownSim;

/// <summary>Tests that everything a character can be doing has an animation the painter knows.</summary>
internal sealed class ActorAnimationCoverageTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Whatever a player can be doing maps to an animation the painter draws.</summary>
    [Test]
    public void EveryStateMapsToAnExistingAnimation()
    {
        CharacterPainter painter = new();
        string[] helds = [null!, "hoe", "watering_can", "axe", "pickaxe", "sword", "sword_2", "gladius", "khopesh", "obsidian_blade", "spear", "war_hammer", "net", "bow", "rod", "rod_2", "snowball", "bread", "parsnip_seeds"];
        string?[] gestures = [null, "wave", "cheer", "alarm"];
        int checkedCount = 0;

        foreach (PlayerActivity activity in Enum.GetValues<PlayerActivity>())
        {
            foreach (PlayerAct act in Enum.GetValues<PlayerAct>())
            {
                foreach (string? held in helds)
                {
                    foreach (string map in new[] { "settlement", "reef" })
                    {
                        foreach ((bool moving, bool mounted, bool hurt) in new[] { (false, false, false), (true, false, false), (false, true, false), (false, false, true), (true, true, true) })
                        {
                            foreach (string? gesture in gestures)
                            {
                                foreach (int swings in new[] { 1, 2 })
                                {
                                    string animation = new ActorStatus { Activity = activity, Act = act, Held = held, Map = map, Moving = moving, Mounted = mounted, Hurt = hurt, Gesture = gesture, Swings = swings }.Animation;
                                    painter.Find(animation).ShouldNotBeNull(animation);
                                    checkedCount++;
                                }
                            }
                        }
                    }
                }
            }
        }

        checkedCount.ShouldBeGreaterThan(1000);
    }
}
