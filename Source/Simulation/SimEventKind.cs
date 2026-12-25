namespace Markwardt.TownSim;

/// <summary>What happened that players should see or hear.</summary>
internal enum SimEventKind
{
    /// <summary>A sound, named by Text.</summary>
    Sound,

    /// <summary>A short message for one player or all.</summary>
    Toast,

    /// <summary>A banner for everyone.</summary>
    Announce,

    /// <summary>What a player said.</summary>
    Chat,

    /// <summary>A visual effect, named by Text, at (X, Y).</summary>
    Effect,

    /// <summary>Open the shop of the villager in Text.</summary>
    OpenShop,

    /// <summary>Open the message board.</summary>
    OpenBoard,

    /// <summary>Open the page of the town's standing, chronicle and villagers.</summary>
    OpenTown,

    /// <summary>Open the chest at (X, Y).</summary>
    OpenChest,

    /// <summary>Open the crafting of the station in Text: workbench, furnace or campfire.</summary>
    OpenCrafting,

    /// <summary>A fish bit: Text is the fish and Value its difficulty.</summary>
    FishBite,

    /// <summary>A new day began.</summary>
    DayStarted,

    /// <summary>The player opens the shrine's offerings.</summary>
    OpenShrine,

    /// <summary>A gesture over a player's head: Text is the player and Value which gesture.</summary>
    Emote,

    /// <summary>Choose where the waystone at (X, Y) leads.</summary>
    OpenWaystone,

    /// <summary>Show a player the note from a bottle; X is which of the catalog's notes it is.</summary>
    OpenBottle,

    /// <summary>Open the writing page for the signpost at X, Y.</summary>
    OpenSign,

    /// <summary>Choose what goes into the cauldron at (X, Y).</summary>
    OpenCauldron,

    /// <summary>The day moved on to another part: Value is the phase and Text its name.</summary>
    PhaseChanged,

    /// <summary>A chat line was refused for coming too fast: Text is what was typed, for its sender to send again.</summary>
    ChatHeld,

    /// <summary>Look closely at a hung painting: Text is which picture it is.</summary>
    OpenPainting,

    /// <summary>Open the workshop's great works and vehicles.</summary>
    OpenWorkshop,

    /// <summary>Open the construction sign of the plot in Text.</summary>
    OpenSite,

    /// <summary>Starts the player choosing where a construction goes: Text is the plot, or move: and the plot to move it.</summary>
    Place,

    /// <summary>Opens the airship's chart for the player.</summary>
    OpenVoyage,

    /// <summary>Opens the sea chart of a moored ship, where an island to sail to is chosen.</summary>
    OpenChart,

    /// <summary>Open the deep lift's floors.</summary>
    OpenLift,

    /// <summary>Opens the talk with an island's resident, named by the text.</summary>
    OpenResident,

    /// <summary>Opens the choice between sleeping and resting in the bed.</summary>
    OpenBed,

    /// <summary>Opens the box outside a neighbor's home, whose id is in Text.</summary>
    OpenSupplies,

    /// <summary>Asks the player to agree to moving the day on: Text is who asked and Value how many parts of the day.</summary>
    AskMoveOn,

    /// <summary>The asking to move the day on is over, agreed or not.</summary>
    MoveOnEnded,

    /// <summary>A small notice at the top of the screen of what the player has just learned, named by Text.</summary>
    Learned,

    /// <summary>Open the page of a ferry or caravan stop.</summary>
    OpenStop,

    /// <summary>Open the page of what a blocked way or an island's camp still wants.</summary>
    OpenNeeds,

    /// <summary>Open a page of what something says: Text is its name, then a fact to a line.</summary>
    OpenReading,

    /// <summary>What a player just tried in the world was refused: Text is why, in a few words, shown to them for a moment.</summary>
    Refused,

    /// <summary>Something has gone wrong with the game itself that everyone playing should know while it still runs, such as a save that could not be written: Text says what, shown for a moment.</summary>
    Trouble,
}
