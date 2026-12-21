namespace Markwardt.TownSim;

/// <summary>How the wanderers of the plaza and the travellers at the tavern look and what they wear in the warm, cold and combat attires, written in the wardrobe's own words.</summary>
internal sealed partial class Catalog
{
    // A look is: body (m or f), skin, hair colour, eyes, beard. An attire is: outfit | three colours | hairstyle | hair accent colour, and for combat also | helmet | metal.
    private IReadOnlyDictionary<string, (string Look, string[] Wardrobe)> TravellerWardrobes { get; } = new Dictionary<string, (string Look, string[] Wardrobe)>
    {
        ["orla"] = ("f 3 4 2 0", ["Gardener|7,18,9|Long wavy|16", "Cozy|9,13,20|Long wavy|7", "Ranger|21,20,18|Fishtail braid|9|Kettle hat|Bronze"]),
        ["wick"] = ("m 1 8 1 2", ["Monk robe|15,3,0|Monk tonsure|5", "Winter|17,3,20|Monk tonsure|5", "Chain mail|3,4,20|Monk tonsure|5|Mail coif|Steel"]),
        ["dagny"] = ("f 5 1 3 0", ["Blacksmith|20,0,3|Ponytail|5", "Jacket|18,3,20|Ponytail|5", "Plate armour|3,4,20|Bun|5|Nasal helm|Black"]),
        ["fenwick"] = ("m 4 6 4 3", ["Fisher|13,12,7|Shaggy|5", "Raincoat|7,3,18|Shaggy|5", "Gambeson|13,3,20|Short crop|5|Cap helm|Iron"]),
        ["quill"] = ("f 2 9 3 0", ["Scholar robe|13,17,3|Chignon|13", "Scarf and coat|13,18,0|Chignon|13", "Battle robe|13,0,3|Chignon|13|Mail coif|Gilt"]),
        ["moss"] = ("m 2 5 1 0", ["Overalls|12,0,18|Bowl|12", "Hoodie|12,3,18|Bowl|12", "Leather armour|12,3,20|Short crop|12|Cap helm|Bronze"]),
        ["aldric"] = ("m 5 2 3 3", ["Sailor|21,0,3|Messy|2", "Poncho traveler|21,3,0|Messy|2", "Guard|21,3,4|Short crop|2|Nasal helm|Steel"]),
        ["juno"] = ("f 1 3 4 0", ["Hiking|15,3,4|Curly|3", "Cloak and tunic|15,3,20|Curly|3", "Ranger|15,20,3|Ponytail|3|Kettle hat|Iron"]),
        ["bellamy"] = ("m 3 7 2 1", ["Waistcoat|19,3,0|Side part|7", "Scarf and coat|19,3,18|Side part|7", "Knight|19,3,20|Side part|7|Crested helm|Steel"]),
        ["tallow"] = ("f 4 2 1 0", ["Apron|1,0,18|Bun|2", "Cardigan|1,18,3|Bun|2", "Tunic|1,3,20|Bun|2|Cap helm|Iron"]),
        ["pimm"] = ("m 2 10 2 1", ["Overalls|10,0,19|Curtains|10", "Sweater|10,18,3|Curtains|10", "Gambeson|10,3,20|Short crop|10|Kettle hat|Bronze"]),
        ["sorrel"] = ("f 3 11 4 0", ["Merchant|16,0,8|Bob|16", "Cozy|16,13,0|Bob|16", "Poncho traveler|16,20,3|Pixie|16|Mail coif|Iron"]),
        ["caspian"] = ("m 1 3 1 0", ["Festival tunic|9,0,18|Quiff|9", "Winter parka|9,3,0|Quiff|9", "Cloak and tunic|9,3,20|Undercut|9|Nasal helm|Gilt"]),
        ["netta"] = ("f 2 12 5 0", ["Dancer|18,0,9|Space buns|18", "Cardigan|18,9,0|Pigtail braids|18", "Hiking|18,3,20|Ponytail|18|Cap helm|Bronze"]),
        ["hob"] = ("m 5 4 3 2", ["Beachwear|7,0,12|Dreadlocks|4", "Raincoat|7,12,3|Dreadlocks|4", "Blacksmith|7,3,20|Short crop|4|Great helm|Iron"]),
        ["ysolt"] = ("f 4 7 6 0", ["Pinafore|17,0,13|Curly bob|17", "Hoodie|17,13,0|Curly bob|17", "Tunic|17,3,20|Braid|17|Mail coif|Steel"]),
        ["bartholomew"] = ("m 2 1 2 3", ["Chef whites|0,3,17|Bald|1", "Sweater|0,17,3|Bald|1", "Jacket|0,3,20|Bald|1|Cap helm|Iron"]),
        ["linnet"] = ("f 1 6 3 0", ["Summer|14,0,18|Half-up|14", "Cardigan|14,9,0|Half-up|14", "Hiking|14,3,4|Fishtail braid|14|Kettle hat|Bronze"]),
        ["greta"] = ("f 5 0 7 0", ["Lab coat|0,13,3|Elder|0", "Poncho traveler|0,20,3|Elder|0", "Guard|0,3,21|Bun|0|Nasal helm|Steel"]),
        ["tobit"] = ("m 3 5 1 1", ["Graphic tee|13,3,18|Shag|5", "Hoodie|13,3,20|Shag|5", "Leather armour|13,3,20|Short crop|5|Cap helm|Black"]),
        ["perrin"] = ("m 4 3 4 3", ["Blacksmith|3,0,20|Buzz|3", "Cloak and tunic|3,0,18|Buzz|3", "Berserker|3,4,20|Buzz|3|Great helm|Black"]),
        ["ilsabet"] = ("f 2 8 5 0", ["Sundress|21,0,13|Long straight|8", "Scarf and coat|21,3,0|Long straight|8", "Battle robe|21,0,3|Chignon|8|Mail coif|Gilt"]),
        ["kestrel"] = ("m 1 2 2 0", ["Hiking|4,3,21|Wolf cut|2", "Poncho traveler|4,3,20|Wolf cut|2", "Ranger|4,20,3|Ponytail|2|Kettle hat|Iron"]),
        ["marlowe"] = ("m 5 5 3 3", ["Sailor|12,0,13|Curly|5", "Raincoat|12,3,7|Curly|5", "Guard|12,3,20|Short crop|5|Nasal helm|Bronze"]),
        ["thessaly"] = ("f 3 13 4 0", ["Blouse and skirt|2,0,9|Pageboy|2", "Cardigan|2,9,0|Pageboy|2", "Tunic|2,3,20|Ponytail|2|Cap helm|Gilt"]),
        ["bodkin"] = ("m 2 6 2 2", ["Apron|20,0,3|Messy|20", "Winter|20,3,0|Messy|20", "Gambeson|20,3,4|Short crop|20|Kettle hat|Steel"]),
        ["ferrol"] = ("m 4 9 3 0", ["Waistcoat|8,0,13|Side part|8", "Jacket|8,13,3|Side part|8", "Tunic|8,3,20|Side part|8|Crested helm|Bronze"]),
        ["odalys"] = ("f 4 1 6 0", ["Gardener|10,18,9|Braid|1", "Cozy|10,0,13|Braid|1", "Battle robe|10,3,20|Fishtail braid|1|Mail coif|Iron"]),
        ["rook"] = ("m 3 4 1 1", ["Festival tunic|19,18,3|Mullet|4", "Poncho traveler|19,3,18|Mullet|4", "Chain mail|19,3,20|Undercut|4|Cap helm|Steel"]),
        ["yrsa"] = ("f 1 0 5 0", ["Hiking|6,0,21|Wild mane|0", "Winter parka|6,3,0|Wild mane|0", "Ranger|6,20,3|Ponytail|0|Nasal helm|Iron"]),
        ["A pedlar"] = ("m 3 5 1 1", ["Merchant|18,0,21|Messy|5", "Poncho traveler|18,3,21|Messy|5", "Jacket|18,3,20|Short crop|5|Cap helm|Iron"]),
        ["A pilgrim"] = ("f 1 1 4 0", ["Monk robe|2,0,3|Bob|1", "Winter|2,3,0|Bob|1", "Battle robe|2,3,20|Pixie|1|Mail coif|Steel"]),
        ["A bargee"] = ("m 5 1 3 2", ["Fisher|12,3,3|Short crop|1", "Raincoat|12,3,0|Short crop|1", "Guard|12,3,4|Short crop|1|Kettle hat|Iron"]),
        ["A courier"] = ("f 1 9 1 0", ["Hiking|5,0,21|Pixie|9", "Hoodie|5,3,0|Pixie|9", "Ranger|5,20,3|Bun|9|Nasal helm|Steel"]),
        ["A drover"] = ("m 2 3 2 2", ["Overalls|9,3,21|Quiff|3", "Cloak and tunic|9,3,0|Quiff|3", "Gambeson|9,3,20|Quiff|3|Cap helm|Bronze"]),
        ["A tinsmith"] = ("f 4 2 3 0", ["Apron|13,0,18|Ponytail|2", "Sweater|13,18,0|Ponytail|2", "Blacksmith|13,3,18|Ponytail|2|Great helm|Iron"]),
        ["A shepherd"] = ("m 1 4 4 1", ["Farmhand|4,12,3|Curtains|4", "Cardigan|4,12,3|Curtains|4", "Tunic|4,12,3|Short crop|4|Nasal helm|Bronze"]),
        ["A surveyor"] = ("f 3 6 2 0", ["Hiking|18,3,0|Side part|6", "Scarf and coat|18,3,0|Side part|6", "Poncho traveler|18,3,20|Bun|6|Kettle hat|Steel"]),
        ["A ferryman"] = ("m 5 8 1 3", ["Beachwear|21,9,13|Short crop|8", "Raincoat|21,9,13|Short crop|8", "Leather armour|21,9,13|Short crop|8|Crested helm|Iron"]),
        ["A midwife"] = ("f 2 5 3 0", ["Apron|0,13,4|Chignon|5", "Cardigan|0,13,4|Chignon|5", "Tunic|0,13,4|Braid|5|Mail coif|Iron"]),
        ["A bell-ringer"] = ("m 2 7 3 0", ["Monk robe|12,3,18|Flat top|7", "Winter|12,3,18|Flat top|7", "Chain mail|12,3,20|Flat top|7|Cap helm|Gilt"]),
        ["A glassblower"] = ("f 3 10 5 0", ["Apron|21,0,13|Half-up|10", "Cozy|21,13,0|Half-up|10", "Blacksmith|21,3,20|Bun|10|Face mask|Black"]),
        ["A ropewalker"] = ("m 4 12 2 0", ["Dancer|0,9,18|Curly|12", "Cardigan|0,9,18|Curly|12", "Berserker|0,9,20|Short crop|12|Face mask|Iron"]),
        ["A cheesemonger"] = ("f 1 3 4 0", ["Chef whites|2,0,9|Curly bob|3", "Sweater|2,9,0|Curly bob|3", "Gambeson|2,9,20|Ponytail|3|Cap helm|Steel"]),
        ["A lamplighter"] = ("m 3 1 1 2", ["Waistcoat|21,0,3|Pompadour|1", "Scarf and coat|21,3,0|Pompadour|1", "Guard|21,3,4|Short crop|1|Nasal helm|Gilt"]),
        ["A storyteller"] = ("f 5 4 7 0", ["Festival tunic|14,0,18|Wild mane|4", "Poncho traveler|14,9,0|Wild mane|4", "Battle robe|14,3,20|Fishtail braid|4|Mail coif|Bronze"]),
    };

