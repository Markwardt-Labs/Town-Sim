namespace Markwardt.TownSim;

/// <summary>What is known of decorations from their item names.</summary>
internal static class DecorExtensions
{
    extension(string item)
    {
        /// <summary>Gets a value indicating whether the item lies flat on the ground, drawn as part of it and walked over.</summary>
        public bool IsFlooring
            => item is "path_stone" or "red_rug" or "silk_rug" or "woven_rug" or "gravel_path" or "plank_path" or "brick_path" or "mossy_path" or "picnic_blanket" or "terracotta_tile";

        /// <summary>Gets a value indicating whether the item can be walked through and stood on once placed, and so never blocks a way.</summary>
        public bool IsWalkThrough
            => item.IsFlooring || item is "torch" or "garden_arch" or "string_lights" or "lantern_line";

        /// <summary>Gets a value indicating whether a farmer can sit on the item once it is placed.</summary>
        public bool IsSeat => item is "bench" or "armchair" or "picnic_blanket" or "rocking_chair" or "log_stool" or "deck_chair" or "garden_swing" or "hammock";

        /// <summary>Gets a value indicating whether the item is a fence, which is drawn joined to the fences beside it.</summary>
        public bool IsFence => item is "fence" or "iron_fence";
    }
}
