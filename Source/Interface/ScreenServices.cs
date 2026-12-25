namespace Markwardt.TownSim;

/// <summary>What the screens of a running game draw on.</summary>
internal sealed record ScreenServices
{
    /// <summary>Gets the sprites.</summary>
    public required IArt Art { get; init; }

    /// <summary>Gets the pictures of characters.</summary>
    public required ICharacterArt Characters { get; init; }

    /// <summary>Gets the content.</summary>
    public required ICatalog Catalog { get; init; }

    /// <summary>Gets the sums of speech bubbles.</summary>
    public required IBubbleLayout Bubbles { get; init; }

    /// <summary>Gets the widgets.</summary>
    public required IUiKit Ui { get; init; }

    /// <summary>Gets the sound.</summary>
    public required ISoundBank Sounds { get; init; }

    /// <summary>Gets the prices.</summary>
    public required IEconomy Economy { get; init; }

    /// <summary>Gets the farm animals' rules, for how many fit.</summary>
    public required IRanch Ranch { get; init; }

    /// <summary>Gets the rules of the trade ships, for why one cannot be sent.</summary>
    public required IFleet Fleet { get; init; }

    /// <summary>Gets the pet rules, for their prices.</summary>
    public required IPets Pets { get; init; }

    /// <summary>Gets the shrine's rules, for how far each offering has come.</summary>
    public required IShrine Shrine { get; init; }

    /// <summary>Gets the errand rules, for which are open.</summary>
    public required IErrands Errands { get; init; }

    /// <summary>Gets the rules of favors, for which may be asked.</summary>
    public required INeighbors Neighbors { get; init; }

    /// <summary>Gets the rules of the ties between villagers, for what a talk can do about them.</summary>
    public required IBonds Bonds { get; init; }

    /// <summary>Gets the hours and occasions, for what can be joined.</summary>
    public required ITimetable Timetable { get; init; }

    /// <summary>Gets the merchant's calendar.</summary>
    public required IMerchant Merchant { get; init; }

    /// <summary>Gets the rules of brewing, for what may go in a cauldron.</summary>
    public required IAlchemy Alchemy { get; init; }

    /// <summary>Gets the keeping of slimes, for the room in the hutch.</summary>
    public required IHutch Hutch { get; init; }

    /// <summary>Gets the supper service, for its rank and whether it can open.</summary>
    public required ISupper Supper { get; init; }

    /// <summary>Gets the rules of things set on show, for what a tank can house.</summary>
    public required IDisplays Displays { get; init; }

    /// <summary>Gets the progression, for goals.</summary>
    public required ISettlement Settlement { get; init; }

    /// <summary>Gets this machine's settings, which remember what a player chose for their character.</summary>
    public required ISettingsStore Preferences { get; init; }

    /// <summary>Gets the keys and buttons that do things.</summary>
    public IControls Controls { get; init; } = new Controls();

    /// <summary>Gets how the game's window sits on the display.</summary>
    public IDisplayMode DisplayMode { get; init; } = new DisplayMode();
}