    private Dictionary<string, string> OldTrades { get; } = new()
    {
        ["orla"] = "Dealer in curios",
        ["wick"] = "Wandering friar",
        ["dagny"] = "Tool seller",
        ["fenwick"] = "Spice trader",
        ["quill"] = "Seller of inks and quills",
        ["moss"] = "Mushroom hawker",
        ["aldric"] = "Weather seller",
        ["juno"] = "Hedge herbalist",
        ["bellamy"] = "Cartographer",
        ["tallow"] = "Candle makers",
    };

    private Appearance Wanderer(string spec)
    {
        string[] parts = spec.Split(' ');
        return new Appearance { Body = parts[0] == "f" ? BodyType.Feminine : BodyType.Masculine, Skin = int.Parse(parts[1]), HairColor = int.Parse(parts[2]), Eyes = int.Parse(parts[3]), Beard = int.Parse(parts[4]) };
    }

    private Attires Costume(string who, Appearance look, IReadOnlyList<string> lines)
    {
        Attire Put(string line, out HelmetMode mode)
        {
            string[] parts = line.Split('|');
            string full = $"{parts[0]}||{parts[1]}|{parts[2]}||{parts[3]}" + (parts.Length > 4 ? $"|{parts[4]}:Metal={parts[5]}|Auto" : "");
            return Wearing(who, full, out mode);
        }

        Attire warm = Put(lines[0], out _);
        Attire cold = Put(lines[1], out _);
        Attire combat = Put(lines[2], out HelmetMode mode);

        return new Attires { Warm = look.Wearing(warm), Cold = look.Wearing(cold), Combat = look.Wearing(combat), Mode = mode }.Refit(AttireKind.Warm);
    }

