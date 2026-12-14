namespace Markwardt.TownSim;

/// <summary>Where this machine keeps the game's files.</summary>
internal sealed record DataFolder
{
    /// <summary>Gets the folder.</summary>
    public required string Root { get; init; }
}

/// <summary>Writing the game's files.</summary>
internal static class DataFolderExtensions
{
    extension(DataFolder folder)
    {
        /// <summary>Writes a file beside the old one and moves it into place, so that neither a crash nor a power cut leaves it cut short.</summary>
        /// <param name="path">The file.</param>
        /// <param name="text">What it is to hold.</param>
        public void Replace(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? folder.Root);

            using (FileStream file = new(path + ".tmp", FileMode.Create, System.IO.FileAccess.Write))
            {
                file.Write(Encoding.UTF8.GetBytes(text));
                // The words must be on the disk before the rename is, or a power cut could leave an empty file in place of the old one.
                file.Flush(true);
            }

            System.IO.File.Move(path + ".tmp", path, true);
        }
    }
}
