namespace Markwardt.TownSim;

/// <summary>The pages of the game menu.</summary>
internal enum MenuPage
{
    /// <summary>The inventory.</summary>
    Pack,

    /// <summary>The player's own character: who they are, how they look and what they are good at.</summary>
    Self,

    /// <summary>Neighbors, goals and mail.</summary>
    Journal,

    /// <summary>The page that lists each neighbor who lives here, with how they feel about the player.</summary>
    People,

    /// <summary>The festivals and birthdays ahead.</summary>
    Calendar,

    /// <summary>A picture of the area.</summary>
    Map,

    /// <summary>A villager's shop.</summary>
    Shop,

    /// <summary>The request board.</summary>
    Board,

    /// <summary>The town hall: how the town stands and what has happened in it.</summary>
    Town,

    /// <summary>One task from the board: what it wants, and the putting of it in.</summary>
    Task,

    /// <summary>The box outside a neighbor's home, where their daily meal is left.</summary>
    Supplies,

    /// <summary>The courier's post.</summary>
    Post,

    /// <summary>A chest.</summary>
    Chest,

    /// <summary>The pause page.</summary>
    Pause,

    /// <summary>The page where the host lets other players join and sends them away.</summary>
    Multiplayer,

    /// <summary>The settings, as the title screen has them.</summary>
    Settings,

    /// <summary>The page that asks where to go once the game is saved.</summary>
    Leave,

    /// <summary>The page that asks which part of the day to ask everyone to move on to, opened by a click on the time of day or the key for it.</summary>
    MoveOn,

    /// <summary>The page that asks whether to agree to another player's asking to move the day on.</summary>
    Agree,

    /// <summary>The page at a bed that asks whether to sleep until the next day or only rest.</summary>
    Bed,

    /// <summary>The shrine's offerings.</summary>
    Shrine,

    /// <summary>A villager's errand.</summary>
    Errand,

    /// <summary>The routes a trade run can take.</summary>
    Expedition,

    /// <summary>Where a waystone can carry you.</summary>
    Travel,

    /// <summary>The note out of a bottle.</summary>
    Bottle,

    /// <summary>The songs learned, to be played.</summary>
    Songs,

    /// <summary>Writing on a signpost.</summary>
    Sign,

    /// <summary>Filling a cauldron.</summary>
    Cauldron,

    /// <summary>Choosing how the character looks.</summary>
    Wardrobe,

    /// <summary>A hung painting, looked at closely.</summary>
    Painting,

    /// <summary>The airship's chart, where her course is set.</summary>
    Voyage,

    /// <summary>The sea chart of a ship at the coast, where an island to sail to is chosen.</summary>
    Chart,

    /// <summary>The deep lift, where a floor of the mine already reached is chosen.</summary>
    Lift,

    /// <summary>The talk with an island's resident, who can be asked to stay and then sells or helps.</summary>
    Resident,

    /// <summary>The workshop's great works and vehicles.</summary>
    Workshop,

    /// <summary>A construction sign, where materials are brought.</summary>
    Site,

    /// <summary>A ferry landing or caravan wagon, where a ride to another stop is taken.</summary>
    Stop,


    /// <summary>The recipes made at a crafting station, a panel of its own.</summary>
    Craft,

    /// <summary>What a blocked way or an island's camp still wants, shown when a try at it falls short.</summary>
    Needs,

    /// <summary>What something says when it is looked at, such as a vane or an idle machine.</summary>
    Reading,
}
