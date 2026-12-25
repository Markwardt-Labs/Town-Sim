namespace Markwardt.TownSim;

/// <summary>What a character is doing as far as how it is drawn goes, from which the animation to play follows.</summary>
internal readonly record struct ActorStatus
{
    /// <summary>Gets what they are busy with.</summary>
    public PlayerActivity Activity { get; init; }

    /// <summary>Gets the item in their hand, or null.</summary>
    public string? Held { get; init; }

    /// <summary>Gets a value indicating whether they walk.</summary>
    public bool Moving { get; init; }

    /// <summary>Gets a value indicating whether they go at a run as their everyday gait, as a player does.</summary>
    public bool Runs { get; init; }

    /// <summary>Gets a value indicating whether they hurry faster than their everyday gait.</summary>
    public bool Sprinting { get; init; }

    /// <summary>Gets the map they are on.</summary>
    public string Map { get; init; }

    /// <summary>Gets a value indicating whether they are on horseback or aboard a vehicle.</summary>
    public bool Mounted { get; init; }

    /// <summary>Gets the steam vehicle they are aboard, or null on horseback or on foot.</summary>
    public string? Driving { get; init; }

    /// <summary>Gets the coat or paint of what they are aboard, empty or null for the usual.</summary>
    public string? RidePaint { get; init; }

    /// <summary>Gets a value indicating whether they are sitting in the rowboat.</summary>
    public bool Afloat { get; init; }

    /// <summary>Gets a value indicating whether they have just been hit.</summary>
    public bool Hurt { get; init; }

    /// <summary>Gets the seconds left of a dodge, or 0 when they are not dodging.</summary>
    public float Rolling { get; init; }

    /// <summary>Gets a value indicating whether a shield is held up.</summary>
    public bool Guarding { get; init; }

    /// <summary>Gets a value indicating whether a weapon's special is being charged.</summary>
    public bool Charging { get; init; }

    /// <summary>Gets the gesture they are making while carrying on as usual.</summary>
    public PlayerAct Act { get; init; }

    /// <summary>Gets how many swings they have made, which tells one stroke of a sword from the next.</summary>
    public int Swings { get; init; }

    /// <summary>Gets the waving or cheering they were asked for, or null.</summary>
    public string? Gesture { get; init; }

    /// <summary>Gets a value indicating whether what they sat down for is in front of them, which they eat.</summary>
    public bool Dining { get; init; }

    /// <summary>Gets how many pixels a seat holds them up off the ground.</summary>
    public float Lift { get; init; }

    /// <summary>Gets a value indicating whether the seat they took is one to lie in.</summary>
    public bool Reclining { get; init; }

    /// <summary>Gets a value indicating whether they sleep in a bed, which shows no more of them than their head on its pillow.</summary>
    public bool Tucked { get; init; }

    /// <summary>Gets a value indicating whether what they are taking is a drink, which is tipped back from a mug rather than eaten.</summary>
    public bool Drinking { get; init; }

    /// <summary>Gets a value indicating whether what they hold is carried over the head while they stand or move about.</summary>
    public bool Carries { get; init; }

    /// <summary>Gets a value indicating whether they are seated, as a diner at a table is.</summary>
    public bool Seated { get; init; }

    /// <summary>Gets a value indicating whether they glance around now and then while standing still, as a villager does.</summary>
    public bool Fidgets { get; init; }

    /// <summary>Gets the item they have just caught or been given, which is held up over their head while they celebrate, or null.</summary>
    public string? Prize { get; init; }

    /// <summary>Gets whether a float of their own is out on the water, so that the rod is drawn without one and its line is drawn to the float.</summary>
    public bool Tethered { get; init; }

    /// <summary>Gets the seconds left of what they are doing, which a movement played once is stretched over.</summary>
    public float Seconds { get; init; }

    /// <summary>Gets the kind of tool or weapon held, which is the start of its name.</summary>
    /// <summary>Gets how a weapon is swung when its class says, or null for what the tool's own name says.</summary>
    public string? Style { get; init; }

    public string Tool
        => Held is null ? "" : (Held.IndexOf('_') is int cut and >= 0 ? Held[..cut] : Held) switch { "watering" => "watering_can", "war" => "war_hammer", "obsidian" => "obsidian_blade", string first => first };

    /// <summary>Gets the name of the animation that shows all of this.</summary>
    public string Animation
        => Activity switch
        {
            PlayerActivity.Downed => "down",
            PlayerActivity.Soaking => "soak",
            PlayerActivity.Sleeping => "sleep",
            PlayerActivity.Sitting when !Hurt => Reclining ? "sleep" : Act == PlayerAct.Eating && !Drinking ? "dine" : "sit",
            _ when Hurt => "hurt",
            _ when Mounted => "ride",
            // A rower stays in their seat while the boat goes, whatever their hands were doing.
            PlayerActivity.Idle when Afloat && (Moving || (Act == PlayerAct.None && Gesture is null)) => "sit",
            _ when Seated => Dining ? "dine" : "sit",
            _ when Rolling > 0 => "dodge",
            PlayerActivity.Swinging => Swing,
            PlayerActivity.Casting => "wait",
            PlayerActivity.Reeling => "reel",
            _ when Guarding => Moving ? "guard_walk" : "guard",
            _ when Charging => Moving ? Charge + "_walk" : Charge,
            // Walking off takes over from whatever the hands were doing, so nobody glides.
            _ when Moving => Map == "reef" ? "swim" : Sprinting ? "sprint" : Runs ? "run" : "walk",
            _ when Act != PlayerAct.None => Acting,
            _ when Gesture is not null => Gesture,
            _ => "idle",
        };

    private string Swing
        => Style ?? Tool switch
        {
            "hoe" => "hoe",
            "watering_can" => "water",
            "axe" => "axe",
            "pickaxe" => "pickaxe",
            "sword" or "gladius" or "khopesh" or "obsidian_blade" => "slash",
            "spear" => "thrust",
            "war_hammer" => "hammer",
            "net" => "net",
            "bow" => "bow",
            _ => "use",
        };

    // A charge is held the way the weapon is swung.
    private string Charge
        => Swing is "thrust" or "bow" or "staff" or "crossbow" ? "charge_" + Swing : "charge";

    private string Acting
        => Act switch
        {
            PlayerAct.Eating => Drinking ? "drink" : "eat",
            PlayerAct.Gathering => "pickup",
            PlayerAct.Playing => "play",
            PlayerAct.Performing => "perform",
            PlayerAct.Roasting => "roast",
            PlayerAct.Painting => "paint",
            PlayerAct.Gifting => "gift",
            PlayerAct.Catching => "catch",
            PlayerAct.Using when Held == "gold_pan" => "pan",
            _ => "use",
        };
}
