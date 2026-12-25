namespace Markwardt.TownSim;

/// <summary>How the wanderers of the plaza and the travellers at the tavern look and what they wear in the warm, cold and combat attires, written in the wardrobe's own words.</summary>
internal sealed partial class Catalog
{
    // A look is: body (m or f), skin, hair colour, eyes, beard. The three lines after it are the warm, cold and combat attires, each written as a villager's is.
    private IReadOnlyDictionary<string, (string Look, string[] Wardrobe)> TravellerWardrobes { get; } = new Dictionary<string, (string Look, string[] Wardrobe)>
    {
        ["orla"] = ("f 3 4 2 0",
        [
            "Overalls|Design=Leaf,Sleeves=Rolled,Neck=Kerchief,Shoes=Work boots,Wrists=Strap|21,7,20|Layered long|Accessory=Headscarf|7",
            "Cozy|Bottoms=Long skirt,Neck=Scarf,Legwear=Tights,Shoes=Boots,Design=Dots|21,7,20|Layered long|Accessory=Headscarf|7",
            "Ranger|Layer=Cloak,Wrists=Bracers,Shoes=Tall boots|21,7,20|Layered long|Accessory=Headscarf|7|Kettle hat:Metal=Bronze|Auto",
        ]),
        ["wick"] = ("m 1 8 1 2",
        [
            "Monk robe|Neck=Pendant,Shoes=Sandals,Trim=Piping|18,0,20|Monk tonsure||5",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Shoes=Boots,Wrists=Gloves|18,0,20|Monk tonsure||5",
            "Chain mail|Layer=Tabard,Neck=Hood,Wrists=Gloves,Shoes=Boots,Belt=Rope|18,0,3|Monk tonsure||5|Mail coif:Metal=Steel|Auto",
        ]),
        ["dagny"] = ("f 5 1 3 0",
        [
            "Blacksmith|Layer=Apron,Sleeves=Rolled,Wrists=Cuff,Shoes=Work boots|2,3,20|Ponytail|Accessory=Bandana|5",
            "Jacket|Neck=Muffler,Wrists=Gloves,Shoes=Work boots,Trim=Pockets|2,5,3|Ponytail|Accessory=Bandana|5",
            "Plate armor|Layer=Mail,Wrists=Gauntlets,Shoes=Greaves,Neck=Gorget|2,3,20|Ponytail|Accessory=Bandana|5|Nasal helm:Metal=Black|Auto",
        ]),
        ["fenwick"] = ("m 4 6 4 3",
        [
            "Fisher|Layer=Vest,Bottoms=Rolled up,Shoes=Sandals,Sleeves=Rolled,Belt=Rope,Neck=Kerchief|10,1,13|Shaggy||5",
            "Raincoat|Neck=Hood,Shoes=Wellingtons,Wrists=Gloves,Trim=Pockets|10,3,7|Shaggy||5",
            "Gambeson|Design=Plain,Layer=Vest,Neck=Hood,Wrists=Gloves,Shoes=Tall boots|10,19,3|Shaggy||5|Cap helm:Metal=Iron|Auto",
        ]),
        ["quill"] = ("f 2 9 3 0",
        [
            "Scholar robe|Design=Letters,Trim=Piping,Neck=Ruff,Shoes=Shoes|14,0,3|Chignon|Ornament=Feather|0",
            "Scarf and coat|Neck=Scarf,Wrists=Gloves,Shoes=Lace-ups,Trim=Buttons|14,0,3|Chignon|Ornament=Feather|0",
            "Battle robe|Layer=Cape,Neck=Gorget,Wrists=Gloves,Shoes=Boots,Design=Emblem|14,0,3|Chignon|Ornament=Feather|0|Mail coif:Metal=Gilt|Auto",
        ]),
        ["moss"] = ("m 2 5 1 0",
        [
            "Overalls|Design=Patches,Sleeves=Rolled,Bottoms=Rolled up,Shoes=Boots,Neck=Kerchief|5,0,18|Bowl||12",
            "Hoodie|Design=Dots,Bottoms=Cargo,Shoes=Boots,Neck=Muffler,Wrists=Fingerless|5,18,0|Bowl||12",
            "Leather armor|Layer=Vest,Neck=Bandana,Wrists=Strap,Shoes=Boots,Belt=Rope|18,5,20|Bowl||12|Cap helm:Metal=Bronze|Auto",
        ]),
        ["aldric"] = ("m 5 2 3 3",
        [
            "Sailor|Design=Stripes,Bottoms=Wide trousers,Shoes=Boots,Neck=Kerchief,Belt=Rope|0,10,3|Messy||2",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Gloves,Shoes=Boots|10,0,3|Messy||2",
            "Guard|Layer=Tabard,Wrists=Gloves,Shoes=Tall boots|10,0,3|Messy||2|Nasal helm:Metal=Steel|Auto",
        ]),
        ["juno"] = ("f 1 3 4 0",
        [
            "Hiking|Design=Leaf,Bottoms=Cargo,Layer=Vest,Neck=Bandana,Shoes=Boots|8,19,21|Curly|Ornament=Leaf|9",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Fingerless,Shoes=Boots|21,8,20|Curly|Ornament=Leaf|9",
            "Ranger|Layer=Vest,Neck=Bandana,Wrists=Bracers,Shoes=Tall boots|21,8,20|Curly|Ornament=Leaf|9|Kettle hat:Metal=Iron|Auto",
        ]),
        ["bellamy"] = ("m 3 7 2 1",
        [
            "Waistcoat|Design=Check,Neck=Cravat,Trim=Buttons,Wrists=Watch,Shoes=Lace-ups,Bottoms=Breeches|18,0,20|Side part||7",
            "Scarf and coat|Neck=Scarf,Trim=Buttons,Wrists=Gloves,Shoes=Riding boots,Design=Check|18,5,20|Side part||7",
            "Doublet|Layer=Cape,Neck=Gorget,Wrists=Gloves,Trim=Piping|18,0,20|Side part||7|Kettle hat:Metal=Steel,Brim=Narrow|Auto",
        ]),
        ["tallow"] = ("f 4 2 1 0",
        [
            "Apron|Bottoms=Long skirt,Sleeves=Elbow,Neck=Kerchief,Shoes=Clogs,Design=Dots|1,5,20|Bun|Ornament=Hairpins|5",
            "Cardigan|Bottoms=Long skirt,Legwear=Tights,Neck=Scarf,Shoes=Boots|5,1,20|Bun|Ornament=Hairpins|5",
            "Tunic|Layer=Tabard,Neck=Bandana,Wrists=Bracers,Shoes=Boots|5,20,18|Bun|Ornament=Hairpins|5|Cap helm:Metal=Iron|Auto",
        ]),
        ["pimm"] = ("m 2 10 2 1",
        [
            "Overalls|Design=Flower,Sleeves=Rolled,Neck=Kerchief,Shoes=Boots,Wrists=Strap|10,7,20|Curtains||10",
            "Sweater|Design=Chevrons,Neck=Scarf,Wrists=Gloves,Shoes=Boots|10,20,18|Curtains||10",
            "Gambeson|Design=Stripes,Neck=Gorget,Wrists=Gloves,Shoes=Tall boots|10,7,3|Curtains||10|Kettle hat:Metal=Bronze|Auto",
        ]),
        ["sorrel"] = ("f 3 11 4 0",
        [
            "Blouse and skirt|Bottoms=Pencil skirt,Neck=Bowtie,Layer=Jacket,Shoes=Heels,Trim=Piping|0,16,3|Bob|Accessory=Bow,Ornament=Feather|16",
            "Cardigan|Bottoms=Pencil skirt,Legwear=Tights,Neck=Scarf,Shoes=Heels|16,0,3|Bob|Accessory=Bow,Ornament=Feather|16",
            "Doublet|Layer=Cape,Neck=Gorget,Wrists=Gloves,Trim=Piping|16,0,3|Bob|Accessory=Bow,Ornament=Feather|16|Cap helm:Metal=Gilt,Plume=Plume|Auto",
        ]),
        ["caspian"] = ("m 1 3 1 0",
        [
            "Festival tunic|Design=Star,Trim=Piping,Neck=Pendant,Shoes=Boots|3,7,13|Quiff||7",
            "Scarf and coat|Neck=Muffler,Wrists=Gloves,Shoes=Tall boots,Trim=Buttons|3,7,4|Quiff||7",
            "Cloak and tunic|Layer=Cloak,Wrists=Gloves,Shoes=Riding boots|3,7,20|Quiff||7|Nasal helm:Metal=Gilt|Auto",
        ]),
        ["netta"] = ("f 2 21 5 0",
        [
            "Graphic tee|Design=Diamonds,Bottoms=Shorts,Shoes=Sneakers,Wrists=Bangles,Neck=Kerchief|11,13,5|Space buns|Accessory=Headband|5",
            "Hoodie|Design=Halves,Bottoms=Joggers,Shoes=Boots,Neck=Muffler,Wrists=Fingerless|11,13,0|Space buns|Accessory=Headband|5",
            "Hiking|Layer=Vest,Bottoms=Cargo,Shoes=Boots,Wrists=Wristband|11,13,20|Space buns|Accessory=Headband|5|Cap helm:Metal=Bronze|Auto",
        ]),
        ["hob"] = ("m 5 1 3 2",
        [
            "Farmhand|Bottoms=Rolled up,Shoes=Barefoot,Sleeves=Rolled,Layer=Braces,Design=Patches,Belt=Rope|1,10,20|Dreadlocks|Accessory=Bandana|10",
            "Raincoat|Neck=Hood,Shoes=Wellingtons,Wrists=Gloves,Bottoms=Cargo|21,20,10|Dreadlocks|Accessory=Bandana|10",
            "Leather armor|Layer=Vest,Wrists=Strap,Shoes=Boots,Belt=Rope,Bottoms=Rolled up|18,10,20|Dreadlocks|Accessory=Bandana|10|Kettle hat:Metal=Iron|Auto",
        ]),
        ["ysolt"] = ("f 4 7 6 0",
        [
            "Pinafore|Bottoms=Striped skirt,Sleeves=Rolled,Design=Dots,Neck=Kerchief,Shoes=Clogs,Wrists=Bangles|15,7,13|Curly bob|Streaks=Accent tips|11",
            "Cardigan|Bottoms=Long skirt,Legwear=Striped socks,Neck=Scarf,Shoes=Boots|15,7,13|Curly bob|Streaks=Accent tips|11",
            "Tunic|Design=Diamonds,Neck=Bandana,Wrists=Bracers,Shoes=Tall boots|15,13,20|Curly bob|Streaks=Accent tips|11|Mail coif:Metal=Steel|Auto",
        ]),
        ["bartholomew"] = ("m 2 1 2 7",
        [
            "Chef whites|Layer=Apron,Neck=Kerchief,Shoes=Clogs,Trim=Buttons,Bottoms=Striped trousers|0,5,3|Bald||1",
            "Sweater|Design=Stripes,Neck=Scarf,Wrists=Gloves,Shoes=Boots|0,3,20|Bald||1",
            "Jacket|Layer=Vest,Neck=Bandana,Wrists=Gloves,Shoes=Tall boots|0,5,3|Bald||1|Cap helm:Metal=Iron|Auto",
        ]),
        ["linnet"] = ("f 1 6 3 0",
        [
            "Sundress|Design=Dots,Neck=Pendant,Shoes=Sandals,Wrists=Bracelet,Trim=Lace|23,7,18|Half-up|Ornament=Feather|11",
            "Cardigan|Bottoms=Pleated skirt,Legwear=Tights,Neck=Scarf,Shoes=Boots|23,0,3|Half-up|Ornament=Feather|11",
            "Hiking|Layer=Vest,Bottoms=Trousers,Shoes=Boots,Neck=Bandana|23,19,20|Half-up|Ornament=Feather|11|Kettle hat:Metal=Bronze,Plume=Plume|Auto",
        ]),
        ["greta"] = ("f 5 20 7 0",
        [
            "Waistcoat|Neck=Cravat,Trim=Embroidery,Wrists=Watch,Bottoms=Culottes,Shoes=Lace-ups|14,0,3|Elder|Accessory=Glasses|4",
            "Scarf and coat|Neck=Fur collar,Wrists=Gloves,Shoes=Boots,Trim=Embroidery|14,0,3|Elder|Accessory=Glasses|4",
            "Guard|Layer=Cloak,Wrists=Gloves,Shoes=Tall boots|14,3,4|Elder|Accessory=Glasses|4|Nasal helm:Metal=Steel|Auto",
        ]),
        ["tobit"] = ("m 3 5 1 1",
        [
            "Polo|Design=Band,Bottoms=Shorts,Shoes=Sandals,Wrists=Watch|10,20,0|Surfer||5",
            "Hoodie|Design=Anchor,Bottoms=Cargo,Shoes=Boots,Neck=Scarf,Wrists=Fingerless|10,20,0|Surfer||5",
            "Leather armor|Layer=Vest,Wrists=Strap,Shoes=Boots,Belt=Belt|18,10,20|Surfer||5|Cap helm:Metal=Bronze,Cheeks=Guards|Auto",
        ]),
        ["perrin"] = ("m 4 3 4 5",
        [
            "Smock|Design=Patches,Sleeves=Rolled,Neck=Bandana,Shoes=Work boots,Wrists=Strap|3,2,4|Buzz||5",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Fingerless,Shoes=Boots|3,2,4|Buzz||5",
            "Leather armor|Layer=Brigandine,Wrists=Gauntlets,Shoes=Boots,Belt=Studded|3,2,4|Buzz||5|Great helm:Metal=Black,Face=Cross|Auto",
        ]),
        ["ilsabet"] = ("f 2 8 5 0",
        [
            "Sundress|Design=Sun,Neck=Pendant,Shoes=Sandals,Wrists=Bangles,Trim=Piping|12,7,18|Long straight|Fringe=Curtain|7",
            "Scarf and coat|Neck=Scarf,Wrists=Gloves,Shoes=Tall boots,Design=Chevrons|12,7,3|Long straight|Fringe=Curtain|7",
            "Battle robe|Design=Moon,Neck=Hood,Wrists=Gloves,Shoes=Boots|12,7,3|Long straight|Braids=Crown braid|7|Mail coif:Metal=Gilt|Auto",
        ]),
        ["kestrel"] = ("m 1 2 2 0",
        [
            "Tunic|Layer=Vest,Wrists=Bracers,Bottoms=Breeches,Shoes=Boots,Design=Hem band|21,20,18|Wolf cut|Ornament=Feather|19",
            "Poncho traveler|Layer=Cloak,Neck=Fur collar,Wrists=Gloves,Shoes=Riding boots|21,19,20|Wolf cut|Ornament=Feather|19",
            "Ranger|Layer=Brigandine,Wrists=Bracers,Shoes=Tall boots|21,19,20|Wolf cut|Ornament=Feather|19|Kettle hat:Metal=Iron,Plume=Plume|Auto",
        ]),
        ["marlowe"] = ("m 5 5 3 3",
        [
            "Apron|Sleeves=Rolled,Neck=Kerchief,Shoes=Boots,Design=Stripes|0,12,3|Curly||5",
            "Raincoat|Neck=Muffler,Shoes=Wellingtons,Wrists=Gloves|12,3,7|Curly||5",
            "Guard|Layer=Tabard,Wrists=Gloves,Shoes=Tall boots|12,0,3|Curly||5|Nasal helm:Metal=Bronze|Auto",
        ]),
        ["thessaly"] = ("f 3 5 4 0",
        [
            "Blouse and skirt|Bottoms=Banded skirt,Layer=Apron,Neck=Kerchief,Shoes=Sandals,Design=Dots|7,6,9|Pageboy||9",
            "Cardigan|Bottoms=Long skirt,Legwear=Striped socks,Neck=Scarf,Shoes=Boots|6,7,9|Pageboy||9",
            "Tunic|Design=Hem band,Neck=Bandana,Wrists=Bracers,Shoes=Tall boots|6,9,20|Pageboy||9|Cap helm:Metal=Gilt|Auto",
        ]),
        ["bodkin"] = ("m 2 6 2 2",
        [
            "Carpenter|Belt=Tool belt,Layer=Braces,Sleeves=Rolled,Shoes=Work boots,Bottoms=Patched|2,20,3|Messy|Accessory=Goggles|6",
            "Winter|Layer=Vest,Neck=Muffler,Wrists=Fingerless,Shoes=Boots,Bottoms=Patched|2,7,3|Messy|Accessory=Goggles|6",
            "Gambeson|Design=Plain,Layer=Vest,Wrists=Gloves,Shoes=Boots|2,7,3|Messy|Accessory=Goggles|6|Kettle hat:Metal=Steel|Auto",
        ]),
        ["ferrol"] = ("m 4 9 3 0",
        [
            "Waistcoat|Design=Vertical stripes,Layer=Shoulder sash,Neck=Bowtie,Trim=Buttons,Bottoms=Striped trousers,Shoes=Shoes|23,0,13|Side part|Parting=Right|8",
            "Jacket|Neck=Cravat,Trim=Buttons,Wrists=Gloves,Shoes=Lace-ups,Bottoms=Striped trousers|23,0,13|Side part|Parting=Right|8",
            "Doublet|Design=Vertical stripes,Neck=Gorget,Wrists=Gloves,Trim=Piping|23,7,13|Side part|Parting=Right|8|Crested helm:Metal=Bronze|Auto",
        ]),
        ["odalys"] = ("f 4 1 6 0",
        [
            "Pinafore|Bottoms=Long skirt,Sleeves=Elbow,Design=Flower,Neck=Pendant,Shoes=Sandals|9,0,20|Braid|Ornament=Ear flower|7",
            "Cozy|Bottoms=Long skirt,Neck=Scarf,Legwear=Tights,Shoes=Boots,Design=Flower|9,20,18|Braid|Ornament=Ear flower|7",
            "Battle robe|Layer=Cape,Neck=Hood,Wrists=Gloves,Shoes=Boots|9,0,3|Braid|Ornament=Ear flower|7|Mail coif:Metal=Iron|Auto",
        ]),
        ["rook"] = ("m 3 4 1 1",
        [
            "Festival tunic|Design=Diamonds,Layer=Vest,Neck=Kerchief,Bottoms=Breeches,Shoes=Boots|17,0,3|Mullet|Temples=Sideburns|4",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Fingerless,Shoes=Boots|17,0,3|Mullet|Temples=Sideburns|4",
            "Chain mail|Layer=Tabard,Wrists=Gloves,Shoes=Boots|17,0,3|Mullet|Temples=Sideburns|4|Cap helm:Metal=Steel,Plume=Tuft|Auto",
        ]),
        ["yrsa"] = ("f 1 0 5 0",
        [
            "Hiking|Bottoms=Cargo,Layer=Vest,Neck=Bandana,Shoes=Boots,Design=Paw,Wrists=Wristband|6,19,20|Wild mane||0",
            "Winter parka|Layer=Fur mantle,Wrists=Gloves,Shoes=Fur boots|6,0,20|Wild mane||0",
            "Ranger|Layer=Fur mantle,Wrists=Bracers,Shoes=Fur boots|6,19,20|Wild mane||0|Nasal helm:Metal=Iron|Auto",
        ]),
        ["A peddler"] = ("m 3 5 1 1",
        [
            "Merchant|Neck=Cravat,Design=Check,Bottoms=Breeches,Belt=Belt,Trim=Pockets,Shoes=Boots|18,0,21|Messy||5",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Gloves,Shoes=Boots|18,0,21|Messy||5",
            "Jacket|Layer=Vest,Neck=Bandana,Wrists=Gloves,Shoes=Tall boots|18,0,21|Messy||5|Cap helm:Metal=Iron|Auto",
        ]),
        ["A pilgrim"] = ("f 1 1 4 0",
        [
            "Monk robe|Neck=Beads,Shoes=Sandals,Trim=Piping|2,0,3|Bob|Accessory=Headscarf|0",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Shoes=Boots,Wrists=Gloves|2,0,3|Bob|Accessory=Headscarf|0",
            "Battle robe|Neck=Hood,Layer=Cape,Wrists=Wrap,Shoes=Boots|2,0,3|Bob|Accessory=Headscarf|0|Mail coif:Metal=Steel|Auto",
        ]),
        ["A bargee"] = ("m 5 1 3 10",
        [
            "Fisher|Layer=Vest,Bottoms=Rolled up,Shoes=Boots,Sleeves=Rolled,Belt=Rope|12,3,3|Short crop||1",
            "Jacket|Neck=Muffler,Wrists=Gloves,Shoes=Work boots,Trim=Pockets|12,0,3|Short crop||1",
            "Guard|Layer=Vest,Wrists=Strap,Shoes=Boots|12,3,4|Short crop||1|Kettle hat:Metal=Iron|Auto",
        ]),
        ["A courier"] = ("f 1 9 1 0",
        [
            "Tracksuit|Design=Sleeve bands,Bottoms=Shorts,Shoes=Sneakers,Wrists=Wristband|5,0,1|Pixie|Accessory=Headband|0",
            "Hoodie|Design=Emblem,Bottoms=Joggers,Shoes=Boots,Neck=Muffler,Wrists=Fingerless|5,3,0|Pixie|Accessory=Headband|0",
            "Leather jacket|Layer=Jacket,Bottoms=Cargo,Shoes=Lace-ups,Wrists=Fingerless,Belt=Belt|20,5,3|Pixie|Accessory=Headband|0|Nasal helm:Metal=Steel|Auto",
        ]),
        ["A drover"] = ("m 2 3 2 12",
        [
            "Flannel|Design=Check,Layer=Vest,Neck=Bandana,Sleeves=Rolled,Shoes=Work boots|21,20,9|Quiff||3",
            "Cloak and tunic|Layer=Poncho,Neck=Scarf,Wrists=Gloves,Shoes=Boots|21,19,20|Quiff||3",
            "Gambeson|Design=Plain,Layer=Vest,Wrists=Gloves,Shoes=Boots|21,20,3|Quiff||3|Cap helm:Metal=Bronze|Auto",
        ]),
        ["A tinsmith"] = ("f 4 2 3 0",
        [
            "Apron|Sleeves=Rolled,Bottoms=Cargo,Shoes=Boots,Wrists=Strap|2,13,18|Ponytail|Accessory=Goggles|7",
            "Sweater|Layer=Vest,Neck=Scarf,Bottoms=Cargo,Wrists=Fingerless,Shoes=Boots|13,3,18|Ponytail|Accessory=Goggles|7",
            "Blacksmith|Layer=Vest,Wrists=Bracers,Belt=Tool belt,Shoes=Work boots|13,2,18|Ponytail|Accessory=Goggles|7|Great helm:Metal=Iron|Auto",
        ]),
        ["A shepherd"] = ("m 1 4 4 5",
        [
            "Smock|Bottoms=Breeches,Neck=Kerchief,Shoes=Boots,Trim=Pockets|1,0,20|Curtains|Volume=Fluffy|4",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Wrap,Shoes=Boots|1,19,20|Curtains|Volume=Fluffy|4",
            "Tunic|Layer=Fur mantle,Wrists=Bracers,Shoes=Tall boots|1,20,18|Curtains|Volume=Fluffy|4|Nasal helm:Metal=Bronze|Auto",
        ]),
        ["A surveyor"] = ("f 3 6 2 0",
        [
            "Button-up|Layer=Vest,Bottoms=Breeches,Shoes=Lace-ups,Neck=Necktie,Sleeves=Rolled|1,20,18|Side part|Accessory=Glasses|4",
            "Scarf and coat|Neck=Scarf,Trim=Pockets,Wrists=Gloves,Shoes=Riding boots|1,13,20|Side part|Accessory=Glasses|4",
            "Poncho traveler|Layer=Cloak,Wrists=Gloves,Shoes=Riding boots|1,3,20|Side part|Accessory=Glasses|4|Kettle hat:Metal=Steel|Auto",
        ]),
        ["A ferryman"] = ("m 5 8 1 13",
        [
            "Fisher|Layer=None,Bottoms=Rolled up,Shoes=Barefoot,Sleeves=None,Belt=Rope|21,19,20|Short crop||8",
            "Raincoat|Layer=Poncho,Neck=Hood,Shoes=Wellingtons|21,20,9|Short crop||8",
            "Leather armor|Layer=Vest,Sleeves=Rolled,Wrists=Strap,Shoes=Boots,Belt=Rope|18,21,20|Short crop||8|Kettle hat:Metal=Iron,Brim=Narrow|Auto",
        ]),
        ["A midwife"] = ("f 2 5 3 0",
        [
            "Apron|Bottoms=Long skirt,Sleeves=Puffed,Neck=Kerchief,Shoes=Shoes|0,23,13|Bun|Fringe=Curtain|5",
            "Cardigan|Bottoms=Long skirt,Legwear=Tights,Neck=Scarf,Shoes=Boots|23,0,13|Bun|Fringe=Curtain|5",
            "Tunic|Design=Cross,Neck=Hood,Wrists=Wrap,Shoes=Boots|0,13,20|Bun|Fringe=Curtain|5|Mail coif:Metal=Iron|Auto",
        ]),
        ["A bell-ringer"] = ("m 2 7 3 0",
        [
            "Monk robe|Sleeves=Rolled,Shoes=Clogs,Wrists=Wrap,Trim=Piping|12,7,18|Flat top||7",
            "Winter|Neck=Muffler,Layer=Vest,Wrists=Gloves,Shoes=Boots|12,7,3|Flat top||7",
            "Chain mail|Layer=Tabard,Wrists=Gloves,Shoes=Boots,Belt=Rope|12,7,3|Flat top||7|Cap helm:Metal=Gilt|Auto",
        ]),
        ["A glassblower"] = ("f 3 10 5 0",
        [
            "Blacksmith|Layer=Apron,Sleeves=Rolled,Wrists=Cuff,Neck=Bandana,Shoes=Boots|11,3,20|Half-up|Accessory=Bandana|11",
            "Turtleneck|Layer=Vest,Wrists=Gloves,Shoes=Boots,Bottoms=Cargo|11,3,4|Half-up|Accessory=Bandana|11",
            "Leather armor|Layer=Vest,Wrists=Gauntlets,Neck=Gorget,Shoes=Boots|18,11,20|Half-up|Accessory=Bandana|11|Face mask:Metal=Black|Auto",
        ]),
        ["A ropewalker"] = ("m 4 12 2 0",
        [
            "Graphic tee|Design=Diamonds,Bottoms=Striped trousers,Shoes=Barefoot,Wrists=Wrap,Layer=Braces|0,9,5|Curly||12",
            "Sweater|Design=Diamonds,Bottoms=Joggers,Neck=Scarf,Shoes=Boots|9,5,0|Curly||12",
            "Martial artist|Bottoms=Leggings,Shoes=Wraps,Wrists=Wrap,Design=Halves|9,5,0|Curly||12|Face mask:Metal=Iron|Auto",
        ]),
        ["A cheesemonger"] = ("f 1 3 4 0",
        [
            "Apron|Bottoms=Long skirt,Sleeves=Rolled,Design=Check,Neck=Kerchief,Shoes=Clogs|7,0,18|Curly bob||3",
            "Sweater|Bottoms=Long skirt,Layer=Vest,Neck=Scarf,Shoes=Boots|7,18,20|Curly bob||3",
            "Gambeson|Design=Chevrons,Neck=Hood,Wrists=Gloves,Shoes=Boots|7,18,3|Curly bob||3|Cap helm:Metal=Steel|Auto",
        ]),
        ["A lamplighter"] = ("m 3 1 1 6",
        [
            "Waistcoat|Neck=Necktie,Trim=Piping,Bottoms=Striped trousers,Shoes=Lace-ups|21,0,3|Pompadour||1",
            "Scarf and coat|Neck=Muffler,Layer=Cape,Wrists=Gloves,Shoes=Tall boots|21,7,3|Pompadour||1",
            "Guard|Layer=Coat,Wrists=Gloves,Shoes=Tall boots|21,3,4|Pompadour||1|Nasal helm:Metal=Gilt|Auto",
        ]),
        ["A storyteller"] = ("f 5 10 7 0",
        [
            "Festival robe|Design=Moon,Layer=Shoulder sash,Neck=Beads,Wrists=Wrap,Shoes=Sandals,Bottoms=Maxi skirt|14,7,5|Wild mane|Accessory=Headscarf|7",
            "Poncho traveler|Layer=Shawl,Neck=Scarf,Wrists=Gloves,Shoes=Boots|14,7,20|Wild mane|Accessory=Headscarf|7",
            "Battle robe|Design=Star,Layer=Cape,Neck=Gorget,Wrists=Gloves,Shoes=Boots|14,7,3|Wild mane|Accessory=Headscarf|7|Mail coif:Metal=Bronze|Auto",
        ]),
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
        Attire warm = Wearing(who, lines[0], out _);
        Attire cold = Wearing(who, lines[1], out _);
        Attire combat = Wearing(who, lines[2], out HelmetMode mode);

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
