namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    private void Records(VBoxContainer page, GameState state, PlayerState self)
    {
        WorldFacts world = state.World;
        ICatalog catalog = services.Catalog;
        (string Label, string Counter)[] bests =
        [
            ("Harvests", "harvest"), ("Fish caught", "fish"), ("Meals served", "meals"), ("Heirlooms harvested", "heirlooms"), ("Pot hauls", "pot_hauls"), ("Smokehouse goods", "smoked_goods"),
            ("Stove meals", "stove_meals"), ("Oven meals", "oven_meals"), ("Deepest floor", "depth"), ("Monsters felled", "slain"), ("Giant crops", "giant"), ("Cross-bred crops", "hybrids"),
        ];
        List<string> lines = [.. bests.Where(best => world.Total(best.Counter) > 0).Select(best => $"{best.Label}: {world.Total(best.Counter)}")];

        if (lines.Count > 0)
        {
            Note(page, "Town ledger", 8, services.Ui.Heading);

            foreach (string line in lines)
            {
                Note(page, "- " + line, 7);
            }
        }

        if (self.Bests.Count > 0)
        {
            Note(page, "Arena bests", 8, services.Ui.Heading);

            foreach (ArenaFormat format in catalog.ArenaFormats.Where(format => self.Bests.ContainsKey(format.Id)))
            {
                Note(page, $"- {format.Name}: wave {self.Bests[format.Id]}{(format.Waves > 0 ? $" of {format.Waves}" : "")}", 7);
            }
        }

        if (world.Total("crop_kinds") + world.Total("fish_kinds") + world.Total("dishes") > 0)
        {
            Note(page, "Almanac", 8, services.Ui.Heading);
            Note(page, $"- Crops grown: {world.Total("crop_kinds")}/{catalog.Crops.Count}", 7);
            Note(page, $"- Fish caught: {world.Total("fish_kinds")}/{catalog.Fish.Count}", 7);
            Note(page, $"- Dishes cooked: {world.Total("dishes")}/{catalog.Recipes.Count(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food)}", 7);

            List<FishInfo> chain = [.. catalog.Fish.Where(fish => fish.Legendary)];
            Note(page, $"- Legendary fish: {chain.Count(fish => world.Fish.Contains(fish.Id))}/{chain.Count}", 7);
        }

        if (world.Fish.Count > 0)
        {
            Note(page, "Fishing journal", 8, services.Ui.Heading);

            foreach (FishInfo fish in catalog.Fish.Where(known => world.Fish.Contains(known.Id)))
            {
                string mark = world.Records.TryGetValue(fish.Id, out FishRecord? record) ? $"best {record.Length} cm, {record.Angler}; " : "";
                Note(page, $"- {catalog.Items[fish.Id].Name}: {mark}{world.Total("caught_" + fish.Id)} landed; {fish.Behavior.Word}", 7);
            }
        }

        List<RecipeInfo> found = [.. catalog.Recipes.Where(recipe => recipe.Found)];

        if (found.Any(recipe => world.Taught.Contains(recipe.Output)))
        {
            Note(page, "Recipes found", 8, services.Ui.Heading);
            Note(page, $"- {found.Count(recipe => world.Taught.Contains(recipe.Output))}/{found.Count} found", 7);

            foreach (RecipeInfo recipe in found)
            {
                string card = catalog.Cards.FirstOrDefault(pair => pair.Value == recipe.Output).Key ?? "";
                string hint = catalog.CardHints.GetValueOrDefault(card, "In a cookbook.");
                Note(page, world.Taught.Contains(recipe.Output) ? $"- {catalog.Items[recipe.Output].Name}" : $"- ?: {hint}", 7);
            }
        }

        IEnumerable<IGrouping<string, RecipeInfo>> shelves = catalog.Recipes
            .Where(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food && recipe.Taught(state) && recipe.KnownBy(state))
            .GroupBy(recipe => catalog.StationOf(recipe));

        if (world.Total("dishes") > 0 && shelves.Any())
        {
            Note(page, "Cookbook", 8, services.Ui.Heading);

            foreach (IGrouping<string, RecipeInfo> shelf in shelves)
            {
                Note(page, $"- {shelf.Key}: {shelf.Count()} dishes", 7);
            }
        }

        List<string> given = [.. Enum.GetValues<GearEffect>().Select(effect => (Effect: effect, Amount: catalog.Bonus(self, effect) + catalog.Civic(world, effect))).Where(pair => pair.Amount > 0).Select(pair => $"{Effect(pair.Effect)} {pair.Amount}")];

        if (given.Count > 0)
        {
            Note(page, "Bonuses", 8, services.Ui.Heading);

            foreach (string line in given)
            {
                Note(page, "- " + line, 7);
            }
        }
    }

    private string Effect(GearEffect effect)
        => effect switch
        {
            GearEffect.HeartyBoost => "Hearty meals",
            GearEffect.WardBoost => "Ward meals",
            GearEffect.MealPotency => "Meal strength",
            GearEffect.MealFill => "Meal fill",
            GearEffect.DarkEase => "Dark ease",
            GearEffect.OreLuck => "Ore luck",
            GearEffect.HarvestLuck => "Harvest luck",
            GearEffect.SeedLuck => "Seed luck",
            GearEffect.OrchardLuck => "Orchard luck",
            GearEffect.ForageLuck => "Forage luck",
            GearEffect.WoodLuck => "Wood",
            GearEffect.BombReach => "Bomb reach",
            GearEffect.BiteSpeed => "Bite speed",
            GearEffect.TwinCatch => "Twin catch",
            GearEffect.CatchEase => "Catch ease",
            GearEffect.FreeCook => "Free cooking",
            GearEffect.ExtraServing => "Extra servings",
            GearEffect.CropPrice => "Crop prices",
            GearEffect.FishPrice => "Fish prices",
            GearEffect.ForagePrice => "Forage prices",
            GearEffect.GemPrice => "Gem prices",
            GearEffect.FoodPrice => "Meal prices",
            GearEffect.ArtisanPrice => "Artisan prices",
            GearEffect.ArtisanLuck => "Artisan luck",
            GearEffect.Comfort => "Comfort",
            GearEffect.Studious => "Study",
            GearEffect.CatchBar => "Catch bar",
            GearEffect.BaitSave => "Bait saved",
            _ => effect.ToString(),
        };
}
