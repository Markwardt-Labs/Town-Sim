namespace Markwardt.TownSim;

/// <summary>One player's character, which is kept with the save also while they are away.</summary>
internal sealed partial class PlayerState : IPlaced
{
    private Attires? attires;
    private Appearance? shown;
    private (Attires Attires, AttireKind Worn, bool Helmet) shownFor;

    /// <summary>Gets or sets the identifier, which is the lower-case name.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets which of the eight looks of earlier versions was worn; only read to dress a character from an old save.</summary>
    public int Look { get; set; }

    /// <summary>Gets or sets the three attires of the character, which share everything but the outfit, hairstyle and helmet.</summary>
    public Attires Attires
    {
        get => attires ?? Attires.Dressed(Appearances.Plain);
        set => attires = value;
    }

    /// <summary>Gets or sets the attire being worn, which the host sets every step: the combat attire when chosen or when fighting, otherwise warm or cold by the weather where they are.</summary>
    public AttireKind Worn { get; set; }

    /// <summary>Gets or sets a value indicating whether the cold attire has been worn yet, before which it is neither shown nor customized.</summary>
    public bool ColdKnown { get; set; }

    /// <summary>Gets or sets a value indicating whether there has been a fight yet, before which the combat attire is neither shown nor customized and cannot be put on.</summary>
    public bool CombatKnown { get; set; }

    /// <summary>Gets the attires that have been worn at least once, the warm one always among them.</summary>
    [JsonIgnore]
    public IReadOnlyList<AttireKind> Known
        => [AttireKind.Warm, .. (ColdKnown ? new[] { AttireKind.Cold } : []), .. (CombatKnown ? new[] { AttireKind.Combat } : [])];

    /// <summary>Gets or sets a value indicating whether the player has chosen to wear the combat attire, which they may only change out of a fight.</summary>
    public bool Armed { get; set; }

    /// <summary>Gets or sets the seconds left before a fight is over: it is topped up while an enemy is near or a blow is taken, and the combat attire is locked on until it runs out.</summary>
    public float FightSeconds { get; set; }

    /// <summary>Gets a value indicating whether they are in a fight.</summary>
    [JsonIgnore]
    public bool Fighting => FightSeconds > 0;

    /// <summary>Gets a value indicating whether the helmet of the combat attire is on: worn always in that mode, otherwise only in a fight.</summary>
    [JsonIgnore]
    public bool HelmetOn => Worn == AttireKind.Combat && (Attires.Mode == HelmetMode.Always || Fighting);

    /// <summary>Gets or sets how the character looks now, which is the attire they wear. Setting it dresses all three attires from that look, which is worn as the warm one.</summary>
    [JsonIgnore]
    public Appearance Appearance
    {
        get
        {
            (Attires, AttireKind, bool) key = (Attires, Worn, HelmetOn);

            if (shown is null || !ReferenceEquals(shownFor.Attires, key.Item1) || shownFor.Worn != key.Item2 || shownFor.Helmet != key.Item3)
            {
                shown = Attires.Worn(Worn, HelmetOn);
                shownFor = key;
            }

            return shown;
        }

        set
        {
            Attires = Attires.Dressed(value);
            Worn = AttireKind.Warm;
        }
    }

    /// <summary>Gets a value indicating whether the character has attires of their own, which a save from before them lacks.</summary>
    [JsonIgnore]
    public bool Dressed => attires is not null;

    /// <summary>Gets or sets the parts of the look that randomizing in the wardrobe leaves as they are, which belong to this character in this game.</summary>
    public AppearancePart Locks { get; set; }

    /// <summary>Gets or sets a value indicating whether the wardrobe offers and randomizes everything whatever the body, rather than only what suits it.</summary>
    public bool AnyBody { get; set; }

    /// <summary>Gets or sets the colour of dye the outfit is tinted with, or null for the clothes as they came.</summary>
    public string? Outfit { get; set; }

    /// <summary>Gets or sets a value indicating whether someone is playing the character now.</summary>
    public bool Connected { get; set; }

    /// <summary>Gets or sets every kind of item they have ever carried, which decides which recipes they know of.</summary>
    public HashSet<string> Seen { get; set; } = [];

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles, at the feet.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the way they face.</summary>
    public Direction Facing { get; set; }

