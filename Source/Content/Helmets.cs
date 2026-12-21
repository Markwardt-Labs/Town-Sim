namespace Markwardt.TownSim;

/// <summary>The helmets of the combat attire and the standard axes they are worn differently on.</summary>
internal static class Helmets
{
    /// <summary>Gets the combinations that do not look right on a helmet that has the axes they name: antlers under a plume or a ridge, and a ridge along a wide brim.</summary>
    public static IReadOnlyList<VariantConflict> Rules { get; } =
    [
        Variants.Conflict(Variants.Is("Crest", "Antlers"), Variants.Is("Plume", "Plume", "Ridge")),
        Variants.Conflict(Variants.Is("Brim", "Wide"), Variants.Is("Plume", "Ridge")),
    ];

    /// <summary>Gets the helmets, 0 being none; the index is what an appearance holds.</summary>
    public static IReadOnlyList<HelmetInfo> All { get; } =
    [
        new() { Name = "None", Style = HelmetStyle.None, Concepts = AttireConcepts.Combat },
        Make("Cap helm", HelmetStyle.Cap, false, Metal(), Plume("None", "Plume", "Ridge", "Tuft"), Trim(), Cheeks()),
        Make("Nasal helm", HelmetStyle.Nasal, false, Metal(), Plume("None", "Plume", "Tuft", "Ridge"), Trim()),
        Make("Great helm", HelmetStyle.Great, true, Metal(), Plume("None", "Plume", "Ridge", "Tuft"), Face("Slit", "Cross", "Breaths", "Raised"), Trim()),
        Make("Kettle hat", HelmetStyle.Kettle, false, Metal(), Brim(), Plume("None", "Plume", "Tuft", "Ridge"), Trim()),
        Make("Crested helm", HelmetStyle.Crested, false, Metal(), Crest(), Plume("None", "Plume", "Ridge", "Tuft"), Trim(), Cheeks()),
        Make("Mail coif", HelmetStyle.Coif, false, Metal(), Cap(), Trim()),
        Make("Face mask", HelmetStyle.Mask, true, Metal(), Face("Plain", "Grim", "Grin"), Plume("None", "Plume", "Ridge", "Tuft"), Trim()),
    ];

    private static HelmetInfo Make(string name, HelmetStyle style, bool covers, params VariantAxis[] axes)
        => new() { Name = name, Style = style, CoversFace = covers, Axes = axes, Conflicts = Rules };

    private static VariantAxis Metal()
        => Axis("Metal", [("Iron", new() { Metal = 0 }), ("Steel", new() { Metal = 1 }), ("Bronze", new() { Metal = 2 }), ("Gilt", new() { Metal = 3 }), ("Black", new() { Metal = 4 })]);

    private static VariantAxis Plume(params string[] options)
        => Axis("Plume", [.. options.Select(name => (name, new HelmetEffects { Plume = Enum.Parse<HelmetPlume>(name) }))]);

    private static VariantAxis Trim()
        => Axis("Trim", [("None", new() { Banded = false }), ("Gold band", new() { Banded = true })]);

    private static VariantAxis Cheeks()
        => Axis("Cheeks", [("None", new() { Cheeks = false }), ("Guards", new() { Cheeks = true })]);

    private static VariantAxis Brim()
        => Axis("Brim", [("Wide", new() { Wide = true }), ("Narrow", new() { Wide = false })]);

    private static VariantAxis Cap()
        => Axis("Cap", [("None", new() { Capped = false }), ("Iron cap", new() { Capped = true })]);

    private static VariantAxis Crest()
        => Axis("Crest", [("Horns", new() { Crest = HelmetCrest.Horns }), ("Wings", new() { Crest = HelmetCrest.Wings }), ("Antlers", new() { Crest = HelmetCrest.Antlers }), ("Spikes", new() { Crest = HelmetCrest.Spikes })]);

    private static VariantAxis Face(params string[] options)
        => Axis("Face", [.. options.Select(name => (name, new HelmetEffects { Face = Enum.Parse<HelmetFace>(name) }))]);

    private static VariantAxis Axis(string name, (string Name, HelmetEffects Effects)[] options)
        => new() { Name = name, Options = [.. options.Select(option => new VariantOption { Name = option.Name, Effects = option.Effects })] };
}
