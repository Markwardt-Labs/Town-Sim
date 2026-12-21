namespace Markwardt.TownSim;

/// <summary>What is known of decorations from their item names.</summary>
internal static class DecorExtensions
{
    extension(string item)
    {
        /// <summary>Gets a value indicating whether the item is drawn joined to others of its own kind beside it: a fence, a hedge or a wall.</summary>
        public bool IsJoined => item.IsFence || item is "hedge" or "flowering_hedge" or "stone_wall";

        /// <summary>Gets a value indicating whether the item lies flat on the ground, drawn as part of it and walked over.</summary>
        public bool IsFlooring
            => item.EndsWith("_rug", StringComparison.Ordinal) || item.EndsWith("_path", StringComparison.Ordinal) || item is "path_stone" or "red_rug" or "silk_rug" or "woven_rug" or "gravel_path" or "plank_path" or "brick_path" or "mossy_path" or "picnic_blanket" or "terracotta_tile";

        /// <summary>Gets a value indicating whether the item can be walked through and stood on once placed, and so never blocks a way.</summary>
        public bool IsWalkThrough
            => item.IsFlooring || item is "torch" or "garden_arch" or "string_lights" or "lantern_line";

        /// <summary>Gets a value indicating whether a farmer can sit on the item once it is placed.</summary>
        public bool IsSeat => item is "bench" or "armchair" or "picnic_blanket" or "rocking_chair" or "log_stool" or "deck_chair" or "garden_swing" or "hammock";

        /// <summary>Gets a value indicating whether music can be made on the item once it is placed.</summary>
        public bool IsInstrument => item is "piano" or "lute" or "harp" or "music_box" or "music_stand" or "hand_drum" or "wind_chime";

        /// <summary>Gets a value indicating whether the item is a fence, which is drawn joined to the fences beside it.</summary>
        public bool IsFence => item is "fence" or "iron_fence" or "picket_fence" or "rail_fence" or "wicker_fence";

        /// <summary>Gets a value indicating whether the item is a chest of any kind that holds things.</summary>
        public bool IsChest => item is "chest" or "label_chest" or "sorting_chest" or "sorting_vault";

        /// <summary>Gets a value indicating whether the item is a chest that keeps to what it is marked for.</summary>
        public bool IsSorter => item is "label_chest" or "sorting_chest" or "sorting_vault";

        /// <summary>Gets how many places a chest of the kind has.</summary>
        public int ChestPlaces => item switch { "sorting_chest" => 54, "sorting_vault" => 72, _ => 36 };

        /// <summary>Gets a value indicating whether the item is a stand that shows one thing off: a pedestal, a trophy shelf, a curio case or a fish mount.</summary>
        public bool IsPedestal => item is "pedestal" or "trophy_shelf" or "curio_case" or "fish_mount";

        /// <summary>Gets a value indicating whether the item is a tank that keeps what was caught: fish in water or insects under glass.</summary>
        public bool IsTank => item is "aquarium" or "terrarium" or "large_aquarium" or "reef_tank";

        /// <summary>Gets a value indicating whether the item is a tank of water, which keeps fish.</summary>
        public bool HoldsWater => item is "aquarium" or "large_aquarium" or "reef_tank";

        /// <summary>Gets a value indicating whether the item is something that goes inside a tank to dress it.</summary>
        public bool IsTankDecor => item.StartsWith("tank_", StringComparison.Ordinal);

        /// <summary>Gets a value indicating whether the item is a lamp of the home sets and gardens that shines once night falls.</summary>
        public bool IsHomeLight => item is "iron_lamp" or "paper_lamp" or "crystal_lamp" or "mushroom_lamp" or "bamboo_lamp" or "copper_lamp" or "rustic_lantern" or "nautical_lamp" or "scholar_lamp" or "garden_lamp" or "festival_lantern" or "cozy_lamp" or "starlight_lamp" or "forge_brazier" or "grow_lamp";
    }
}
