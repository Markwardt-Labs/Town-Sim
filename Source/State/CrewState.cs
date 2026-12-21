namespace Markwardt.TownSim;

/// <summary>A shared project under way or done: what has been brought, who brought it, and when.</summary>
internal sealed class CrewState
{
    /// <summary>Gets or sets the project's identifier.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets the day it was begun.</summary>
    public int Began { get; set; }

    /// <summary>Gets or sets the last day it can be finished, or 0 for no limit.</summary>
    public int Deadline { get; set; }

    /// <summary>Gets or sets the day it was finished, or 0 while it is not.</summary>
    public int Finished { get; set; }

    /// <summary>Gets or sets what has been brought to each step, by step and then item.</summary>
    public Dictionary<string, Dictionary<string, int>> Brought { get; set; } = [];

    /// <summary>Gets or sets the points each player has earned by bringing things, by player identifier; they stay while the player is away.</summary>
    public Dictionary<string, int> Credit { get; set; } = [];

    /// <summary>Gets or sets the day each step's role was last covered by a hired neighbor, by step.</summary>
    public Dictionary<string, int> Hired { get; set; } = [];
}

/// <summary>What a shared project's state says about its progress.</summary>
internal static class CrewStateExtensions
{
    extension(CrewState crew)
    {
        /// <summary>Counts how much of an item a step has been brought.</summary>
        /// <param name="step">The step.</param>
        /// <param name="item">The item.</param>
        /// <returns>How many.</returns>
        public int Has(string step, string item)
            => crew.Brought.TryGetValue(step, out Dictionary<string, int>? found) ? found.GetValueOrDefault(item) : 0;

        /// <summary>Counts how much of an item a step still lacks.</summary>
        /// <param name="info">The step as authored.</param>
        /// <param name="item">The item.</param>
        /// <returns>How many are still to bring.</returns>
        public int Lacks(CrewStepInfo info, string item)
            => Math.Max(0, info.Needs.GetValueOrDefault(item) - crew.Has(info.Id, item));

        /// <summary>Tells whether everything a step needs has been brought.</summary>
        /// <param name="info">The step as authored.</param>
        /// <returns>True when nothing is lacking.</returns>
        public bool IsDone(CrewStepInfo info)
            => info.Needs.Keys.All(item => crew.Lacks(info, item) == 0);

        /// <summary>Gets how much of the whole has been brought, in hundredths.</summary>
        /// <param name="info">The project as authored.</param>
        /// <returns>From 0 to 100.</returns>
        public int Percent(CrewProjectInfo info)
        {
            int need = info.Steps.Sum(step => step.Needs.Values.Sum());
            int have = info.Steps.Sum(step => step.Needs.Sum(pair => Math.Min(pair.Value, crew.Has(step.Id, pair.Key))));
            return need == 0 ? 100 : have * 100 / need;
        }
    }
}
