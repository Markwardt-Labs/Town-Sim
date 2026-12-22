namespace Markwardt.TownSim;

/// <summary>What a player asks the host to do.</summary>
internal enum CommandKind
{
    /// <summary>Walk in a direction (X, Y), or stop; sprinting when Number is not zero.</summary>
    Move,

    /// <summary>Use the held item on a tile (X, Y).</summary>
    Use,

    /// <summary>Interact with a tile (X, Y).</summary>
    Interact,

    /// <summary>Take out what is in the slot in Number, or put it away when it is already in hand.</summary>
    Select,

    /// <summary>Swap the slots in Number and Other.</summary>
    Swap,

    /// <summary>Throw away the slot in Number.</summary>
    Trash,

    /// <summary>Eat the slot in Number.</summary>
    Eat,

    /// <summary>Craft the item in Text.</summary>
    Craft,

    /// <summary>Buy the item in Text from the villager in Target.</summary>
    Buy,

    /// <summary>Sell Other of the slot in Number.</summary>
    Sell,

    /// <summary>Upgrade the tool in the slot in Number.</summary>
    Upgrade,

    /// <summary>Bring materials toward the started plot in Text, from its construction sign: a project, a tent or a better home.</summary>
    Build,

    /// <summary>Answer the villager with Text, which must be one of the answers offered in the conversation.</summary>
    Reply,

    /// <summary>End the talk.</summary>
    EndTalk,

    /// <summary>Report the catch: Number is 1 when the fish was landed.</summary>
    FishDone,

    /// <summary>Say whether a menu is open: Number is 1 when it is.</summary>
    Menu,

    /// <summary>Say Text to the other players.</summary>
    Chat,

    /// <summary>Take what came by post, and mark the letters as read. Heeded from whoever is with the courier.</summary>
    ReadMail,

    /// <summary>Take slot Number of the chest at (X, Y).</summary>
    ChestTake,

    /// <summary>Put inventory slot Number into the chest at (X, Y).</summary>
    ChestPut,

    /// <summary>Buy a farm animal of the kind in Text.</summary>
    BuyAnimal,

    /// <summary>Give slot Number to the collection.</summary>
    Donate,

    /// <summary>Get on or off the horse, or the chosen steam vehicle.</summary>
    Mount,

    /// <summary>Wear the ring, hat, tackle, boots or armor in the slot numbered; -1, -2, -3, -4 and -5 take them off in that order.</summary>
    Equip,

    /// <summary>Takes in the kind of pet named in the text.</summary>
    AdoptPet,

    /// <summary>Gives the shrine what is carried toward the offering named in the text.</summary>
    Offer,

    /// <summary>Takes the skill perk named in the text.</summary>
    ChoosePerk,

    /// <summary>Hand over what the errand of the villager in Text asked for.</summary>
    Errand,

    /// <summary>Once changed to the look numbered; the look is now an appearance, so this does nothing and only stays for the wire.</summary>
    Dress,

    /// <summary>Give the home the floor or wall (named in the text) numbered, which is done at home.</summary>
    Decorate,

    /// <summary>Show the gesture numbered over their head.</summary>
    Emote,

    /// <summary>Send a trade run along the route named in the text.</summary>
    Expedition,

    /// <summary>Gather like stacks together and put the pack below the hotbar in order.</summary>
    Sort,

    /// <summary>Put into the chest at X, Y whatever carried it already holds some of.</summary>
    ChestStack,

    /// <summary>Travel to the waystone at X, Y of the map named in the text.</summary>
    Waystone,

    /// <summary>Ask the villager named in the text, who is being talked to, for their kindness.</summary>
    Kindness,

    /// <summary>Ask the astronomer, who is being talked to, what is coming in the sky.</summary>
    Stargaze,

    /// <summary>Ask the villager named in the text, who is being talked to, to come along, or to head home.</summary>
    Companion,

    /// <summary>Give the villager named in the text, who is being talked to, the keepsake they lost.</summary>
    ReturnKeepsake,

    /// <summary>Have the blacksmith set the gems of the setting named in the text into a tool.</summary>
    Enchant,

    /// <summary>Play the learned song named in the text.</summary>
    PlaySong,

    /// <summary>Write the text on the signpost at X, Y.</summary>
    Write,

    /// <summary>Brew the items named in the text, with commas between, in the cauldron at X, Y.</summary>
    Brew,

    /// <summary>Open the supper service at the tavern.</summary>
    Supper,

    /// <summary>Tint the outfit with the dye named in the text, which must be a colour the settlement has made, or with none when the text is empty.</summary>
    Outfit,

    /// <summary>Hand the tailor, who is being talked to, the dye carried for the sewing circle's commission.</summary>
    Sew,

    /// <summary>Ask everyone to move the world on by the number of parts of the day in the number (one if none is given, and no more than the day has left): it happens once all have agreed. The next morning comes only with everyone in bed.</summary>
    MoveOn,

    /// <summary>Answer the asking to move on: the number is 1 to agree, and 0 to refuse.</summary>
    Vote,

    /// <summary>Lie down in the bed just used: the number is 0 to sleep until the day turns, with the others, or 1 to rest in it, outside the votes.</summary>
    Sleep,

    /// <summary>Change how the character looks to the appearance whose code is the text.</summary>
    Customize,

    /// <summary>Set which parts of the character's look randomizing in the wardrobe keeps, as the flags in the number.</summary>
    Lock,

    /// <summary>Take on the villager named in the text, or the house, at a table game.</summary>
    Challenge,

    /// <summary>Drop a piece down the numbered column of a table game.</summary>
    Drop,

    /// <summary>Play another round of a table game.</summary>
    Rematch,

