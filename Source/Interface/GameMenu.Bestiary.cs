namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    private void Bestiary(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;
        List<EnemyInfo> met = [.. services.Catalog.Enemies.Values.Where(enemy => world.Total("slain_" + enemy.Id) > 0)];
        Note(page, $"Beasts met {met.Count}/{services.Catalog.Enemies.Count}", 8, services.Ui.Heading);

        foreach (EnemyInfo enemy in met)
        {
            List<string> facts = [$"{world.Total("slain_" + enemy.Id)} felled", $"{enemy.Health} health", $"{enemy.Damage} damage"];

            facts.Add(enemy.Move switch
            {
                EnemyMove.Charge => "charges",
                EnemyMove.Pounce => "pounces",
                EnemyMove.Spit => enemy.Volley > 1 ? $"spits {enemy.Volley} at a time" : "spits",
                EnemyMove.Slam => "slams",
                EnemyMove.Call => enemy.Calls is { } calls && services.Catalog.Enemies.TryGetValue(calls, out EnemyInfo? helper) ? $"calls {helper.Plural.ToLowerInvariant()}" : "calls others",
                _ => "walks at you",
            });

            if (enemy.Element is { } element)
            {
                facts.Add(element);
            }

            if (services.Catalog.AffinityOf(enemy.Id) is { } affinity)
            {
                if (affinity.Weak.Count > 0)
                {
                    facts.Add("weak to " + string.Join(" and ", affinity.Weak));
                }

                if (affinity.Resists.Count > 0)
                {
                    facts.Add("resists " + string.Join(" and ", affinity.Resists));
                }
            }

            if (enemy.Armor > 0)
            {
                facts.Add($"{enemy.Armor} armor");
            }

            if (enemy.Mend > 0)
            {
                facts.Add("mends");
            }

            if (enemy.Burst > 0)
            {
                facts.Add("bursts");
            }

            string text = $"{enemy.Name}: {string.Join(", ", facts)}";

            if (services.Art.Has("enemy_" + enemy.Id))
            {
                Entry(page, "enemy_" + enemy.Id, text);
            }
            else
            {
                Note(page, "- " + text, 7);
            }

            if (services.Catalog.ScriptOf(enemy.Id) is { } script)
            {
                Note(page, $"  {script.Lair}. {script.Journal}", 7);
            }
        }
    }
}
