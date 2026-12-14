namespace Markwardt.TownSim;

/// <summary>Finds every look of a picture, since a wild tree, bush, stone, weed or reed is drawn in whichever its tile picks.</summary>
internal static class ArtLooks
{
    extension(IArt art)
    {
        /// <summary>Gets the names of every look of a picture: its own, then each numbered one after it.</summary>
        /// <param name="sprite">The plain picture.</param>
        /// <returns>The names, the plain picture first.</returns>
        public IReadOnlyList<string> Looks(string sprite)
        {
            List<string> looks = [sprite];

            while (art.Has($"{sprite}_v{looks.Count}"))
            {
                looks.Add($"{sprite}_v{looks.Count}");
            }

            return looks;
        }

        /// <summary>Gets whether a texture is one of the looks of a picture.</summary>
        /// <param name="texture">The texture drawn.</param>
        /// <param name="sprite">The plain picture.</param>
        /// <returns>Whether it is one of them.</returns>
        public bool IsLookOf(Texture2D? texture, string sprite)
            => art.Looks(sprite).Any(look => texture == art.Get(look));

        /// <summary>Gets whether a texture is cut from one of the looks of a picture, as a crown hung over the edge of a map is.</summary>
        /// <param name="texture">The texture drawn.</param>
        /// <param name="sprite">The plain picture.</param>
        /// <returns>Whether it is cut from one of them.</returns>
        public bool IsCutFrom(Texture2D? texture, string sprite)
            => texture is AtlasTexture cut && art.Looks(sprite).Any(look => cut.Region.Position == art.Region(look).Position);
    }
}
