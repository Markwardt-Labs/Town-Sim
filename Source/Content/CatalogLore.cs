namespace Markwardt.TownSim;

/// <summary>The lost books of the library and the songs villagers teach.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<BookInfo> Books { get; private set; } =
    [
        new() { Id = "almanac", Title = "The Woodsman's Almanac", Effect = "Felled trees give 2 more wood.", Kind = BookEffect.Timber, Amount = 2, Hint = "It was last seen where timber falls.", Pace = 40 },
        new() { Id = "quarry", Title = "Notes from the Quarry", Effect = "Rocks sometimes give an extra stone.", Kind = BookEffect.Stone, Amount = 4, Hint = "Someone left it among the rocks.", Pace = 60 },
        new() { Id = "angler", Title = "The Patient Angler", Effect = "Fish bite a little sooner.", Kind = BookEffect.Bite, Amount = 10, Hint = "It went overboard with a day's catch.", Pace = 20 },
        new() { Id = "hedgerow", Title = "A Hedgerow Guide", Effect = "Wild things now and then come two at once.", Kind = BookEffect.Forage, Amount = 10, Hint = "Gatherers know the shelf it lies on.", Pace = 40 },
        new() { Id = "bestiary", Title = "The Careful Bestiary", Effect = "Monsters hurt 5% less.", Kind = BookEffect.Guard, Amount = 5, Hint = "A monster made off with it.", Pace = 60 },
        new() { Id = "farmers", Title = "The Farmer's Calendar", Effect = "A harvest now and then comes up double.", Kind = BookEffect.Harvest, Amount = 20, Hint = "It was plowed under with last year's stubble.", Pace = 80 },
        new() { Id = "cookery", Title = "Cookery for One", Effect = "Meals give a tenth more fill and health.", Kind = BookEffect.Meals, Amount = 10, Hint = "It turns up at the table.", Pace = 20 },
        new() { Id = "atlas", Title = "The Walker's Atlas", Effect = "Everyone walks a little faster.", Kind = BookEffect.Stride, Amount = 3, Hint = "Buried with a traveler, they say.", Pace = 8 },
        new() { Id = "rest", Title = "On Eating Well", Effect = "Everyone's stomach holds 60 more.", Kind = BookEffect.Larder, Amount = 60, Hint = "Locked in a chest for safety.", Pace = 4 },
        new() { Id = "surgeon", Title = "The Field Surgeon", Effect = "Everyone has 10 more health.", Kind = BookEffect.Health, Amount = 10, Hint = "It fell down among the seams of ore.", Pace = 30 },
        new() { Id = "keeper", Title = "The Keeper's Handbook", Effect = "Animals now and then give two of their goods.", Kind = BookEffect.Goods, Amount = 10, Hint = "Ask after the barn and the coop.", Pace = 30 },
        new() { Id = "manual", Title = "The Tinker's Manual", Effect = "Machines now and then yield one more.", Kind = BookEffect.Yield, Amount = 10, Hint = "Left inside something that hums.", Pace = 40 },
        new() { Id = "sower", Title = "The Sower's Primer", Effect = "Farming takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Farming, Hint = "It was pressed flat between two seed packets.", Pace = 60 },
        new() { Id = "lamp", Title = "A Lamp for Deep Places", Effect = "Mining takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Mining, Hint = "Somebody left it on a ladder rung, with the lamp still lit.", Pace = 40 },
        new() { Id = "salt", Title = "Salt and Patience", Effect = "Cooking takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Cooking, Hint = "Somebody tucked it under a plate and forgot.", Pace = 30 },
        new() { Id = "garden", Title = "The Unhurried Garden", Effect = "A watered crop now and then grows an extra day overnight.", Kind = BookEffect.Growth, Amount = 12, Hint = "It was left beside a watering can, face down.", Pace = 100 },
        new() { Id = "geodes", Title = "On the Cracking of Geodes", Effect = "A cracked geode now and then holds two of its find.", Kind = BookEffect.Geodes, Amount = 5, Hint = "Orrin's bench has seen it, and says nothing.", Pace = 6 },
        new() { Id = "wrecks", Title = "Wrecks and Where They Lie", Effect = "Sunken chests are snagged a little more often.", Kind = BookEffect.Chests, Amount = 5, Hint = "It sank with the last of them.", Pace = 4 },
        new() { Id = "courtesy", Title = "A Primer of Small Courtesies", Effect = "Presents warm a neighbor a tenth more.", Kind = BookEffect.Courtesy, Amount = 10, Hint = "It is passed from hand to hand and never quite kept.", Pace = 14 },
        new() { Id = "barn", Title = "Notes on a Contented Barn", Effect = "A petted farm animal grows 5 fonder.", Kind = BookEffect.Fondness, Amount = 5, Hint = "It hangs from a nail by the milking stool.", Pace = 40 },
    ];

    /// <inheritdoc />
    public IReadOnlyList<SongInfo> Songs { get; } =
    [
        new() { Id = "homeward", Name = "Homeward Tune", Teacher = "lark", Hearts = 1, Effect = "Carries you home.", Kind = SongEffect.Homeward },
        new() { Id = "strider", Name = "Strider's Reel", Teacher = "lark", Hearts = 2, Effect = "You walk faster for the rest of this part of the day and the next.", Kind = SongEffect.Stride },
        new() { Id = "furrow", Name = "Furrow Song", Teacher = "lark", Hearts = 3, Effect = "Waters every thirsty crop around you.", Kind = SongEffect.Furrow, Amount = 5 },
        new() { Id = "lullaby", Name = "Cradle Lullaby", Teacher = "lark", Hearts = 4, Effect = "Monsters nearby fall asleep for a while, the great ones only briefly.", Kind = SongEffect.Lull, Amount = 8 },
        new() { Id = "herding", Name = "Herding Call", Teacher = "lark", Hearts = 6, Effect = "On the farm, every animal feels petted, and so do the pets there.", Kind = SongEffect.Herd, Amount = 10 },
        new() { Id = "rain", Name = "Rain Song", Teacher = "lark", Hearts = 8, Effect = "Brings rain tomorrow, though never in winter.", Kind = SongEffect.Rain },
        new() { Id = "chantey", Name = "Weir Chantey", Teacher = "finn", Hearts = 4, Effect = "The fish put up less of a fight for the rest of this part of the day and the next.", Kind = SongEffect.Boost, Buff = BuffKind.Angler },
        new() { Id = "polka", Name = "Pickaxe Polka", Teacher = "bram", Hearts = 4, Effect = "Rock breaks faster and gives up more for the rest of this part of the day and the next.", Kind = SongEffect.Boost, Buff = BuffKind.Miner },
        new() { Id = "mender", Name = "Mender's Air", Teacher = "elowen", Hearts = 5, Effect = "Restores 30 health to you and every farmer near you.", Kind = SongEffect.Mend, Amount = 30 },
        new() { Id = "fair", Name = "Fair Weather Tune", Teacher = "marigold", Hearts = 6, Effect = "Clears tomorrow of rain, storm or snow.", Kind = SongEffect.Clear },
        new() { Id = "round", Name = "Neighbors' Round", Teacher = "lark", Hearts = 7, Effect = "The neighbors near you think a little better of you.", Kind = SongEffect.Cheer, Amount = 12 },
    ];
}
