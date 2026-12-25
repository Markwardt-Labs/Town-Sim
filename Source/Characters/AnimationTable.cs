namespace Markwardt.TownSim;

/// <summary>The fixed list of animations every character has.</summary>
internal sealed class AnimationTable
{
    /// <summary>Gets the animations, in catalog order. One-shot animations are stretched by the game to the time an action takes, so their rate only says how brisk the motion is meant to be.</summary>
    public IReadOnlyList<AnimationInfo> All { get; } =
    [
        Make("idle", 6, 3f, true),
        Make("walk", 4, 7f, true),
        Make("run", 10, 10f / 0.66f, true, 90f, 60f, 80f, 40f, 60f, 90f, 60f, 80f, 40f, 60f),
        Make("sprint", 6, 12f, true),
        Make("carry_idle", 6, 3f, true),
        Make("carry_walk", 4, 7f, true),
        Make("carry_run", 10, 10f / 0.66f, true, 90f, 60f, 80f, 40f, 60f, 90f, 60f, 80f, 40f, 60f),
        Make("carry_sprint", 6, 12f, true),
        Make("hoe", 5, 10f, false, 1f, 0.4f, 0.4f, 0.8f, 2f),
        Make("water", 4, 8f, false, 75f, 100f, 250f, 250f),
        Make("axe", 5, 10f, false, 1f, 0.4f, 0.4f, 0.8f, 2f),
        Make("pickaxe", 5, 10f, false, 1f, 0.4f, 0.4f, 0.8f, 2f),
        Make("slash", 6, 12f, false, 55f, 45f, 25f, 25f, 25f, 65f),
        Make("thrust", 4, 12f, false, 1.2f, 0.4f, 0.6f, 1.3f),
        Make("hammer", 6, 8f, false, 110f, 90f, 50f, 50f, 50f, 180f),
        Make("bow", 4, 8f, false, 1f, 1.5f, 0.5f, 1.2f),
        Make("staff", 4, 8f, false, 1f, 1.5f, 0.5f, 1.2f),
        Make("crossbow", 4, 8f, false, 1f, 1.5f, 0.5f, 1.2f),
        Make("bash", 4, 10f, false, 1f, 0.6f, 1.6f, 0.8f),
        Make("dodge", 3, 9f, false, 1f, 1.5f, 1f),
        Make("guard", 1, 1f, true),
        Make("guard_walk", 4, 7f, true),
        Make("charge", 1, 1f, true),
        Make("charge_walk", 4, 7f, true),
        Make("charge_thrust", 1, 1f, true),
        Make("charge_thrust_walk", 4, 7f, true),
        Make("charge_bow", 1, 1f, true),
        Make("charge_bow_walk", 4, 7f, true),
        Make("charge_staff", 1, 1f, true),
        Make("charge_staff_walk", 4, 7f, true),
        Make("charge_crossbow", 1, 1f, true),
        Make("charge_crossbow_walk", 4, 7f, true),
        Make("net", 4, 10f, false, 1f, 0.6f, 1.4f, 1f),
        Make("cast", 4, 8f, false, 1.5f, 0.6f, 0.8f, 1.1f),
        Make("wait", 2, 2f, true),
        Make("reel", 4, 8f, true),
        Make("catch", 3, 6f, false),
        Make("eat", 7, 3.5f, false, 250f, 400f, 400f, 250f, 250f, 250f, 250f),
        Make("use", 3, 10f, false),
        Make("pickup", 4, 10f, false),
        Make("play", 4, 6f, true),
        Make("gift", 3, 6f, false),
        Make("hurt", 2, 8f, false),
        Make("down", 2, 2f, true),
        Make("fall", 3, 10f / 3f, false, 300f, 200f, 400f),
        Make("pan", 4, 8f, true),
        Make("drink", 10, 10f / 2.05f, false, 250f, 150f, 250f, 200f, 250f, 200f, 250f, 200f, 250f, 50f),
        Make("laugh", 2, 6f, true),
        Make("sleep", 2, 1f, true),
        Make("swim", 4, 6f, true),
        Make("soak", 2, 1f, true),
        Make("ride", 4, 8f, true),
        Make("wave", 4, 6f, true),
        Make("cheer", 4, 6f, true),
        Make("angel", 4, 5f, true),
        Make("alarm", 4, 8f, true),
        Make("sit", 4, 1.5f, true),
        Make("dine", 6, 3f, true),
        Make("perform", 4, 6f, true),
        Make("roast", 4, 3f, true),
        Make("paint", 4, 3f, true),
    ];

    /// <summary>Finds an animation by name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The animation, or null when there is none of that name.</returns>
    public AnimationInfo? Find(string name)
        => All.FirstOrDefault(a => a.Name == name);

    private static AnimationInfo Make(string name, int frames, float fps, bool loops, params float[] beats)
        => new() { Name = name, Frames = frames, Fps = fps, Loops = loops, Beats = beats.Length == 0 ? null : beats };
}
