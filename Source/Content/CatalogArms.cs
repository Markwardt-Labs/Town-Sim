namespace Markwardt.TownSim;

/// <summary>The catalog's view of arms: the classes of weapon, every weapon, the statuses and what resists them, coatings and bombs, and what mastery gives.</summary>
internal partial interface ICatalog
{
    /// <summary>Gets the classes of weapon by identifier.</summary>
    IReadOnlyDictionary<string, WeaponClassInfo> WeaponClasses { get; }

    /// <summary>Gets every weapon by its item.</summary>
    IReadOnlyDictionary<string, WeaponInfo> Weapons { get; }

    /// <summary>Gets the statuses by identifier.</summary>
    IReadOnlyDictionary<string, StatusInfo> Statuses { get; }

    /// <summary>Gets what each kind of enemy suffers from, shrugs off and inflicts.</summary>
    IReadOnlyList<AffinityInfo> Affinities { get; }

    /// <summary>Gets the coatings and the elemental bombs.</summary>
    IReadOnlyList<CoatingInfo> Coatings { get; }

    /// <summary>Gets what each class of weapon gives at each level of mastery.</summary>
    IReadOnlyList<MasteryPerk> MasteryPerks { get; }

    /// <summary>Gets how each boss fights, by its kind of enemy.</summary>
    IReadOnlyDictionary<string, BossScript> BossScripts { get; }

    /// <summary>Gets the measures of the moves monsters make.</summary>
    IEnemyShapes Shapes { get; }

    /// <summary>Gets what the villagers say of each boss that falls.</summary>
    IReadOnlyList<BossReaction> BossReactions { get; }

    /// <summary>Gets the ways a bout in the arena can be fought.</summary>
    IReadOnlyList<ArenaFormat> ArenaFormats { get; }

    /// <summary>Gets the class of weapon each fighting companion carries, by villager.</summary>
    IReadOnlyDictionary<string, string> CompanionClasses { get; }
}

/// <summary>Questions asked of arms.</summary>
internal static class ArmsExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Gets the weapon an item is, or null.</summary>
        /// <param name="item">The item.</param>
        /// <returns>The weapon.</returns>
        public WeaponInfo? WeaponOf(string? item)
            => item is not null && catalog.Weapons.TryGetValue(item, out WeaponInfo? weapon) ? weapon : null;

        /// <summary>Gets the class of a weapon.</summary>
        /// <param name="weapon">The weapon.</param>
        /// <returns>The class.</returns>
        public WeaponClassInfo ClassOf(WeaponInfo weapon)
            => catalog.WeaponClasses[weapon.Class];

        /// <summary>Gets what an enemy kind suffers from and inflicts.</summary>
        /// <param name="kind">The kind.</param>
        /// <returns>Its affinity, or null when it has none of its own.</returns>
        public AffinityInfo? AffinityOf(string kind)
            => catalog.Affinities.FirstOrDefault(known => known.Kind == kind);

        /// <summary>Gets the facts a weapon, coating or bomb is told by: its class, strength and reach, what it leaves on a foe and what it lasts.</summary>
        /// <param name="item">The item.</param>
        /// <returns>The lines, none when it is neither.</returns>
        public IEnumerable<string> Armed(string item)
        {
            if (catalog.WeaponOf(item) is { } weapon)
            {
                WeaponClassInfo kind = catalog.ClassOf(weapon);
                yield return $"{kind.Name}, {weapon.Power} damage, {weapon.Reach ?? kind.Reach:0.#} reach";

                if (weapon.Status is { } status && catalog.Statuses.TryGetValue(status, out StatusInfo? leaves))
                {
                    yield return $"{weapon.Chance}% {leaves.Name}";
                }

                if (weapon.Block > 0)
                {
                    yield return $"Blocks {weapon.Block}";
                }

                yield return $"{kind.Special} special";
            }

            if (catalog.Coatings.FirstOrDefault(known => known.Item == item) is { } coating)
            {
                yield return coating.IsBomb ? $"Bomb, {catalog.Statuses[coating.Status].Name}" : $"{catalog.Statuses[coating.Status].Name} on {coating.Hits} blows";
            }
        }

        /// <summary>Gets how a great beast fights.</summary>
        /// <param name="kind">The kind.</param>
        /// <returns>Its script, or null when it fights as plain beasts do.</returns>
        public BossScript? ScriptOf(string kind)
            => catalog.BossScripts.GetValueOrDefault(kind);
    }
}

/// <inheritdoc />
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, WeaponClassInfo> WeaponClasses { get; private set; } = new Dictionary<string, WeaponClassInfo>();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, WeaponInfo> Weapons { get; private set; } = new Dictionary<string, WeaponInfo>();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, StatusInfo> Statuses { get; private set; } = new Dictionary<string, StatusInfo>();

    /// <inheritdoc />
    public IReadOnlyList<AffinityInfo> Affinities { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<CoatingInfo> Coatings { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<MasteryPerk> MasteryPerks { get; private set; } = [];

    /// <inheritdoc />
    public IEnemyShapes Shapes { get; } = new EnemyShapes();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, BossScript> BossScripts { get; private set; } = new Dictionary<string, BossScript>();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> CompanionClasses { get; } = new Dictionary<string, string> { ["bram"] = "hammer", ["sable"] = "spear", ["samira"] = "crossbow", ["ottoline"] = "staff", ["isolde"] = "sword" };

    /// <inheritdoc />
    public IReadOnlyList<BossReaction> BossReactions { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<ArenaFormat> ArenaFormats { get; private set; } = [];

    private void ArmsLate()
    {
        WeaponClasses = ArmsClasses().ToDictionary(known => known.Id);
        Weapons = ArmsWeapons().ToDictionary(known => known.Item);
        Statuses = ArmsStatuses().ToDictionary(known => known.Id);
        Affinities = ArmsAffinities();
        Coatings = ArmsCoatings();
        MasteryPerks = ArmsMasteries();
        Recipes = [.. Recipes, .. ArmsRecipes()];
        Bosses = [.. Bosses, .. ArmsBosses()];
        Achievements = [.. Achievements.Select(goal => goal.Id == "bosses_all" ? goal with { Goal = Bosses.Count } : goal)];
        BossScripts = ArmsScripts().ToDictionary(known => known.Kind);
        BossReactions = ArmsReactions();
        ArenaFormats = ArmsFormats();
    }
}
