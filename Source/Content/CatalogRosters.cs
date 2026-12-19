namespace Markwardt.TownSim;

/// <summary>What fills out the encounter rosters of the reef, the volcano, the deep mine and the far islands beyond the first few kinds.</summary>
internal sealed partial class Catalog
{
    private List<EnemyInfo> RosterBeasts()
        =>
        [
            new() { Id = "spine_urchin", Name = "Spine Urchin", Health = 75, Damage = 13, Speed = 1.1f, Move = EnemyMove.Slam, Drops = Loot(("sea_urchin", 0.8f), ("shell", 0.3f), ("coral", 0.2f), ("pearl", 0.03f)) },
        ];

    private List<HuntInfo> RosterHunts()
        =>
        [
            new() { Enemy = "spine_urchin", Goal = 20, Gift = "gold_bar" },
        ];

    private List<DelveInfo> RosterDelves()
        =>
        [
            new() { Id = "spore_bloom", Floors = "mine", Text = "A damp bloom of spores has taken the middle drifts of the mine.", Beasts = [new() { Kind = "sporeling", Count = 7 }] },
            new() { Id = "scorpion_nest", Floors = "barrow", Text = "Scorpions have nested in the dry passages of the Sunken Barrow.", Beasts = [new() { Kind = "scorpion", Count = 5, Champion = true }] },
            new() { Id = "vapor_vents", Floors = "vault", Text = "The Undervault's vents are leaking, and wisps of vapor drift through its halls.", Beasts = [new() { Kind = "vapor_wisp", Count = 6 }] },
        ];
}
