#:package Markwardt.ScriptUtilities@0.2.0
#:property TreatWarningsAsErrors=true

// Prints a balance report of what each tier of material costs and where it is gated, by reading
// the catalog sources, so a retune can be compared against the intended curve. Run from the
// repository root: `dotnet run --file Scripts/Balance.cs`.

using System.Text.RegularExpressions;

string root = Directory.GetCurrentDirectory();
string[] sources = [.. Directory.GetFiles(Path.Combine(root, "Source", "Content"), "Catalog*.cs")];
string text = string.Concat(sources.Select(File.ReadAllText));

Console.WriteLine("Obstacles (gold, then the materials it takes):");

foreach (Match match in Regex.Matches(text, "new\\(\\) \\{ Id = \"(?<id>[a-z0-9_]+)\"[^\\n]*?Gold = (?<gold>\\d+)[^\\n]*?Materials = (?:Cost|Bill)\\((?<items>(?:\\(\"[a-z_]+\", \\d+\\)(?:, )?)+)\\)"))
{
    MatchCollection parts = Regex.Matches(match.Groups["items"].Value, "\\(\"[a-z_]+\", (?<count>\\d+)\\)");
    int units = parts.Sum(part => int.Parse(part.Groups["count"].Value));
    Console.WriteLine($"  {match.Groups["id"].Value,-22} {match.Groups["gold"].Value,8}g  {parts.Count} kinds, {units} units");
}

Console.WriteLine();
Console.WriteLine("Refits and boss purses:");

foreach (Match match in Regex.Matches(text, "Level = (?<level>\\d), Gold = (?<gold>\\d+)"))
{
    Console.WriteLine($"  refit {match.Groups["level"].Value}: {match.Groups["gold"].Value}g");
}

foreach (Match match in Regex.Matches(text, "Kind = \"(?<kind>[a-z_]+)\", Place = \"(?<place>[a-z0-9]+)\", Trophy = \"(?<trophy>[a-z_]+)\", Purse = (?<purse>\\d+)"))
{
    Console.WriteLine($"  boss {match.Groups["kind"].Value,-16} at {match.Groups["place"].Value,-9} purse {match.Groups["purse"].Value}g, trophy {match.Groups["trophy"].Value}");
}
