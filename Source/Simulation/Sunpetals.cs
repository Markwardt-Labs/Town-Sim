namespace Markwardt.TownSim;

/// <summary>The sunpetals each farmer gathers by great deeds.</summary>
internal interface ISunpetals
{
    /// <summary>Gives every player the petals they have newly earned.</summary>
    /// <param name="context">The game.</param>
    void Check(ISimContext context);
}

/// <inheritdoc />
internal sealed class Sunpetals(ISkills skills) : ISunpetals
{
    /// <inheritdoc />
    public void Check(ISimContext context)
    {
        foreach (PlayerState player in context.Active)
        {
            foreach (PetalInfo petal in context.Catalog.Petals)
            {
                if (player.Petals.Contains(petal.Id) || !Earned(context, player, petal.Id))
                {
                    continue;
                }

                player.Petals.Add(petal.Id);
                skills.Refit(context, player);
                context.Toast(player.Id, $"A sunpetal: {petal.Deed.ToLowerInvariant()}. You feel stronger for good.");
                context.Sound("level", player.Map, player.X, player.Y);
                context.Effect("heart", player.Map, player.X, player.Y - 1);
            }
        }
    }

    private bool Earned(ISimContext context, PlayerState player, string petal)
    {
        WorldFacts world = context.State.World;

        return petal switch
        {
            "kinship" => player.Relationships.Values.Any(bond => bond.Hearts >= 8),
            "mastery" => Enum.GetValues<SkillKind>().Any(skill => player.Level(skill) >= 10),
            "errands" => player.Errands.Count >= 6,
            "angler" => world.Fish.Count >= 20,
            "wyrm" => world.Total("slain_wyrm") > 0,
            "barrow" => world.Total("slain_barrow_king") > 0,
            "museum" => world.Collection.Count >= context.Catalog.Collectibles.Count,
            "shrine" => context.Catalog.Offerings.All(offering => world.Boons.Contains(offering.Id)),
            _ => false,
        };
    }
}
