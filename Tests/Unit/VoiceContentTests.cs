namespace Markwardt.TownSim;

/// <summary>Tests that every villager has plenty to say in their own voice, that every line is short and fits a real condition, and that none is told twice.</summary>
internal sealed class VoiceContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every villager has at least forty lines for a moment, and gift reactions, greetings, farewells, idle words and companion words besides.</summary>
    [Test]
    public void EveryVillagerHasADeepVoice()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            int Count(VoiceKind kind)
                => catalog.Tales.Lines(villager.Id, kind).Count();

            Count(VoiceKind.Talk).ShouldBeGreaterThanOrEqualTo(40, villager.Id);
            Count(VoiceKind.Greeting).ShouldBeGreaterThanOrEqualTo(4, villager.Id);
            Count(VoiceKind.Farewell).ShouldBeGreaterThanOrEqualTo(4, villager.Id);
            Count(VoiceKind.Idle).ShouldBeGreaterThanOrEqualTo(4, villager.Id);
            Count(VoiceKind.Love).ShouldBeGreaterThanOrEqualTo(3, villager.Id);
            Count(VoiceKind.Like).ShouldBeGreaterThanOrEqualTo(3, villager.Id);
            Count(VoiceKind.Neutral).ShouldBeGreaterThanOrEqualTo(3, villager.Id);
            Count(VoiceKind.Dislike).ShouldBeGreaterThanOrEqualTo(3, villager.Id);
            Count(VoiceKind.Companion).ShouldBeGreaterThanOrEqualTo(3, villager.Id);
        }
    }

    /// <summary>Every line belongs to a villager, is short enough for a balloon, holds no dash or quotation mark, and is told by no one else.</summary>
    [Test]
    public void EveryLineIsWellFormedAndUnique()
    {
        string[] people = [.. catalog.Villagers.Select(villager => villager.Id)];
        List<string> faults = [];

        foreach (VoiceLine line in catalog.Tales.Voices)
        {
            if (!people.Contains(line.Villager) || line.Text.Length is 0 or > 140 || line.Text != line.Text.Trim() || line.Text.Contains('\u2014') || line.Text.Contains('"'))
            {
                faults.Add($"{line.Villager}: {line.Text}");
            }
        }

        faults.ShouldBeEmpty();
        catalog.Tales.Voices.GroupBy(line => line.Text).Where(group => group.Count() > 1).Select(group => group.Key).ShouldBeEmpty();
    }

    /// <summary>Every condition of every line is one the game can answer, and every counter it names is one that is kept.</summary>
    [Test]
    public void EveryConditionCanBeAnswered()
    {
        TestGame game = new(7, "Ada");
        PlayerState player = game.Player;
        VillagerState speaker = game.State.Villagers["rowan"];
        List<string> faults = [];

        foreach (string need in catalog.Tales.Voices.SelectMany(line => line.Needs).Distinct())
        {
            try
            {
                game.Context.Holds(player, speaker, need);
            }
            catch (Exception problem) when (problem is FormatException or IndexOutOfRangeException or ArgumentException or KeyNotFoundException or InvalidOperationException)
            {
                faults.Add($"{need}: {problem.Message}");
            }
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>A farmer is only ever told a line whose conditions hold, and a line said is not said again at once.</summary>
    [Test]
    public void ALineFitsAndRests()
    {
        TestGame game = new(7, "Ada");
        game.Arrive("rowan");
        string? first = game.Context.Voice("rowan", game.Player, VoiceKind.Talk, false);

        first.ShouldNotBeNull();
        game.Context.Voice("rowan", game.Player, VoiceKind.Talk, false).ShouldNotBe(first);
        game.World.Day += 10;
        game.Context.Voice("rowan", game.Player, VoiceKind.Talk, false).ShouldNotBeNull();
        game.Context.Voice("rowan", game.Player, VoiceKind.Love, false).ShouldNotBeNull();
    }
}
