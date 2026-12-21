namespace Markwardt.TownSim;

/// <summary>The statuses, what resists them, the coatings and bombs that carry them, and the perks of mastery.</summary>
internal sealed partial class Catalog
{
    private List<StatusInfo> ArmsStatuses()
        =>
        [
            new() { Id = "burn", Name = "Burn", Seconds = 4, Harm = 3, Stacks = 2, Ward = BuffKind.Coolness, Element = "heat" },
            new() { Id = "chill", Name = "Chill", Seconds = 5, Slow = 35, Ward = BuffKind.Warmth, Element = "cold" },
            new() { Id = "shock", Name = "Shock", Seconds = 3, Stun = 0.8f, Ward = BuffKind.Speed },
            new() { Id = "poison", Name = "Poison", Seconds = 8, Harm = 2, Stacks = 3, Ward = BuffKind.Vigor },
            new() { Id = "bleed", Name = "Bleed", Seconds = 6, Harm = 3, Stacks = 3, Ward = BuffKind.Guard },
            new() { Id = "weakened", Name = "Weakened", Seconds = 8, Weaken = 25, Ward = BuffKind.Sight, Element = "dark" },
            new() { Id = "shielded", Name = "Shielded", Seconds = 12, Absorb = 40 },
        ];

    // Every row is the kind, what it is weak to, what it shrugs off, a spare column, what its blows leave on a farmer and the chance of that.
    private List<AffinityInfo> ArmsAffinities()
    {
        string[] rows =
        [
            "slime|burn||poison|poison|15", "bat||shock|bleed|bleed|15", "skeleton|||weakened|weakened|10", "boar|poison||bleed|bleed|15", "wisp|chill|burn|shock|shock|15",
            "golem|shock|poison bleed||", "spider|burn|poison|poison|poison|30", "sporeling|burn|poison|poison|poison|25", "ghost|burn|poison bleed|weakened|weakened|25", "crab|shock||bleed|bleed|15",
            "mimic|burn|||", "ember|chill|burn||burn|25", "shade|burn|poison bleed|weakened|weakened|30", "ram|poison|||", "hawk|chill||bleed|bleed|20",
            "toad|burn|poison|poison|poison|25", "mosquito|burn||poison|poison|30", "scorpion|chill|poison|poison|poison|40", "serpent|chill|poison|poison|poison|35", "monkey|poison|||",
            "frost_wolf|burn|chill|bleed|bleed|25", "yeti|burn|chill|chill|chill|25", "jellyfish|burn||shock|shock|35", "moray|burn||bleed|bleed|25", "shark||chill|bleed|bleed|30",
            "magma_slime|chill|burn||burn|30", "cinder_bat|chill|burn|burn|burn|25", "salamander|chill|burn|burn|burn|30", "petrel|shock|||", "buccaneer|burn|||bleed|20",
            "bog_croc|burn|poison|bleed|bleed|25", "corsair_captain|poison|||bleed|25", "croc_king|burn|poison|bleed|bleed|30", "cinder_titan|chill|burn|burn|burn|35", "rime_tyrant|burn|chill|chill|chill|35",
            "ember_colossus|chill|burn|burn|burn|35", "rime_sentinel|burn|chill poison|chill|chill|35", "abyss_warden|burn|weakened|weakened|weakened|40", "hoarfang|burn|chill|bleed|bleed|35", "caldera_drake|chill|burn|burn|burn|35",
            "leviathan|shock|chill|chill|chill|30", "kraken|burn||poison|poison|30", "ghost_ship|burn|poison|weakened|weakened|30", "sea_serpent|burn||poison|poison|30", "raider|burn|||bleed|20",
            "rime_wraith|burn|chill poison|chill|chill|30", "drowned|burn|poison|weakened|weakened|20", "wrackling|burn||bleed|bleed|20", "vapor_wisp|chill|burn|burn|burn|25", "gustling|shock|||",
            "weathercock|shock||shock|shock|25", "tuskhog|poison||bleed|bleed|25", "mummy|burn|poison bleed|weakened|weakened|20", "scarab_swarm|burn|poison|bleed|bleed|25", "urn_spirit|burn|poison bleed||",
            "barrow_king|burn|poison bleed|weakened|weakened|35", "wyrm|shock|poison|poison|poison|35", "pit_hound|poison||bleed|bleed|20", "gladiator|poison||bleed|bleed|15", "pit_brute|poison|||",
            "iron_champion|shock|poison bleed||", "cog_beetle|shock|poison bleed||", "brass_sentry|shock|poison bleed||", "boiler_sprite|chill|burn|burn|burn|25", "brass_colossus|shock|poison bleed|burn|burn|30",
            "plated_skeleton|shock|bleed||", "razor_bat||shock|bleed|bleed|30", "powder_slime|chill|||", "lichen_spider|burn|poison|poison|poison|35", "slag_ram|chill|burn|burn|burn|25",
            "rime_stalker|burn|chill|chill|chill|25", "gloom_shade|burn|poison bleed|weakened|weakened|35", "gilded_mummy|burn|poison bleed|weakened|weakened|25", "canopic_spirit|burn|poison|weakened|weakened|25", "hardened_sentry|shock|poison bleed||",
            "overpressure_sprite|chill|burn|burn|burn|25", "gravelback|shock|poison bleed||", "tomb_warden|burn|poison bleed|weakened|weakened|30", "furnace_sentinel|chill|burn|burn|burn|30", "lode_golem|shock|poison bleed||",
            "gloom_hound|burn|poison|weakened|weakened|30", "rime_wight|burn|chill|chill|chill|30", "ember_imp|chill|burn|burn|burn|30", "basalt_ram|chill|burn|burn|burn|25", "lost_prospector|burn|poison bleed|weakened|weakened|25",
            "pit_foreman|chill|burn|burn|burn|30", "frozen_prospector|burn|chill|chill|chill|30", "deep_choir|burn|poison bleed|weakened|weakened|35", "grave_marshal|burn|poison bleed|weakened|weakened|30", "boiler_baron|chill|burn|burn|burn|30",
        ];

        return [.. rows.Select(row => row.Split('|')).Select(part => new AffinityInfo
        {
            Kind = part[0],
            Weak = part[1].Split(' ', StringSplitOptions.RemoveEmptyEntries),
            Resists = part[2].Split(' ', StringSplitOptions.RemoveEmptyEntries),
            Inflicts = part.Length > 4 && part[4].Length > 0 ? part[4] : null,
            Chance = part.Length > 5 && part[5].Length > 0 ? int.Parse(part[5]) : 20,
        })];
    }

