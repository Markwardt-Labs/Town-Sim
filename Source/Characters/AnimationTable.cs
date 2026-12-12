namespace Markwardt.TownSim;

/// <summary>The fixed list of animations every character has.</summary>
internal sealed class AnimationTable
{
    /// <summary>Gets the animations, in catalog order. One-shot animations are stretched by the game to the time an action takes, so their rate only says how brisk the motion is meant to be.</summary>
    public IReadOnlyList<AnimationInfo> All { get; } =
    [
        Make("idle", 6, 3f, true),
        Make("walk", 4, 7f, true),
        Make("sprint", 6, 12f, true),
        Make("hoe", 5, 10f, false, 1.3f, 1f, 0.5f, 0.6f, 1.4f),
        Make("water", 4, 8f, false),
        Make("axe", 5, 10f, false, 1.3f, 1f, 0.5f, 0.6f, 1.4f),
        Make("pickaxe", 5, 10f, false, 1.3f, 1f, 0.5f, 0.6f, 1.4f),
        Make("slash_a", 5, 12f, false, 0.9f, 0.8f, 0.5f, 0.6f, 1.2f),
        Make("slash_b", 5, 12f, false, 0.9f, 0.8f, 0.5f, 0.6f, 1.2f),
        Make("thrust", 4, 12f, false, 1.2f, 0.8f, 0.5f, 1f),
        Make("hammer", 5, 8f, false, 1.4f, 1.2f, 0.5f, 0.6f, 1.5f),
        Make("bow", 4, 8f, false, 1f, 1.5f, 0.5f, 1.2f),
        Make("net", 4, 10f, false),
        Make("cast", 4, 8f, false),
        Make("wait", 2, 2f, true),
        Make("reel", 4, 8f, true),
        Make("catch", 3, 6f, false),
        Make("eat", 4, 6f, false),
        Make("use", 3, 10f, false),
        Make("pickup", 3, 8f, false),
        Make("play", 4, 6f, true),
        Make("gift", 3, 6f, false),
        Make("hurt", 2, 8f, false),
        Make("down", 2, 2f, true),
        Make("sleep", 2, 1f, true),
        Make("swim", 4, 6f, true),
        Make("soak", 2, 1f, true),
        Make("ride", 4, 8f, true),
        Make("wave", 4, 6f, true),
        Make("cheer", 4, 6f, true),
        Make("sit", 4, 1.5f, true),
        Make("dine", 6, 3f, true),
        Make("perform", 4, 6f, true),
        Make("roast", 4, 3f, true),
    ];

    /// <summary>Finds an animation by name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The animation, or null when there is none of that name.</returns>
    public AnimationInfo? Find(string name)
        => All.FirstOrDefault(a => a.Name == name);

    private static AnimationInfo Make(string name, int frames, float fps, bool loops, params float[] beats)
        => new() { Name = name, Frames = frames, Fps = fps, Loops = loops, Beats = beats.Length == 0 ? null : beats };
}