    private IReadOnlyList<VisitorInfo> Costumed(IReadOnlyList<VisitorInfo> visitors)
        => [.. visitors.Select(visitor => TravellerWardrobes.TryGetValue(visitor.Id, out (string Look, string[] Wardrobe) found)
            ? Dressed(visitor, Costume(visitor.Id, Wanderer(found.Look), found.Wardrobe))
            : visitor)];

    private VisitorInfo Dressed(VisitorInfo visitor, Attires attires)
        => visitor with { Look = attires.Warm, Attires = attires, Trade = visitor.Trade.Length > 0 ? visitor.Trade : OldTrades.GetValueOrDefault(visitor.Id, "Peddler") };

    private IReadOnlyList<SupperGuestInfo> Costumed(IReadOnlyList<SupperGuestInfo> guests)
        => [.. guests.Select(guest => TravellerWardrobes.TryGetValue(guest.Name, out (string Look, string[] Wardrobe) found)
            ? Dressed(guest, Costume(guest.Name, Wanderer(found.Look), found.Wardrobe))
            : guest)];

    private SupperGuestInfo Dressed(SupperGuestInfo guest, Attires attires)
        => guest with { Look = attires.Warm, Attires = attires };

    private List<SupperGuestInfo> TravellerGuests()
        =>
        [
            new() { Name = "A bell-ringer", Sprite = "char_bellringer", Look = new() },
            new() { Name = "A glassblower", Sprite = "char_glassblower", Look = new() },
            new() { Name = "A ropewalker", Sprite = "char_ropewalker", Look = new() },
            new() { Name = "A cheesemonger", Sprite = "char_cheesemonger", Look = new() },
            new() { Name = "A lamplighter", Sprite = "char_lamplighter", Look = new() },
            new() { Name = "A storyteller", Sprite = "char_storyteller", Look = new() },
        ];
}