    /// <summary>Get up from a table game.</summary>
    LeaveTable,

    /// <summary>Play hide and seek with the villager named in the text, who is being talked to.</summary>
    HideAndSeek,

    /// <summary>Send what is held by post to the villager named in the text.</summary>
    SendParcel,

    /// <summary>Send the farmer whose identifier is the target a note in the text, and the stack held if any.</summary>
    SendCargo,

    /// <summary>Name the pet or farm animal whose identifier is the number: the text, or the next name of the host's own when it is empty. Heeded from whoever is at its keeper's counter.</summary>
    Christen,

    /// <summary>Have a villager build the great work or vehicle in Text.</summary>
    Commission,

    /// <summary>Sets the airship's course, named by the text.</summary>
    Steer,

    /// <summary>Go up from the airship's mast to Skyholm.</summary>
    Ascend,

    /// <summary>Sail from a ship at the coast to the island named by the text.</summary>
    Sail,

    /// <summary>Refit the ships at the harbor office.</summary>
    Refit,

    /// <summary>Send a ship on a trade run to the island named by the text.</summary>
    Dispatch,

    /// <summary>Claim the bounty named by the text.</summary>
    Claim,

    /// <summary>Ride the deep lift down to the floor in the number.</summary>
    Lower,

    /// <summary>Ask the islander named by the text to come and live in the valley.</summary>
    Recruit,

    /// <summary>Choose what to get on, named by the text, or the next one when it is empty.</summary>
    PickRide,

    /// <summary>Put the coat or paint in the target on the ride named by the text.</summary>
    Paint,

    /// <summary>Change which table game is being played, before the first move or once a round is over.</summary>
    ChangeGame,

    /// <summary>Give the villager in Text a meal, at the message board.</summary>
    Feed,

    /// <summary>Start construction of the plot in Text, which fences its ground off and puts its sign up: a tent or a villager's home at the message board, any other building at the carpenter. With Other 1 the area's top left corner is the tile at (X, Y), which must be where the player was choosing; otherwise the first free place is taken.</summary>
    Begin,

    /// <summary>Say at the carpenter which building the player will now choose ground for: the project in Text, or "move:" and the project to move one, which may also be said at the construction's own sign. Empty Text gives it up.</summary>
    Plan,

    /// <summary>Move the started construction (a tent included) or standing building of the project in Text to the area whose top left corner is the tile at (X, Y), where the player was choosing.</summary>
    Relocate,

    /// <summary>Ask the villager being talked to, in Text, for the personal task that would have them know the player better, or, once asked, hand over what it wants, which raises how well they know the player and begins an event for that player alone.</summary>
    Personal,

    /// <summary>Put some of what the player carries into the construction in Text: the item in Target, or "gold" for the purse, Number of it, or as much as it needs if Number is 0.</summary>
    Deposit,

    /// <summary>Give the villager in Text what they ask before their home is raised, from the pack: Number of it, or as many as are wanted if Number is 0. Needs the message board.</summary>
    Provide,

    /// <summary>Begin the next scene of the personal story of the villager being talked to, named in Text, once the player is close enough, the hour and the place suit it and nothing else is under way.</summary>
    Arc,

    /// <summary>Begin the event of the finished task in Text with the villager being talked to; it starts only when every player who is not resting is by them.</summary>
    Tell,

    /// <summary>Choose, with the number 1 or 0, whether a meal that would not be a better one is left uneaten while the day's meal is at work.</summary>
    KeepMeal,

    /// <summary>Put the combat attire on or take it off, which does nothing before the first fight and is refused in a fight, where it stays on.</summary>
    Arm,

    /// <summary>Do something about the ties and gossip of the villager being talked to: Text is a verb and what it is for, as the offers list it.</summary>
    Folk,

    /// <summary>Join the occasion in Text, or hear how a missed one went ("recap:" and its identifier), with the villager being talked to, who hosts it.</summary>
    Occasion,

    /// <summary>Do something about the crew at the message board: the text is the verb with its identifiers after colons: "role:" with a role or nothing, "start:" with a project, "give:" with a project and a step (the item in Target and how many in Number, or all that is lacking when 0) or "hire:" with a project and a step.</summary>
    Crew,

    /// <summary>Take the ferry or caravan at the stop being looked at to the stop in Text, with every player waiting at it who is near.</summary>
    Ride,

    /// <summary>Wait at the stop being looked at to be taken along when someone rides, or stop waiting: the number is 1 to wait.</summary>
    Wait,

    /// <summary>Hand the keeper of the stop being looked at what they asked for.</summary>
    Deliver,

    /// <summary>Take up or fill a notice on the board.</summary>
    Notice,
    /// <summary>Build the room level named in Text onto the home.</summary>
    Room,

    /// <summary>Have the smith reroll the enchantment on the tool named in Text.</summary>
    Reforge,

    /// <summary>Cook the best meal the pack and the station nearby allow, for the day.</summary>
    Prep,

    /// <summary>Mark the chest being looked at with the item held.</summary>
    Label,

    /// <summary>Have the vault being looked at draw in what suits it from the chests near.</summary>
    Gather,


    /// <summary>Begin, with the number 1, or end, with 0, holding the weapon in hand: a charge for its special, or a shield raised.</summary>
    Charge,

    /// <summary>Roll a short way in the direction (X, Y), or the way facing when that is nothing, through blows.</summary>
    Roll,

    /// <summary>Give the companion who is along an order: 0 follow and fight, 1 attack at range, 2 hold fire, 3 stay.</summary>
    Order,

    /// <summary>Set whether the wardrobe keeps to what suits the character's body: the number is 1 to keep to it, 0 to offer everything.</summary>
    Match,
}