    private List<CoatingInfo> ArmsCoatings()
        =>
        [
            new() { Item = "ember_oil", Status = "burn", Hits = 12 },
            new() { Item = "frost_wax", Status = "chill", Hits = 12 },
            new() { Item = "spark_salt", Status = "shock", Hits = 10 },
            new() { Item = "viper_venom", Status = "poison", Hits = 12 },
            new() { Item = "razor_grit", Status = "bleed", Hits = 12 },
            new() { Item = "hex_ink", Status = "weakened", Hits = 10 },
            new() { Item = "fire_bomb", Status = "burn" },
            new() { Item = "frost_bomb", Status = "chill" },
            new() { Item = "shock_bomb", Status = "shock" },
            new() { Item = "venom_bomb", Status = "poison" },
        ];

    private List<MasteryPerk> ArmsMasteries()
    {
        string[] rows =
        [
            "sword|Steady Edge|power|6|Quick Draw|speed|10|Wide Whirl|charge|20",
            "cleaver|Heavy Hand|power|8|Deep Cut|status|10|Split Skull|stagger|30",
            "spear|Long Arm|reach|3|Sure Point|power|6|Run Through|charge|20",
            "polearm|Wide Arc|reach|3|Cutting Wind|power|6|Eye of the Storm|charge|25",
            "hammer|Weighty Blow|power|8|Rolling Thunder|charge|20|Bone Breaker|stagger|40",
            "dagger|Light Fingers|speed|10|Open Veins|status|10|Dancer|charge|25",
            "whip|Long Lash|reach|4|Bitter Sting|status|10|Ringmaster|charge|20",
            "staff|Clear Mind|power|6|Lingering Spell|status|10|Overflow|charge|25",
            "bow|Steady Aim|power|6|Quick Nock|speed|10|Hawk Eye|charge|20",
            "crossbow|Tight String|power|8|Fast Crank|speed|12|Bolt Storm|charge|25",
            "shield|Firm Grip|parry|1|Counter Stance|power|8|Wall of Oak|parry|2",
        ];

        return [.. rows.Select(row => row.Split('|')).SelectMany(part => new[] { 1, 3, 5 }.Select((level, slot) => new MasteryPerk { Class = part[0], Level = level, Name = part[1 + (slot * 3)], Effect = part[2 + (slot * 3)], Amount = int.Parse(part[3 + (slot * 3)]) }))];
    }
}
