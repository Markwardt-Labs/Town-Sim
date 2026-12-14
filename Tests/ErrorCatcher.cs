namespace Markwardt.TownSim;

/// <summary>Gathers the errors the engine reports, among them the exceptions thrown in callbacks, which never reach whoever caused them.</summary>
internal sealed class ErrorCatcher
{
    private readonly string[] heads = ["ERROR:", "USER ERROR:", "SCRIPT ERROR:", "USER SCRIPT ERROR:"];
    // Read from the log, since once a logger has been added, an error printed while the process exits deadlocks it.
    private readonly string path = Godot.ProjectSettings.GlobalizePath(Godot.ProjectSettings.GetSetting("debug/file_logging/log_path").AsString());
    private long from;

    /// <summary>Starts gathering.</summary>
    public ErrorCatcher()
        => Clear();

    /// <summary>Gets what was reported since it was last cleared, without the warnings.</summary>
    public IReadOnlyList<string> Errors
    {
        get
        {
            using FileStream log = new(path, FileMode.Open, System.IO.FileAccess.Read, FileShare.ReadWrite);
            log.Seek(from, SeekOrigin.Begin);
            using StreamReader reader = new(log);
            List<string> errors = [];
            bool within = false;

            foreach (string line in reader.ReadToEnd().Split('\n'))
            {
                if (heads.Any(line.StartsWith))
                {
                    errors.Add(line);
                    within = true;
                }
                else if (within && line.StartsWith(' '))
                {
                    errors[^1] += "\n" + line;
                }
                else
                {
                    within = false;
                }
            }

            return errors;
        }
    }

    /// <summary>Forgets what was reported.</summary>
    public void Clear()
        => from = new FileInfo(path).Length;
}
