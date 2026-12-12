namespace Markwardt.TownSim;

/// <summary>Cutting words to fit.</summary>
internal static class ClippingExtensions
{
    extension(string text)
    {
        /// <summary>Cuts the text to a length, without leaving half an emoji behind as a broken character.</summary>
        /// <param name="length">The most characters kept.</param>
        /// <returns>The text, or its beginning.</returns>
        public string Clip(int length)
            => text.Length <= length ? text : length <= 0 ? "" : text[..(char.IsHighSurrogate(text[length - 1]) ? length - 1 : length)];
    }
}