    /// <summary>Gets or sets a value indicating whether they walked in the last step.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets a value indicating whether they hurried in the last step.</summary>
    public bool Sprinting { get; set; }

    /// <summary>Gets or sets what they are doing.</summary>
    public PlayerActivity Activity { get; set; }

    /// <summary>Gets or sets a value indicating whether the player lies in bed only to rest, which leaves them out of every vote and lets the day turn without them, until they get up.</summary>
    public bool Resting { get; set; }

    /// <summary>Gets or sets the seconds left of the activity.</summary>
    public float ActivitySeconds { get; set; }

    /// <summary>Gets or sets the gesture being made while carrying on as usual, which is only drawn.</summary>
    public PlayerAct Act { get; set; }

    /// <summary>Gets or sets the seconds left of the gesture.</summary>
    public float ActSeconds { get; set; }

    /// <summary>Gets or sets what the gesture is made with, when it has already left the hand or never was in it: the food being eaten or the present being given.</summary>
    public string? ActItem { get; set; }

    /// <summary>Gets or sets how many swings they have made, which tells one stroke of a sword from the next; it is only drawn.</summary>
    public int Swings { get; set; }

    /// <summary>Gets or sets the health.</summary>
    public int Health { get; set; } = 100;

    /// <summary>Gets or sets the most health.</summary>
    public int MaxHealth { get; set; } = 100;

    /// <summary>Gets or sets how full their stomach is, from nothing at all up to <see cref="MaxFullness" />.</summary>
    public int Fullness { get; set; } = 1000;

    /// <summary>Gets or sets the most they can hold.</summary>
    public int MaxFullness { get; set; } = 1000;

    /// <summary>Gets how hungry they are.</summary>
    [JsonIgnore]
    public Hunger Hunger => Fullness <= 0 ? Hunger.Starving : Fullness * 4 < MaxFullness ? Hunger.Hungry : Hunger.Fed;

    /// <summary>Gets or sets the inventory; the first twelve slots are the hotbar.</summary>
    public List<ItemStack?> Inventory { get; set; } = [.. Enumerable.Repeat<ItemStack?>(null, 36)];

    /// <summary>Gets or sets the treasure being hunted, or null.</summary>
    public TreasureState? Treasure { get; set; }

    /// <summary>Gets or sets the day each villager last did them a kindness.</summary>
    public Dictionary<string, int> Kindnesses { get; set; } = [];

    /// <summary>Gets or sets how many kindnesses each villager has done them, which picks the next one offered.</summary>
    public Dictionary<string, int> Favors { get; set; } = [];

    /// <summary>Gets or sets the day each song was last played.</summary>
    public Dictionary<string, int> Sung { get; set; } = [];

    /// <summary>Gets or sets the minute of the day the quick step of a marching song ends.</summary>
    public float StrideUntil { get; set; }

    /// <summary>Gets or sets the sunpetals earned, by identifier.</summary>
    public HashSet<string> Petals { get; set; } = [];

    /// <summary>Gets or sets the held slot.</summary>
    public int Selected { get; set; }

    /// <summary>Gets or sets whether what is in the held slot is put away, leaving the hands empty.</summary>
    public bool Stowed { get; set; }

    /// <summary>Gets or sets the tile of the easel they are painting at, meaningful only while they paint.</summary>
    public Cell Easel { get; set; }

    /// <summary>Gets or sets the day of the paintings counted in <see cref="Paintings" />.</summary>
    public int PaintingDay { get; set; }

    /// <summary>Gets or sets how many pictures they finished on that day.</summary>
    public int Paintings { get; set; }

    /// <summary>Gets or sets the day a neighbor last admired their painting at the easel.</summary>
    public int Sketched { get; set; }

    /// <summary>Gets or sets what each villager thinks of them.</summary>
    public Dictionary<string, Relationship> Relationships { get; set; } = [];

    /// <summary>Gets or sets the talk in progress, or null.</summary>
    public Conversation? Conversation { get; set; }

