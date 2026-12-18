namespace Markwardt.TownSim;

/// <summary>What a place gives up besides the usual when a tree is felled or a rock is broken there.</summary>
internal static class Windfalls
{
    extension(ISimContext context)
    {
        /// <summary>Drops whatever the place gives up for a felled tree or a broken rock, if the dice allow.</summary>
        /// <param name="map">The map.</param>
        /// <param name="kind">Tree or rock.</param>
        /// <param name="x">Where it stood.</param>
        /// <param name="y">Where it stood.</param>
        public void Windfall(MapState map, ObjectKind kind, float x, float y)
        {
            string area = map.AreaAt(x, y);

            foreach (SourceInfo source in context.Catalog.Sources)
            {
                if (source.Kind == kind && source.Area == area && context.Random.Next(100) < source.Chance)
                {
                    context.Drop(source.Item, context.Random.Next(1, source.Most + 1), map.Id, x + 0.2f, y + 0.2f);
                }
            }
        }
    }
}
