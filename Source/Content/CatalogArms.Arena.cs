namespace Markwardt.TownSim;

/// <summary>The ways a bout in the arena can be fought.</summary>
internal sealed partial class Catalog
{
    private List<ArenaFormat> ArmsFormats()
        =>
        [
            new() { Id = "waves", Name = "Waves" },
            new() { Id = "boss_rush", Name = "Boss Rush", Waves = 5, Bosses = ["pit_brute", "gravelback", "iron_champion", "tomb_warden", "furnace_sentinel"], Reward = "rush_medal", Prize = 160 },
            new() { Id = "gauntlet", Name = "Gauntlet", Waves = 8, Modifier = "swift", Reward = "gauntlet_laurel", Prize = 120 },
            new() { Id = "glass", Name = "Glass Pit", Waves = 8, Modifier = "frail", Weekly = true, Reward = "glass_prize", Prize = 130 },
            new() { Id = "plague", Name = "Plague Pit", Waves = 8, Modifier = "venom", Weekly = true, Reward = "plague_token", Prize = 130 },
            new() { Id = "ironclad", Name = "Ironclad", Waves = 8, Modifier = "armored", Weekly = true, Reward = "ironclad_plate", Prize = 140 },
            new() { Id = "inferno", Name = "Inferno", Waves = 8, Modifier = "burning", Weekly = true, Reward = "inferno_brand", Prize = 140 },
        ];
}