    /// <summary>Gets or sets the screen the host last let them at: whose shop or business it is, or "board" or "mail". What such a screen asks for is granted only to them.</summary>
    [JsonIgnore]
    public string? Visiting { get; set; }

    /// <summary>Gets or sets which construction they are choosing the ground for: a project's identifier, or "move:" and the identifier of one to move. The host lets them put it down only where it was asked.</summary>
    [JsonIgnore]
    public string? Placing { get; set; }

    /// <summary>Gets or sets the water tile the line is in.</summary>
    public Cell Bobber { get; set; }

    /// <summary>Gets or sets the fish on the line.</summary>
    public string? Hooked { get; set; }

    /// <summary>Gets or sets a value indicating whether a sunken chest is snagged along with the fish.</summary>
    [JsonIgnore]
    public bool Snagged { get; set; }

    /// <summary>Gets or sets the growing crop being tugged at with a pickaxe, by map, tile and day.</summary>
    [JsonIgnore]
    public string? Tugging { get; set; }

    /// <summary>Gets or sets how many swings have gone into the crop being tugged at.</summary>
    [JsonIgnore]
    public int Tugs { get; set; }

    /// <summary>Gets or sets whether another farmer finished toasting beside them while their own treat was over the fire.</summary>
    [JsonIgnore]
    public bool ToastedInCompany { get; set; }

    /// <summary>Gets or sets the seconds they cannot be hurt again.</summary>
    public float Invulnerable { get; set; }

    /// <summary>Gets or sets a value indicating whether a menu is open, which holds the world still when everyone has one.</summary>
    public bool InMenu { get; set; }

    /// <summary>Gets or sets the practice gained in each skill.</summary>
    public Dictionary<SkillKind, int> Practice { get; set; } = [];

    /// <summary>Gets or sets the effects at work until the day turns, by kind: the last buffed meal's own, with any boost added.</summary>
    public Dictionary<BuffKind, ActiveBuff> Buffs { get; set; } = [];

