namespace Markwardt.TownSim;

/// <summary>The thing occupying one tile.</summary>
internal sealed class MapObject
{
    /// <summary>Gets or sets the kind.</summary>
    public ObjectKind Kind { get; set; }

    /// <summary>Gets or sets the item, sprite or obstacle it stands for.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets the hits left before it breaks.</summary>
    public int Health { get; set; }

    /// <summary>Gets or sets the days it has grown.</summary>
    public int Age { get; set; }

    /// <summary>Gets or sets the items stored in a chest.</summary>
    public List<ItemStack?>? Contents { get; set; }

    /// <summary>Gets or sets what a machine is making, or null when it stands empty.</summary>
    public string? Making { get; set; }

    /// <summary>Gets or sets what waits to be put through next: the input of each batch lined up behind the one at work.</summary>
    public List<string>? Queue { get; set; }

    /// <summary>Gets or sets how many a machine will give.</summary>
    public int Yield { get; set; }

    /// <summary>Gets or sets the fruit hanging on a fruit tree.</summary>
    public int Fruit { get; set; }

    /// <summary>Gets or sets the words written on a signpost, or the item set on show on a pedestal.</summary>
    public string? Text { get; set; }

    /// <summary>Gets or sets the colour of dye a woven decoration has been given, or null for the plain cloth.</summary>
    public string? Dye { get; set; }

    /// <summary>Gets or sets which of an ornament's looks it was last given, the first being zero.</summary>
    public int Look { get; set; }
}

/// <summary>What is known of an object from what stands in it.</summary>
internal static class MapObjectExtensions
{
    private static readonly Voxel[] low = [new(0, 0, 0)];
    private static readonly Voxel[] wide = [new(0, 0, 0), new(1, 0, 0)];

    // A trunk two storeys high, and above it a crown a tile out to every side.
    private static readonly Voxel[] tree = [new(0, 0, 0), new(0, 0, 1), .. from z in Enumerable.Range(2, 2) from y in Enumerable.Range(-1, 3) from x in Enumerable.Range(-1, 3) select new Voxel(x, y, z)];

    extension(MapObject found)
    {
        /// <summary>Gets the tiles of space it fills. Nothing may stand where one of them is taken, so what is low can stand right by a trunk while two trees must leave room for both crowns.</summary>
        public IReadOnlyList<Voxel> Solid => found.IsTree ? tree : found.IsWide ? wide : low;

        /// <summary>Gets a value indicating whether it is, or will grow into, a tree: a tree, a fruit tree, a sapling or a tree of the woods' edge.</summary>
        public bool IsTree => found.Kind is ObjectKind.Tree or ObjectKind.Sapling
            || (found.Kind == ObjectKind.FruitTree && found.Item != "tea")
            || (found.Kind == ObjectKind.Scenery && found.Item.StartsWith("tree_", StringComparison.Ordinal));

        /// <summary>Gets a value indicating whether its foot is two tiles wide, kept at the left one: a bush, wild, of tea or of the woods' edge.</summary>
        public bool IsWide => found.Kind == ObjectKind.Bush || (found.Kind == ObjectKind.FruitTree && found.Item == "tea") || (found.Kind == ObjectKind.Scenery && found.Item == "bush");

        /// <summary>Gets the blooms standing in a vase.</summary>
        public IReadOnlyList<string> Blooms => found.Contents is { } held ? [.. held.OfType<ItemStack>().Select(stack => stack.Item)] : [];

        /// <summary>Gets the seed a sapling was sown from, or null for one that came up by itself and for anything else.</summary>
        public string? Sown => found.Kind == ObjectKind.Sapling && found.Yield > 0 ? found.Yield == 2 ? "pinecone" : "acorn" : null;

        /// <summary>Gets a value indicating whether a vase's flowers have stood long enough to have dried, a week after the last went in.</summary>
        public bool IsDried => found.Age >= 7 && found.Contents?.Any(slot => slot is not null) == true;
    }
}
