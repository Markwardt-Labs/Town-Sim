namespace Markwardt.TownSim;

/// <summary>The choices tests walk an outfit's or hairstyle's options with: the usual ones, then each other option of each axis on its own, so that every option is met without trying every combination.</summary>
internal static class ChoiceCases
{
    /// <summary>Lists the choices to try for an outfit or hairstyle.</summary>
    /// <param name="set">The outfit or hairstyle.</param>
    /// <returns>The usual choices, then every option of every axis chosen alone where it goes with the usual ones.</returns>
    public static IReadOnlyList<Choices> Of(IVariantSet set)
    {
        List<Choices> cases = [Choices.Usual];

        for (int axis = 0; axis < set.Axes.Count; axis++)
        {
            for (int option = 1; option < set.Axes[axis].Options.Count; option++)
            {
                Choices alone = Choices.Usual.With(axis, option);

                if (set.Compatible(alone))
                {
                    cases.Add(alone);
                }
            }
        }

        return cases;
    }

    /// <summary>Says what the choices wear, for a message.</summary>
    /// <param name="set">The outfit or hairstyle.</param>
    /// <param name="choices">The choices.</param>
    /// <returns>The names of the options chosen, separated by commas.</returns>
    public static string Name(IVariantSet set, Choices choices)
        => string.Join(", ", Enumerable.Range(0, set.Axes.Count).Select(axis => set.Picked(axis, choices).Name));
}
