namespace Markwardt.TownSim;

/// <summary>The dishes and crafted goods that round out the valley villagers' lessons.</summary>
internal sealed partial class Catalog
{
    private List<ItemInfo> KitchenItems()
        =>
        [
            Dish("potato_dumplings", "Potato Dumplings", 420, 560, 60, BuffKind.Might),
            Dish("rye_kvass", "Rye Kvass", 430, 400, 45, BuffKind.Miner),
            Dish("cheese_pierogi", "Cheese Pierogi", 600, 640, 70, BuffKind.Might),
            Dish("mango_lassi", "Mango Lassi", 400, 440, 45, BuffKind.Speed),
            Dish("saffron_pilaf", "Saffron Pilaf", 560, 640, 70, BuffKind.Might),
            Dish("lime_ceviche", "Lime Ceviche", 330, 480, 50, BuffKind.Angler),
            Dish("grouper_curry", "Grouper Curry", 440, 600, 65, BuffKind.Might),
            Dish("dragon_tea", "Dragonfruit Tea", 250, 360, 40, BuffKind.Speed),
            Dish("travel_biscuits", "Travel Biscuits", 110, 280, 25, BuffKind.Speed),
            Dish("courier_pasty", "Courier's Pasty", 520, 600, 65, BuffKind.Speed),
            Dish("ice_pear_compote", "Ice Pear Compote", 480, 520, 55, BuffKind.Miner),
            Dish("charred_carp", "Charred Cinder Carp", 400, 520, 55, BuffKind.Might),
            Dish("moon_milk", "Moon Milk", 330, 320, 60),
            Dish("lime_pie", "Lime Pie", 370, 520, 55, BuffKind.Speed),
            Dish("dragonfruit_pavlova", "Dragonfruit Pavlova", 560, 720, 80, BuffKind.Might),
            new() { Id = "trophy_mount", Name = "Hunter's Trophy", Kind = ItemKind.Placeable, Price = 70 },
            new() { Id = "parcel_stack", Name = "Parcel Stack", Kind = ItemKind.Placeable, Price = 24 },
            new() { Id = "stone_trough", Name = "Stone Trough", Kind = ItemKind.Placeable, Price = 40 },
            new() { Id = "herb_rack", Name = "Herb Rack", Kind = ItemKind.Placeable, Price = 40 },
            new() { Id = "rope_coil", Name = "Coiled Rope", Kind = ItemKind.Placeable, Price = 20 },
            new() { Id = "floor_cushions", Name = "Floor Cushions", Kind = ItemKind.Placeable, Price = 35 },
            new() { Id = "towel_rack", Name = "Towel Rack", Kind = ItemKind.Placeable, Price = 30 },
            new() { Id = "lavender_soap", Name = "Lavender Soap", Kind = ItemKind.Resource, Price = 55 },
        ];

    private List<RecipeInfo> KitchenRecipes()
        =>
        [
            new() { Output = "potato_dumplings", Ingredients = Cost(("potato", 2), ("flour", 1), ("onion", 1)), Teacher = "wren", Home = 1 },
            new() { Output = "rye_kvass", Ingredients = Cost(("rye_bread", 1), ("honey", 1), ("mint_herb", 1)), Teacher = "wren", Home = 2 },
            new() { Output = "cheese_pierogi", Ingredients = Cost(("potato", 1), ("flour", 1), ("cheese", 1), ("onion", 1)), Teacher = "wren", Home = 3 },
            new() { Output = "mango_lassi", Ingredients = Cost(("mango", 1), ("milk", 1), ("honey", 1)), Teacher = "samira", Home = 1 },
            new() { Output = "saffron_pilaf", Ingredients = Cost(("rice", 1), ("saffron", 1), ("raisins", 1)), Teacher = "samira", Home = 2 },
            new() { Output = "lime_ceviche", Ingredients = Cost(("sardine", 2), ("lime", 1), ("onion", 1)), Teacher = "halvard", Home = 1 },
            new() { Output = "grouper_curry", Ingredients = Cost(("wreck_grouper", 1), ("onion", 1), ("rice", 1), ("pepper", 1)), Teacher = "halvard", Home = 2 },
            new() { Output = "dragon_tea", Ingredients = Cost(("dragonfruit", 1), ("tea", 2)), Teacher = "yarrow", Home = 1 },
            new() { Output = "travel_biscuits", Count = 3, Ingredients = Cost(("flour", 2), ("honey", 1), ("hazelnut", 1)), Teacher = "pell" },
            new() { Output = "courier_pasty", Ingredients = Cost(("flour", 1), ("potato", 1), ("onion", 1), ("cheese", 1)), Teacher = "pell", Home = 2 },
            new() { Output = "ice_pear_compote", Ingredients = Cost(("ice_pear", 2), ("honey", 1)), Teacher = "orrin", Home = 1 },
            new() { Output = "charred_carp", Ingredients = Cost(("cinder_carp", 1), ("pepper", 1), ("onion", 1)), Teacher = "sable", Home = 1 },
            new() { Output = "moon_milk", Ingredients = Cost(("milk", 1), ("lavender", 1), ("honey", 1)), Teacher = "ione", Home = 1 },
            new() { Output = "lime_pie", Ingredients = Cost(("lime", 2), ("flour", 1), ("egg", 1)), Teacher = "juniper", Renown = 20 },
            new() { Output = "dragonfruit_pavlova", Ingredients = Cost(("dragonfruit", 1), ("egg", 2), ("honey", 1)), Teacher = "juniper", Renown = 140 },
            new() { Output = "trophy_mount", Ingredients = Cost(("boar_hide", 2), ("wood", 8), ("bone", 2)), Teacher = "sable", Home = 1 },
            new() { Output = "parcel_stack", Ingredients = Cost(("wood", 8), ("fiber", 10), ("rope", 1)), Teacher = "pell" },
            new() { Output = "stone_trough", Ingredients = Cost(("stone", 30), ("iron_bar", 1)), Teacher = "orrin", Home = 1 },
            new() { Output = "herb_rack", Ingredients = Cost(("wood", 15), ("fiber", 10), ("mint_herb", 3)), Teacher = "elowen" },
            new() { Output = "rope_coil", Ingredients = Cost(("rope", 3)), Teacher = "halvard", Home = 1 },
            new() { Output = "floor_cushions", Ingredients = Cost(("linen_bolt", 2), ("fiber", 10)), Teacher = "samira", Home = 1 },
            new() { Output = "towel_rack", Ingredients = Cost(("wood", 10), ("linen_bolt", 1)), Teacher = "yarrow" },
            new() { Output = "lavender_soap", Count = 2, Ingredients = Cost(("lavender", 2), ("sap", 2)), Teacher = "yarrow", Home = 2 },
        ];

    private ItemInfo Dish(string id, string name, int price, int fill, int health, BuffKind buff = BuffKind.None)
        => new() { Id = id, Name = name, Kind = ItemKind.Food, Price = price, Fill = fill, Health = health, Buffs = buff == BuffKind.None ? [] : [new(buff, 1)] };
}
