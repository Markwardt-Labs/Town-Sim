namespace Markwardt.TownSim;

/// <summary>Tests that look over the whole catalog for what is missing, misspelled, unreachable or too profitable.</summary>
internal sealed class ContentAuditTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly NullabilityInfoContext nullability = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Every item is sold, dropped, found, crafted, produced or rewarded somewhere, or is made from another by a rule of the code.</summary>
    [Test]
    public void EveryItemCanBeHad()
    {
        HashSet<string> named = [];
        Collect(catalog, ["Ingredients", "Loved", "Liked", "Disliked", "Input", "Needs", "Materials", "Gem", "Costs", "Items"], named, 0, new HashSet<object>(ReferenceEqualityComparer.Instance));
        named.UnionWith(catalog.Fish.Select(fish => fish.Id));
        named.UnionWith(catalog.Critters.Select(critter => critter.Id));
        named.UnionWith(catalog.Brews.Select(brew => brew.Id));
        string source = string.Concat(Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories).Where(file => !file.EndsWith("Catalog.cs", StringComparison.Ordinal)).Select(File.ReadAllText));

        IEnumerable<string> unreachable = catalog.Items.Keys.Where(item => !named.Contains(item)
            && !source.Contains($"\"{item}\"", StringComparison.Ordinal)
            && !item.EndsWith("_honey", StringComparison.Ordinal)
            && !item.StartsWith("jar_", StringComparison.Ordinal)
            && !(item.Length > 2 && item[^2] == '_' && char.IsDigit(item[^1]) && catalog.Items.ContainsKey(item[..^2])));

        unreachable.ShouldBeEmpty();
    }

    /// <summary>Nothing bought ready made from a shop, crafted or put through a machine sells for more than all of it cost, even with the market and the shrine's favor.</summary>
    [Test]
    public void NothingBoughtAndMadeSellsForMoreThanItCost()
    {
        Dictionary<string, double> cost = [];

        foreach (ShopItem stock in catalog.Villagers.SelectMany(villager => villager.Stock).Concat(catalog.Caravan))
        {
            cost[stock.Item] = Math.Min(cost.GetValueOrDefault(stock.Item, double.MaxValue), (double)stock.Price / stock.Count);
        }

        List<string> bought = [.. cost.Keys];

        for (int pass = 0; pass < 6; pass++)
        {
            foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => recipe.Ingredients.Keys.All(cost.ContainsKey)))
            {
                cost[recipe.Output] = Math.Min(cost.GetValueOrDefault(recipe.Output, double.MaxValue), recipe.Ingredients.Sum(part => cost[part.Key] * part.Value) / recipe.Count);
            }

            foreach (MachineRecipe machine in catalog.Machines.Where(machine => machine.Input is not null && cost.ContainsKey(machine.Input)))
            {
                cost[machine.Output] = Math.Min(cost.GetValueOrDefault(machine.Output, double.MaxValue), cost[machine.Input!] * machine.InputCount / machine.Count);
            }
        }

        // The most a sale is raised, with the market and the shrine's plenty both in place and the perk that favors the kind.
        double Best(string item)
            => 1.25 * (100 + new PlayerState { Perks = [.. catalog.Perks.Select(perk => perk.Id)] }.Premium(catalog.Items[item].Kind)) / 100;

        List<string> loops = [];

        foreach (string item in bought.Where(item => catalog.Items[item].Price * Best(item) > cost[item]))
        {
            loops.Add($"bought {item} for {cost[item]} sells for {catalog.Items[item].Price}");
        }

        foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => recipe.Ingredients.Keys.All(cost.ContainsKey)))
        {
            if (catalog.Items[recipe.Output].Price * recipe.Count * Best(recipe.Output) > recipe.Ingredients.Sum(part => cost[part.Key] * part.Value))
            {
                loops.Add($"crafted {recipe.Output} from {string.Join(", ", recipe.Ingredients.Keys)}");
            }
        }

        // A crab pot turns one bait a day into one catch, and can only be set at the water's edge.
        foreach (MachineRecipe machine in catalog.Machines.Where(machine => machine.Input is not null && machine.Machine != "crab_pot" && cost.ContainsKey(machine.Input)))
        {
            if (catalog.Items[machine.Output].Price * machine.Count * Best(machine.Output) > cost[machine.Input!] * machine.InputCount)
            {
                loops.Add($"{machine.Machine} turns {machine.Input} into {machine.Output}");
            }
        }

        loops.ShouldBeEmpty();
    }

    /// <summary>No text of the catalog is empty, padded, doubled up or left as a placeholder.</summary>
    [Test]
    public void EveryCatalogTextIsFinished()
    {
        List<string> problems = [];
        Examine(catalog, "catalog", problems, 0, new HashSet<object>(ReferenceEqualityComparer.Instance));

        problems.ShouldBeEmpty();
    }

    /// <summary>Every neighbor has a first and second secret, lines, presents, a birthday, an errand, a keepsake, a kindness and a way to help as a companion.</summary>
    [Test]
    public void EveryVillagerIsFullyWritten()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            catalog.Scenes.Where(scene => scene.Villager == villager.Id).Select(scene => scene.Hearts).ShouldBe([2, 7], true, villager.Id);
            villager.Lines.ShouldNotBeEmpty(villager.Id);
            villager.Presents.ShouldNotBeEmpty(villager.Id);
            villager.Loved.ShouldNotBeEmpty(villager.Id);
            villager.Disliked.ShouldNotBeEmpty(villager.Id);
            villager.BirthDay.ShouldBeInRange(1, 28);
            catalog.Errands.ShouldContain(errand => errand.Villager == villager.Id, villager.Id);
            catalog.Keepsakes.ShouldContain(keepsake => keepsake.Villager == villager.Id, villager.Id);
            catalog.Kindnesses.ShouldContain(kindness => kindness.Villager == villager.Id, villager.Id);
            catalog.Companions.ShouldContain(companion => companion.Villager == villager.Id, villager.Id);
            art.Has("portrait_" + villager.Id).ShouldBeTrue(villager.Id);
        }
    }

    /// <summary>Everything to wear has a picture of itself and of the wearer.</summary>
    [Test]
    public void EveryHatHasASprite()
        => catalog.Items.Values.Where(item => item.Kind == ItemKind.Hat && !art.Has("hat_" + item.Id)).ShouldBeEmpty();

    /// <summary>Every item has a name, nothing sells for less than nothing and food restores something.</summary>
    [Test]
    public void EveryItemIsSensible()
    {
        foreach (ItemInfo item in catalog.Items.Values)
        {
            item.Name.ShouldNotBeNullOrWhiteSpace(item.Id);
            item.Price.ShouldBeGreaterThanOrEqualTo(0, item.Id);
            item.Id.ShouldBe(item.Id.ToLowerInvariant());
            catalog.Items.Values.Count(other => other.Name == item.Name).ShouldBeLessThanOrEqualTo(2, "a name is not shared by more than two items: " + item.Name);
        }
    }

    /// <summary>A bounty names more than one of a monster the way it is said.</summary>
    [Test]
    public void MonstersArePluralizedProperly()
    {
        catalog.Enemies["jellyfish"].Plural.ShouldBe("Jellyfish");
        catalog.Enemies["mosquito"].Plural.ShouldBe("Marsh Mosquitoes");
        catalog.Enemies["mummy"].Plural.ShouldBe("Barrow Mummies");
        catalog.Enemies["frost_wolf"].Plural.ShouldBe("Frost Wolves");
    }

    /// <summary>Every jar of roe can be told from every other by its picture.</summary>
    [Test]
    public void EveryJarOfRoeLooksDifferent()
    {
        Image sheet = art.Sheet.GetImage();
        List<string> jars = [.. catalog.Items.Keys.Where(item => item.StartsWith("roe_", StringComparison.Ordinal))];
        bool Differs(string first, string second, int x, int y)
        {
            Color one = sheet.GetPixel((int)art.Region("item_" + first).Position.X + x, (int)art.Region("item_" + first).Position.Y + y);
            Color other = sheet.GetPixel((int)art.Region("item_" + second).Position.X + x, (int)art.Region("item_" + second).Position.Y + y);
            return Mathf.Abs(one.R - other.R) + Mathf.Abs(one.G - other.G) + Mathf.Abs(one.B - other.B) + Mathf.Abs(one.A - other.A) > 0.25f;
        }

        IEnumerable<string> alike = jars.SelectMany((jar, index) => jars.Skip(index + 1)
            .Where(other => Enumerable.Range(0, 256).Count(pixel => Differs(jar, other, pixel % 16, pixel / 16)) < 10)
            .Select(other => jar + " and " + other));

        alike.ShouldBeEmpty();
    }

    private void Collect(object? value, string[] skip, HashSet<string> found, int depth, HashSet<object> seen)
    {
        if (value is null || depth > 6)
        {
            return;
        }

        if (value is string text)
        {
            found.Add(text);
            return;
        }

        Type type = value.GetType();

        if (type.IsPrimitive || type.IsEnum)
        {
            return;
        }

        if (value is System.Collections.IDictionary dictionary)
        {
            foreach (System.Collections.DictionaryEntry entry in dictionary)
            {
                Collect(entry.Key, skip, found, depth + 1, seen);
                Collect(entry.Value, skip, found, depth + 1, seen);
            }

            return;
        }

        if (value is System.Collections.IEnumerable list)
        {
            foreach (object? entry in list)
            {
                Collect(entry, skip, found, depth + 1, seen);
            }

            return;
        }

        if (!seen.Add(value))
        {
            return;
        }

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => !skip.Contains(property.Name) && property.GetIndexParameters().Length == 0 && property.GetMethod is not null && property.Name != "Id"))
        {
            Collect(property.GetValue(value), skip, found, depth + 1, seen);
        }
    }

    private void Examine(object? value, string path, List<string> problems, int depth, HashSet<object> seen)
    {
        if (value is null || depth > 6 || value is string)
        {
            return;
        }

        Type type = value.GetType();

        if (type.IsPrimitive || type.IsEnum)
        {
            return;
        }

        if (value is System.Collections.IDictionary dictionary)
        {
            foreach (System.Collections.DictionaryEntry entry in dictionary)
            {
                if (entry.Key is string key)
                {
                    Judge(key, $"{path}[{key}]", false, problems);
                }

                Examine(entry.Value, $"{path}[{entry.Key}]", problems, depth + 1, seen);
            }

            return;
        }

        if (value is System.Collections.IEnumerable list)
        {
            int index = 0;

            foreach (object? entry in list)
            {
                if (entry is string word)
                {
                    Judge(word, $"{path}[{index}]", false, problems);
                }

                Examine(entry, $"{path}[{index}]", problems, depth + 1, seen);
                index++;
            }

            return;
        }

        if (!seen.Add(value))
        {
            return;
        }

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetIndexParameters().Length == 0 && property.GetMethod is not null))
        {
            object? inner = property.GetValue(value);

            if (property.PropertyType == typeof(string))
            {
                Judge((string?)inner, $"{path}.{property.Name}", nullability.Create(property).ReadState == NullabilityState.Nullable, problems);
            }
            else
            {
                Examine(inner, $"{path}.{property.Name}", problems, depth + 1, seen);
            }
        }
    }

    private void Judge(string? text, string path, bool optional, List<string> problems)
    {
        if (text is null)
        {
            if (!optional)
            {
                problems.Add($"{path} is missing");
            }

            return;
        }

        string lower = text.ToLowerInvariant();
        string[] placeholders = ["todo", "tbd", "placeholder", "lorem", "xxx", "???", "fixme", "{0}"];

        if ((text.Length == 0 && !optional) || text.Contains((char)0x2014) || text.Contains("  ", StringComparison.Ordinal) || text != text.Trim() || placeholders.Any(lower.Contains))
        {
            problems.Add($"{path}: '{text}'");
        }
    }
}