    /// <summary>Gets or sets the item of the buffed meal that set the day's effects, or empty when none did.</summary>
    public string Meal { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether a meal that would not be a better one is left uneaten while one is at work.</summary>
    public bool KeepMeal { get; set; }

    /// <summary>Gets or sets the effect of the last brew drunk.</summary>
    public BrewKind Brew { get; set; }

    /// <summary>Gets or sets the minute of the day the brew's effect ends.</summary>
    public float BrewUntil { get; set; }

    /// <summary>Gets or sets the minute the part of the day began that a trickling brew has last given what it owes for.</summary>
    public int BrewSip { get; set; }

    /// <summary>Starts a gesture that is only drawn and holds nothing else up.</summary>
    /// <param name="act">The gesture.</param>
    /// <param name="seconds">How long it lasts.</param>
    /// <param name="item">What it is made with, if that is not what is held.</param>
    public void Do(PlayerAct act, float seconds, string? item = null)
        => (Act, ActSeconds, ActItem) = (act, seconds, item);

    /// <summary>Gets the effect of a brew still at work.</summary>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>The effect.</returns>
    public BrewKind ActiveBrew(float minutes)
        => minutes < BrewUntil ? Brew : BrewKind.None;

    /// <summary>Gets or sets the role taken in the crew, or empty for none; it stays with the character while the player is away.</summary>
    public string Role { get; set; } = "";

    /// <summary>Gets or sets the day the role was last chosen, so that it is changed once a day at most.</summary>
    public int RoleDay { get; set; }

    /// <summary>Gets or sets the stop of a ferry or caravan this player waits at to be taken along, or empty.</summary>
    public string Boarding { get; set; } = "";

    /// <summary>Gets the strength of the wards a guardian nearby lends, by effect, which is worked out afresh and not kept.</summary>
    [JsonIgnore]
    public Dictionary<BuffKind, int> Lent { get; } = [];

    /// <summary>Gets or sets the hash of the secret of the machine that plays this character, or null if unclaimed.</summary>
    public string? Key { get; set; }

    /// <summary>Gets or sets the ring worn.</summary>
    public string? Ring { get; set; }

    /// <summary>Gets or sets the hat worn.</summary>
    public string? Hat { get; set; }

    /// <summary>Gets or sets the tackle on the line.</summary>
    public string? Tackle { get; set; }

    /// <summary>Gets or sets how many more bites the bait on the hook lasts.</summary>
    public int BaitLeft { get; set; }

    /// <summary>Gets or sets the boots worn.</summary>
    public string? Boots { get; set; }

    /// <summary>Gets or sets the armor worn.</summary>
    public string? Armor { get; set; }

    /// <summary>Gets how much of every hurt the boots and armor turn aside, in hundredths, never more than sixty.</summary>
    [JsonIgnore]
    public int Guard => Math.Min(60, Plating + Boots switch { "leather_boots" => 15, "springheel_boots" => 10, "ember_boots" => 25, "wyrmscale_boots" => 35, "linen_boots" => 20, "fur_boots" => 30, "flippers" => 15, "salamander_boots" => 30, "gel_boots" => 15, "sea_boots" => 20, "piston_boots" => 25, "hoarfang_boots" => 30, _ => 0 });

    private int Plating => (Armor switch { "buccaneer_coat" => 15, "crocskin_vest" => 20, "cinder_plate" => 28, "frost_mail" => 30, "mythril_hauberk" => 35, "drakescale_plate" => 40, _ => 0 }) + (Armor is not null && Perks.Contains("ironclad") ? 10 : 0);

    /// <summary>Gets or sets the seconds until they can make the same gesture again, or a different one a moment sooner.</summary>
    [JsonIgnore]
    public float Hushed { get; set; }

    /// <summary>Gets or sets the gesture they made last, or -1 for none.</summary>
    [JsonIgnore]
    public int Gestured { get; set; } = -1;

    /// <summary>Gets or sets the seconds for which their wave can still be met with another, as a high five.</summary>
    [JsonIgnore]
    public float Waving { get; set; }

    /// <summary>Gets or sets the day a high five last picked them up.</summary>
    public int HighFived { get; set; }

    /// <summary>Gets or sets the seconds for which their bark boat is still under way, and can be raced.</summary>
    [JsonIgnore]
    public float Sailing { get; set; }

    /// <summary>Gets or sets how many tiles that boat gets.</summary>
    [JsonIgnore]
    public int Voyage { get; set; }

    /// <summary>Gets or sets whose boat theirs was set down to race, until the race is decided.</summary>
    [JsonIgnore]
    public string? Rival { get; set; }

    /// <summary>Gets or sets how many tiles the rival's boat gets.</summary>
    [JsonIgnore]
    public int RivalVoyage { get; set; }

    /// <summary>Gets or sets the seconds for which their dance in a fairy ring can still be joined by another's.</summary>
    [JsonIgnore]
    public float Jigging { get; set; }

    /// <summary>Gets or sets the day a fairy ring last rewarded their dancing.</summary>
    public int RingDay { get; set; }

    /// <summary>Gets or sets the day a fairy ring last rewarded them for dancing with another farmer.</summary>
    public int RingShared { get; set; }

    /// <summary>Gets or sets how many scenes of each villager's personal story they have seen, by villager.</summary>
    public Dictionary<string, int> Arcs { get; set; } = [];

    /// <summary>Gets or sets the villagers whose errands they have run.</summary>
    public HashSet<string> Errands { get; set; } = [];

    /// <summary>Gets or sets the dish requests they have filled.</summary>
    public HashSet<string> DishRequests { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether they are on horseback or aboard a vehicle.</summary>
    public bool Mounted { get; set; }

    /// <summary>Gets or sets what they get on when they mount: "horse" or a vehicle.</summary>
    public string Ride { get; set; } = "horse";

    /// <summary>Gets or sets the coat or paint this farmer has on each ride, where it is not the usual.</summary>
    public Dictionary<string, string> Paints { get; set; } = [];

    /// <summary>Gets or sets how much work is left in the coal already in the boiler of what they drive.</summary>
    public int Steam { get; set; }

    /// <summary>Gets the vehicle they are aboard, if any; on horseback or on foot there is none.</summary>
    [JsonIgnore]
    public string? Driving => Mounted && Ride != "horse" ? Ride : null;

    /// <summary>Gets a value indicating whether they are up in the air, over whatever stands below.</summary>
    [JsonIgnore]
    public bool Flying => Driving == "gyrocopter";

    /// <summary>Gets the coat or paint of what they are aboard, empty for the usual and on foot.</summary>
    [JsonIgnore]
    public string RidePaint => Mounted ? PaintOf(Ride) : "";

    /// <summary>Gets or sets a value indicating whether they are out in the rowboat.</summary>
    public bool Afloat { get; set; }

    /// <summary>Gets a value indicating whether they are on their own feet on dry land, where they can sprint.</summary>
    [JsonIgnore]
    public bool CanSprint => !Mounted && !Afloat && Map != "reef";

    /// <summary>Gets how much faster sprinting has them going just now, in tiles a second, which whoever follows them matches.</summary>
    [JsonIgnore]
    public float Hurry => Sprinting && CanSprint ? 2 : 0;

    /// <summary>Gets or sets the tile of the seat they are sitting on, or null.</summary>
    public Cell? Seat { get; set; }

    /// <summary>Gets or sets the part of a day, counted from the first, in which a sit last rested them.</summary>
    public int Rested { get; set; }

    /// <summary>Gets or sets the day of the last soak in the hot spring.</summary>
    public int Bathed { get; set; }

    /// <summary>Gets or sets the gem setting in each kind of tool, by tool.</summary>
    public Dictionary<string, string> Enchants { get; set; } = [];

    /// <summary>Gets whether a gem setting is in place in one of their tools.</summary>
    /// <param name="enchant">The setting.</param>
    /// <returns>True when it is.</returns>
    public bool Enchanted(string enchant)
        => Enchants.ContainsValue(enchant);

    /// <summary>Gets the gem setting that is in a tool they carry.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="item">The item.</param>
    /// <returns>The setting, or null when it is no tool or has none.</returns>
    public EnchantInfo? SettingOf(ICatalog catalog, string item)
    {
        if (catalog.Items[item].Kind != ItemKind.Tool)
        {
            return null;
        }

        string tool = item.Split('_')[0] switch { "watering" => "watering_can", "war" or "sword" or "spear" or "bow" or "khopesh" or "obsidian" or "gladius" => "weapon", string first => first };
        return Enchants.TryGetValue(tool, out string? set) ? catalog.Enchants.FirstOrDefault(known => known.Id == set) : null;
    }

    /// <summary>Gets or sets the run being made against the clock, if any.</summary>
    public DashState? Dash { get; set; }

    /// <summary>Gets or sets the time on the clock of the run being made, in seconds.</summary>
    public float DashSeconds { get; set; }

    /// <summary>Gets or sets the day a run was last paid for.</summary>
    public int DashDay { get; set; }

    /// <summary>Gets or sets the best medal paid for on that day, from bronze as one to gold as three.</summary>
    public int DashMedal { get; set; }

    /// <summary>Gets or sets the day of the golds in <see cref="GoldCourses" />.</summary>
    public int GoldDay { get; set; }

    /// <summary>Gets or sets the courses a gold has been won on that day.</summary>
    public HashSet<string> GoldCourses { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether the trophy for a first gold medal was handed over.</summary>
    public bool Trophied { get; set; }

    /// <summary>Gets or sets a value indicating whether the valley's crown was ever handed to them.</summary>
    public bool Crowned { get; set; }

    /// <summary>Gets or sets the villagers they have hit with a snowball today, each of whom warms to it once.</summary>
    public HashSet<string> Pelted { get; set; } = [];

    /// <summary>Gets or sets how much faster the library's books make their walk.</summary>
    public float Stride { get; set; }

    /// <summary>Gets or sets the arena rewards already handed to them, each of which is given once.</summary>
    public HashSet<string> Honors { get; set; } = [];

    /// <summary>Gets or sets the day the northern lights last rested them.</summary>
    public int AuroraDay { get; set; }

    /// <summary>Gets or sets the day a sky whale last answered their dancing.</summary>
    public int WhaleDay { get; set; }

    /// <summary>Gets or sets the day they last danced under a full moon.</summary>
    public int MoonDay { get; set; }

    /// <summary>Gets or sets the day of the last wish made at the well.</summary>
    public int Wished { get; set; }

    /// <summary>Gets or sets the day of the last soak long enough to leave them mellow.</summary>
    public int Soaked { get; set; }

    /// <summary>Gets or sets the minute of the day the mellow glow of a long soak ends.</summary>
    public float MellowUntil { get; set; }

    /// <summary>Gets whether the glow of a long soak is still on them: they walk lighter and every tool swing costs a little less.</summary>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>True while it lasts.</returns>
    public bool Mellow(float minutes)
        => minutes < MellowUntil;

    /// <summary>Gets or sets the day of the last wish made over a floating lantern.</summary>
    public int Floated { get; set; }

    /// <summary>Gets or sets the day a kite last brought its good fortune.</summary>
    public int Flown { get; set; }

    /// <summary>Gets or sets the day bubbles last delighted somebody.</summary>
    public int Bubbled { get; set; }

    /// <summary>Gets or sets the day their last snow or sand angel was counted.</summary>
    public int Angeled { get; set; }

    /// <summary>Gets or sets the day their bark boat last delighted somebody.</summary>
    public int Sailed { get; set; }

    /// <summary>Gets or sets the part of a day, counted from the first, in which the sky last showed them something.</summary>
    public int Dreamt { get; set; }

    /// <summary>Gets or sets the day a neighbor last looked up at the sky with them.</summary>
    public int Gazed { get; set; }

    /// <summary>Gets or sets the day a neighbor last admired flowers they had arranged.</summary>
    public int Admired { get; set; }

    /// <summary>Gets or sets the day a neighbor last joined them at a picnic.</summary>
    public int Picnicked { get; set; }

    /// <summary>Gets or sets the day a neighbor last stopped to hear them play.</summary>
    public int Serenaded { get; set; }

    /// <summary>Gets or sets the day a neighbor last caught the smell of their toasting.</summary>
    public int Toasted { get; set; }

    /// <summary>Gets or sets the skill perks chosen.</summary>
    public HashSet<string> Perks { get; set; } = [];

    /// <summary>Gets the item in hand: that of the held slot unless it is put away, or null.</summary>
    [JsonIgnore]
    public string? Held => Stowed ? null : Inventory[Selected]?.Item;

    /// <summary>Gets how much more this farmer's perks fetch for a kind of item, in hundredths.</summary>
    /// <param name="kind">The kind sold.</param>
    /// <returns>The premium.</returns>
    public int Premium(ItemKind kind)
        => kind switch
        {
            ItemKind.Fish when Perks.Contains("fishmonger") => 25,
            ItemKind.Gem or ItemKind.Artifact when Perks.Contains("gemologist") => 20,
            ItemKind.Food when Perks.Contains("caterer") => 20,
            ItemKind.Produce when Perks.Contains("marketeer") => 10,
            ItemKind.Forage when Perks.Contains("hedgewarden") => 15,
            _ => 0,
        };

    /// <summary>Gets the level reached in a skill, from 0 to 10.</summary>
    /// <param name="skill">The skill.</param>
    /// <returns>The level.</returns>
    public int Level(SkillKind skill)
        => Steps().Count(step => Practice.GetValueOrDefault(skill) >= step);

    /// <summary>Tells how much good food does this farmer: a botanist gets twice the good of wild food, and a chef a quarter more of any meal.</summary>
    /// <param name="food">What is eaten.</param>
    /// <param name="cookery">What the library's books add to the good a meal does, in percent.</param>
    /// <returns>The share of its fill and health that is got, in percent.</returns>
    public int Relish(ItemInfo food, int cookery)
        => (food.Kind == ItemKind.Forage && Perks.Contains("botanist") ? 200 : food.Kind == ItemKind.Food && Perks.Contains("chef") ? 125 : 100)
            + (food.Kind == ItemKind.Food ? cookery : 0);

    /// <summary>Tells how far a skill has come from its level toward the next.</summary>
    /// <param name="skill">The skill.</param>
    /// <returns>From 0 up to 1, and 1 for a skill that can rise no further.</returns>
    public float Toward(SkillKind skill)
    {
        int[] steps = Steps();
        int level = Level(skill);

        if (level == steps.Length)
        {
            return 1;
        }

        int from = level == 0 ? 0 : steps[level - 1];
        return (Practice.GetValueOrDefault(skill) - from) / (float)(steps[level] - from);
    }

    /// <summary>Gets how strongly an effect is at work for the day.</summary>
    /// <param name="kind">The effect.</param>
    /// <returns>From 1 to 3, or 0 when it is not at work.</returns>
    public int Potency(BuffKind kind)
        => Math.Max(Buffs.TryGetValue(kind, out ActiveBuff? found) ? found.Potency : 0, Lent.GetValueOrDefault(kind));

    /// <summary>Puts an effect to work for the rest of the day: one already at work keeps the greater strength.</summary>
    /// <param name="kind">The effect.</param>
    /// <param name="potency">How strong it is, from 1 to 3.</param>
    public void Feed(BuffKind kind, int potency)
        => Buffs[kind] = new ActiveBuff { Potency = Math.Max(Buffs.TryGetValue(kind, out ActiveBuff? own) ? own.Potency : 0, potency) };

    /// <summary>Gets the effects at work.</summary>
    /// <returns>Each kind with its strength, in the order they were set.</returns>
    public IEnumerable<(BuffKind Kind, ActiveBuff Buff)> ActiveBuffs()
        => Buffs.Select(pair => (pair.Key, pair.Value));

    /// <summary>Gets the strength of the strongest effect at work, which is the tier of the day's meal.</summary>
    [JsonIgnore]
    public int MealTier => Buffs.Count == 0 ? 0 : Buffs.Values.Max(buff => buff.Potency);

    /// <summary>Empties the stomach by an amount, less so for a hearty eater.</summary>
    /// <param name="amount">What the work or the time costs.</param>
    public void Burn(int amount)
        => Fullness = Math.Max(0, Fullness - (amount * (100 - new[] { 0, 25, 40, 55 }[Potency(BuffKind.Hearty)]) / 100));

    /// <summary>Fills the stomach by an amount, up to the most it holds.</summary>
    /// <param name="amount">What is eaten.</param>
    public void Fill(int amount)
        => Fullness = Math.Min(MaxFullness, Fullness + amount);

    /// <summary>Gets how much less every hurt is, in hundredths, for a meal's guard.</summary>
    /// <returns>The share turned aside.</returns>
    public int Warding()
        => new[] { 0, 10, 18, 25 }[Potency(BuffKind.Guard)];

    /// <summary>Gets how much harder a meal's might makes the sword hit.</summary>
    /// <returns>The strength added, a quarter more for each strength past the first.</returns>
    public int Might()
        => Potency(BuffKind.Might) is > 0 and int strong ? 6 + (6 * (strong - 1) / 4) : 0;

    /// <summary>Gets how much more a meal's eye for ore gets out of a seam and a swing.</summary>
    /// <returns>The extra, two at the strongest.</returns>
    public int Keenness()
        => Math.Min(Potency(BuffKind.Miner), 2);

    /// <summary>Gets how much more often a meal's fortune turns up what is rare, in percent.</summary>
    /// <returns>The extra chance, small.</returns>
    public int Luck()
        => Potency(BuffKind.Fortune) * 2;

    /// <summary>Gets a blow's strength once hunger has had its say.</summary>
    /// <param name="power">The strength.</param>
    /// <returns>The strength, less when starving.</returns>
    public int Blow(int power)
        => Hunger == Hunger.Starving ? power * 7 / 10 : power;

    /// <summary>Gets the speed of travel, sprinting included and, on foot, hunger counted; the host and a joined player's prediction share it.</summary>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>Tiles a second.</returns>
    public float Speed(float minutes)
        => Stunned > 0 ? 0 : MathF.Max(1f, Pace(minutes) - (Mounted || Afloat ? 0 : Hunger.Drag * (Perks.Contains("leanwalker") ? 0.5f : 1f))) * Chill * (Guarding ? 0.5f : Charge > 0 ? 0.7f : 1f);

    /// <summary>Gets the speed of travel where they are, the upgrades of a ship at sea included.</summary>
    /// <param name="state">The game.</param>
    /// <returns>Tiles a second.</returns>
    public float Speed(GameState state)
        => Speed(state.Minutes) * (Afloat && Map == "sea" ? 1 + (0.12f * state.World.Total("ship_level")) : 1);

    /// <summary>Gets how fast a meal's speed makes them go.</summary>
    /// <returns>Tiles a second more, up a quarter of that for each strength past the first.</returns>
    public float Haste()
        => Potency(BuffKind.Speed) is > 0 and int swift ? 1.5f * (1 + (0.25f * (swift - 1))) : 0;

    /// <summary>Gets the coat or paint this farmer has on a ride.</summary>
    /// <param name="ride">"horse" or a vehicle.</param>
    /// <returns>The paint, empty for the usual.</returns>
    public string PaintOf(string ride)
        => Paints.GetValueOrDefault(ride, "");

    /// <summary>Tells whether any of their feet are on a tile, so that nothing solid may be put there.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>Whether they are on it.</returns>
    public bool Stands(Cell cell)
        => cell.X >= (int)MathF.Floor(X - 0.3f) && cell.X <= (int)MathF.Floor(X + 0.3f) && cell.Y >= (int)MathF.Floor(Y - 0.3f) && cell.Y <= (int)MathF.Floor(Y + 0.15f);

    /// <summary>Gets what a villager thinks of them, starting a new relationship at first sight.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>The relationship.</returns>
    public Relationship Relationship(string villager)
    {
        if (!Relationships.TryGetValue(villager, out Relationship? found))
        {
            Relationships[villager] = found = new Relationship();
        }

        return found;
    }

    private float Pace(float minutes)
        // Water drags at every step, which flippers more than make up for, and a pearl ring or gillwater makes up for in part.
        => Afloat ? (4.2f + Stride) : (Mounted ? Driving switch { "velocipede" => 11f, "tractor" => 5f, "strider" => 4.5f, "gyrocopter" => 10f, _ => 8f } : Map == "reef" ? Boots == "flippers" ? 5.5f : Ring == "leviathan_ring" ? 5f : Ring == "pearl_ring" || ActiveBrew(minutes) == BrewKind.Gills ? 4.6f : 4f : 5f) + (ActiveBrew(minutes) == BrewKind.Quicksilver ? 2.3f : MathF.Max(minutes < StrideUntil ? 1.5f : 0, Haste())) + Hurry + (Ring == "emerald_ring" ? 0.8f : 0) + Stride + (Mellow(minutes) ? 0.6f : 0)
            + Boots switch { "springheel_boots" => 0.7f, "wyrmscale_boots" => 0.5f, "linen_boots" => 0.6f, "fur_boots" => 0.4f, "salamander_boots" => 0.5f, "gel_boots" => 0.6f, "sea_boots" => 0.5f, "piston_boots" => 0.8f, "hoarfang_boots" => 0.7f, _ => 0f };

    private int[] Steps()
        => [50, 150, 300, 500, 750, 1100, 1500, 2000, 2600, 3300];
}

/// <summary>What can be told about a farmer as read from a file or a host.</summary>
internal static class PlayerStateExtensions
{
    extension(PlayerState player)
    {
        /// <summary>Tells whether there is any point in them having something to eat or drink.</summary>
        /// <param name="food">What it is.</param>
        /// <returns>False when they are full and it would do nothing else for them.</returns>
        public bool Wants(ItemInfo food)
            // A brew that only works its effect is worth drinking on a full stomach.
            => !player.Keeps(food) && (food.Buffs.Count > 0 || (food.Kind == ItemKind.Brew && food.Fill <= 0) || player.Fullness < player.MaxFullness || player.Health < player.MaxHealth);

        /// <summary>Tells whether eating something would lose a farmer who keeps better meals the day's effects for one that is no better.</summary>
        /// <param name="food">What it is.</param>
        /// <returns>True when the food gives effects, the farmer keeps meals and the effects at work are as strong as the food's best.</returns>
        public bool Keeps(ItemInfo food)
            => player.KeepMeal && food.Tier > 0 && food.Tier <= player.MealTier;

        /// <summary>Gets a value indicating whether the pack is of the right size and what is held is a slot of its hotbar.</summary>
        public bool IsWhole => player.Inventory.Count == 36 && player.Selected is >= 0 and < 12;
    }
}
