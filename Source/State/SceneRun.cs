namespace Markwardt.TownSim;

/// <summary>A scene being played out: where it is, who is in it and how far it has got.</summary>
internal sealed class SceneRun
{
    /// <summary>Gets or sets the identifier of the scene being played, or one that is made up when none is written.</summary>
    public string Play { get; set; } = "";

    /// <summary>Gets or sets what the scene is for.</summary>
    public SceneKind Kind { get; set; }

    /// <summary>Gets or sets the villager at the heart of it, who speaks first.</summary>
    public string Villager { get; set; } = "";

    /// <summary>Gets or sets the task a task's scene ends.</summary>
    public string Task { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether it is told to one player, who owns it, rather than to everyone present.</summary>
    public bool Personal { get; set; }

    /// <summary>Gets or sets what the task gives the settlement, in words, for the scene to say.</summary>
    public string Result { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether the villager has recipes to show, which the scene says in general words.</summary>
    public bool Lessons { get; set; }

    /// <summary>Gets or sets the notices that go up as the scene says what it has taught or opened: what the recipes are a kind of, the songs, or what a task opens.</summary>
    public List<string> Notices { get; set; } = [];

    /// <summary>Gets or sets the names of the songs the scene teaches, which it says near its end in general words.</summary>
    public List<string> Songs { get; set; } = [];

    /// <summary>Gets or sets the players in it, in the order they stand.</summary>
    public List<string> Players { get; set; } = [];

    /// <summary>Gets or sets the other villagers in it, who have come to stand with the first.</summary>
    public List<string> Cast { get; set; } = [];

    /// <summary>Gets or sets the map it is on.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the column where it began, from which every walk is measured.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the row where it began, from which every walk is measured.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the beats it is told in, with what the engine fills in already in place.</summary>
    public List<BeatInfo> Beats { get; set; } = [];

    /// <summary>Gets or sets the beat it is at, or -1 while everyone is still gathering.</summary>
    public int Step { get; set; } = -1;

    /// <summary>Gets or sets the answer being followed after a question, or -1 outside one.</summary>
    public int Branch { get; set; } = -1;

    /// <summary>Gets or sets the beat of the answer being followed.</summary>
    public int Sub { get; set; }

    /// <summary>Gets or sets the seconds the beat has lasted.</summary>
    public float Clock { get; set; }

    /// <summary>Gets or sets a value indicating whether the beat has begun.</summary>
    public bool Started { get; set; }

    /// <summary>Gets or sets the line last said, which a question after a gesture or a walk keeps on show.</summary>
    public string Said { get; set; } = "";

    /// <summary>Gets or sets who said it.</summary>
    public string Speaker { get; set; } = "";

    /// <summary>Gets or sets what the answers given so far have earned, as the catalog words it.</summary>
    public List<string> Outcomes { get; set; } = [];

    /// <summary>Gets or sets how many answers that warmed the villager the player has given.</summary>
    public int Warm { get; set; }
}
