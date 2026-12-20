namespace Markwardt.TownSim;

/// <summary>The toughened kinds of the deep floors, which armor, outrun, burst or mend, and the three lesser masters of the dungeons.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<BossInfo> MiniBosses { get; private set; } = [];

    private List<BossInfo> BuildMiniBosses()
        =>
        [
            new() { Kind = "gravelback", Place = "mine12", Trophy = "gravel_heart", Purse = 500 },
            new() { Kind = "tomb_warden", Place = "barrow6", Trophy = "tomb_censer", Purse = 600 },
            new() { Kind = "furnace_sentinel", Place = "vault5", Trophy = "furnace_core", Purse = 700 },
        ];

    private List<EnemyInfo> EliteBeasts()
        =>
        [
            new() { Id = "plated_skeleton", Name = "Plated Skeleton", Health = 110, Damage = 18, Speed = 1.7f, Armor = 40, Drops = Loot(("plate_scrap", 0.7f), ("bone", 0.5f), ("iron_ore", 0.3f)) },
            new() { Id = "razor_bat", Name = "Razor Bat", Health = 36, Damage = 12, Speed = 4.2f, Move = EnemyMove.Pounce, Drops = Loot(("razor_wing", 0.6f), ("coal", 0.2f)) },
            new() { Id = "powder_slime", Name = "Powder Slime", Health = 70, Damage = 10, Speed = 1.6f, Burst = 18, Drops = Loot(("powder_gel", 0.7f), ("sap", 0.2f)) },
            new() { Id = "lichen_spider", Name = "Lichen Spider", Health = 100, Damage = 17, Speed = 2.4f, Move = EnemyMove.Pounce, Mend = 6, Drops = Loot(("lichen_silk", 0.7f), ("fiber", 0.4f)) },
            new() { Id = "slag_ram", Name = "Slag Ram", Health = 190, Damage = 25, Speed = 2.4f, Move = EnemyMove.Charge, Armor = 35, Element = "heat", Drops = Loot(("slag_plate", 0.6f), ("coal", 0.5f), ("ember_shard", 0.1f)) },
            new() { Id = "rime_stalker", Name = "Rime Stalker", Health = 160, Damage = 26, Speed = 3.6f, Move = EnemyMove.Pounce, Element = "cold", Drops = Loot(("rime_flake", 0.7f), ("wolf_pelt", 0.3f), ("frost_ore", 0.2f)) },
            new() { Id = "gloom_shade", Name = "Gloom Shade", Health = 180, Damage = 28, Speed = 2.5f, Mend = 8, Element = "dark", Drops = Loot(("gloam_pearl", 0.3f), ("wisp_dust", 0.5f), ("diamond", 0.04f)) },
            new() { Id = "gilded_mummy", Name = "Gilded Mummy", Health = 240, Damage = 26, Speed = 1.3f, Armor = 35, Drops = Loot(("tomb_gilt", 0.7f), ("linen_wrap", 0.5f), ("ancient_coin", 0.15f)) },
            new() { Id = "bloat_scarab", Name = "Bloat Scarab", Health = 80, Damage = 12, Speed = 2.8f, Burst = 14, Drops = Loot(("bloat_shell", 0.7f), ("scarab_shell", 0.4f)) },
            new() { Id = "canopic_spirit", Name = "Canopic Spirit", Health = 160, Damage = 24, Speed = 2.3f, Mend = 7, Drops = Loot(("canopic_clay", 0.7f), ("spirit_ash", 0.4f), ("topaz", 0.08f)) },
            new() { Id = "hardened_sentry", Name = "Hardened Sentry", Health = 190, Damage = 22, Speed = 1.6f, Move = EnemyMove.Charge, Armor = 45, Drops = Loot(("vault_plate", 0.6f), ("scrap_brass", 0.6f), ("coil_spring", 0.3f)) },
            new() { Id = "overpressure_sprite", Name = "Overpressure Sprite", Health = 120, Damage = 22, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "steam", Burst = 24, Drops = Loot(("vault_fuse", 0.7f), ("pressure_valve", 0.4f)) },
            new() { Id = "gravelback", Name = "Gravelback", Health = 520, Damage = 28, Speed = 1.3f, Move = EnemyMove.Slam, Armor = 25, Drops = Loot(("gravel_heart", 1f), ("plate_scrap", 1f), ("crystal", 1f)) },
            new() { Id = "tomb_warden", Name = "Tomb Warden", Health = 560, Damage = 28, Speed = 1.2f, Move = EnemyMove.Call, Calls = "bloat_scarab", Mend = 4, Drops = Loot(("tomb_censer", 1f), ("tomb_gilt", 1f), ("spirit_ash", 1f)) },
            new() { Id = "furnace_sentinel", Name = "Furnace Sentinel", Health = 600, Damage = 30, Speed = 1.4f, Move = EnemyMove.Spit, Shot = "steam", Volley = 2, Burst = 30, Drops = Loot(("furnace_core", 1f), ("vault_plate", 1f), ("scrap_brass", 2f)) },
        ];
}
