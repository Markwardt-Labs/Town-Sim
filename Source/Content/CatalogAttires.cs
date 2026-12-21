namespace Markwardt.TownSim;

/// <summary>The warm, cold and combat attires of every villager, written by name in the wardrobe's own words.</summary>
internal sealed partial class Catalog
{
    // Each villager has three lines, warm, cold and combat, of: outfit | Axis=Option,... | three colours | hairstyle | Axis=Option,... | hair accent colour,
    // and for combat also | Helmet:Axis=Option,... | Auto or Always. What is shared (body, skin, eyes, hair colour, beard) stays in the villager's look.
    private IReadOnlyDictionary<string, IReadOnlyList<string>> Wardrobes { get; } = new Dictionary<string, IReadOnlyList<string>>
    {
        ["rowan"] =
        [
            "Farmhand|Bottoms=Rolled up,Sleeves=Rolled,Layer=Apron,Wrists=Strap,Neck=Kerchief|5,13,20|Short crop|Accessory=Headband|7",
            "Winter parka|Neck=Muffler,Wrists=Gloves,Shoes=Boots|18,20,3|Short crop||5",
            "Leather armour|Layer=Brigandine,Belt=Studded,Wrists=Gauntlets,Shoes=Greaves|18,20,3|Short crop||5|Cap helm:Metal=Iron,Cheeks=Guards|Auto",
        ],
        ["marigold"] =
        [
            "Gardener|Bottoms=Capris,Neck=Kerchief,Sleeves=Rolled,Design=Flower,Wrists=Bracelet,Shoes=Clogs|7,9,18|Long wavy|Accessory=Flower|16",
            "Cozy|Bottoms=Long skirt,Layer=Shawl,Neck=Scarf,Legwear=Tights,Shoes=Boots,Wrists=Gloves,Trim=Embroidery|9,18,20|Long wavy|Ties=Low bun|7",
            "Ranger|Layer=Cloak,Wrists=Fingerless,Shoes=Tall boots|21,20,18|Fishtail braid||9|Kettle hat:Metal=Bronze,Brim=Wide,Plume=Plume|Auto",
        ],
        ["bram"] =
        [
            "Blacksmith|Layer=Apron,Sleeves=Rolled,Wrists=Cuff,Neck=Bandana|20,0,3|Bald|Accessory=Goggles|5",
            "Jacket|Layer=Vest,Neck=Fur collar,Wrists=Gloves,Shoes=Tall boots,Trim=Pockets|18,3,20|Bald|Accessory=Headband|5",
            "Plate armour|Layer=Plate,Wrists=Gauntlets,Shoes=Greaves,Neck=Gorget,Belt=Studded|3,4,20|Bald||5|Great helm:Metal=Black,Face=Slit|Always",
        ],
        ["sable"] =
        [
            "Hiking|Bottoms=Cargo,Neck=Bandana,Wrists=Wristband,Shoes=Lace-ups,Design=Emblem|21,3,4|Pixie|Accessory=Headband|5",
            "Scarf and coat|Neck=Scarf,Layer=Cape,Wrists=Gloves,Shoes=Riding boots,Trim=Buttons|21,3,4|Pixie|Fringe=Swept left|5",
            "Guard|Layer=Tabard,Neck=Bandana,Wrists=Gloves,Shoes=Riding boots|21,3,4|Pixie||5|Nasal helm:Metal=Steel,Plume=Tuft|Auto",
        ],
        ["finn"] =
        [
            "Fisher|Bottoms=Capris,Shoes=Barefoot,Layer=Vest,Neck=Kerchief,Sleeves=Short|7,12,13|Messy||5",
            "Raincoat|Neck=Muffler,Shoes=Wellingtons,Wrists=Fingerless,Layer=Poncho|7,3,18|Messy||5",
            "Gambeson|Layer=Pauldrons,Neck=Gorget,Wrists=Gloves,Shoes=Tall boots,Design=Diamonds|13,3,20|Quiff||5|Kettle hat:Metal=Steel,Brim=Narrow,Plume=Tuft|Auto",
        ],
        ["elowen"] =
        [
            "Sundress|Shoes=Barefoot,Design=Flower,Neck=Beads,Wrists=Bracelet,Trim=Lace|0,13,18|Long straight|Accessory=Flower crown|9",
            "Cozy|Bottoms=Maxi skirt,Layer=Shawl,Neck=Muffler,Legwear=Stockings,Shoes=Boots,Wrists=Gloves,Design=Moon|18,13,20|Long straight|Accessory=Headscarf|9",
            "Battle robe|Layer=Cloak,Neck=Gorget,Wrists=Wrap,Shoes=Boots,Design=Moon|13,0,20|Chignon||9|Mail coif:Metal=Steel,Cap=None|Auto",
        ],
        ["juniper"] =
        [
            "Chef whites|Layer=Apron,Neck=Kerchief,Shoes=Clogs,Wrists=Wrap,Trim=Buttons|0,3,17|Curly|Accessory=Headband|0",
            "Sweater|Bottoms=Long skirt,Layer=Vest,Neck=Scarf,Legwear=Tights,Shoes=Boots,Wrists=Gloves,Design=Hem band|17,3,20|Curly|Accessory=Headband|0",
            "Leather armour|Layer=Vest,Neck=Bandana,Wrists=Strap,Shoes=Boots,Belt=Rope,Sleeves=Rolled|17,3,20|Bun||0|Cap helm:Metal=Bronze,Plume=Tuft|Auto",
        ],
        ["cassius"] =
        [
            "Scholar robe|Design=Letters,Trim=Piping,Neck=Cravat,Wrists=Watch,Shoes=Lace-ups|13,13,3|Slicked back||5",
            "Scarf and coat|Neck=Scarf,Layer=Cape,Wrists=Gloves,Shoes=Riding boots,Design=Plaid|13,3,20|Slicked back||5",
            "Battle robe|Layer=Cloak,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves,Design=Star|13,0,3|Slicked back||5|Great helm:Metal=Gilt,Face=Raised,Plume=Plume|Auto",
        ],
        ["hazel"] =
        [
            "Overalls|Bottoms=Trousers,Shoes=Boots,Neck=Bandana,Sleeves=Rolled,Wrists=Wristband,Design=Patches|12,0,18|Braid|Side=Right|12",
            "Flannel|Layer=Poncho,Neck=Muffler,Wrists=Gloves,Shoes=Tall boots,Design=Check|5,18,20|Braid||5",
            "Poncho traveler|Layer=Cloak,Neck=Bandana,Wrists=Fingerless,Shoes=Riding boots,Bottoms=Cargo|18,20,3|Braid|Side=Right|3|Kettle hat:Metal=Iron,Brim=Wide,Plume=None|Auto",
        ],
        ["tamsin"] =
        [
            "Summer|Bottoms=Shorts,Shoes=Sneakers,Wrists=Strap,Sleeves=Short,Layer=Vest,Design=Letters|7,3,18|Spiky|Accessory=Goggles|7",
            "Hoodie|Design=Star,Bottoms=Cargo,Shoes=Boots,Wrists=Fingerless,Neck=Muffler,Layer=Vest,Trim=Pockets|14,3,20|Spiky|Accessory=Headphones|7",
            "Blacksmith|Layer=Braces,Wrists=Gloves,Sleeves=Rolled,Bottoms=Cargo,Shoes=Riding boots,Neck=Bandana,Belt=Studded|7,3,18|Pixie|Accessory=Headband|7|Kettle hat:Metal=Bronze,Brim=Narrow,Plume=Ridge|Auto",
        ],
        ["wren"] =
        [
            "Flannel|Bottoms=Rolled up,Sleeves=Rolled,Wrists=Wristband,Shoes=Boots,Layer=Braces,Design=Check|21,0,20|Ponytail|Ornament=Bell|5",
            "Jacket|Neck=Fur collar,Wrists=Gloves,Shoes=Tall boots,Layer=Vest,Trim=Pockets|21,0,20|Ponytail||5",
            "Chain mail|Layer=Mail,Neck=Hood,Wrists=Gloves,Shoes=Tall boots,Belt=Studded|2,3,20|Ponytail||5|Cap helm:Metal=Steel,Cheeks=None,Plume=None|Auto",
        ],
        ["orrin"] =
        [
            "Overalls|Sleeves=Rolled,Wrists=Strap,Shoes=Lace-ups,Neck=Bandana,Design=Patches|18,1,3|Buzz|Accessory=Headband|5",
            "Flannel|Layer=Poncho,Neck=Muffler,Wrists=Gloves,Shoes=Tall boots,Design=Check|18,0,3|Buzz||5",
            "Knight|Layer=Plate,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves|2,3,3|Buzz||5|Crested helm:Metal=Iron,Crest=Spikes,Plume=None,Cheeks=Guards|Always",
        ],
        ["samira"] =
        [
            "Festival tunic|Design=Chevrons,Trim=Fringe,Layer=Sash,Neck=Beads,Wrists=Bangles,Shoes=Sandals,Bottoms=Capris|10,17,18|Bun|Accessory=Headband|16",
            "Raincoat|Neck=Scarf,Wrists=Gloves,Shoes=Riding boots,Layer=Shawl,Design=Hem band|10,17,18|Bun||16",
            "Cloak and tunic|Layer=Cloak,Neck=Bandana,Wrists=Gloves,Shoes=Riding boots|10,17,18|Chignon||16|Nasal helm:Metal=Gilt,Plume=Tuft|Auto",
        ],
        ["ione"] =
        [
            "Scholar robe|Design=Star,Trim=Embroidery,Neck=Pendant,Layer=Sash,Wrists=Watch,Shoes=Slippers|13,0,3|Bob|Accessory=Circlet|0",
            "Cozy|Design=Moon,Layer=Shawl,Neck=Scarf,Legwear=Stockings,Shoes=Boots,Wrists=Fingerless,Bottoms=Long skirt|13,0,3|Bob|Accessory=Headscarf|0",
            "Battle robe|Layer=Cape,Neck=Gorget,Wrists=Gauntlets,Shoes=Tall boots,Design=Star|13,0,3|French twist||0|Crested helm:Metal=Gilt,Crest=Wings,Plume=None|Auto",
        ],
        ["lark"] =
        [
            "Waistcoat|Trim=Buttons,Neck=Bowtie,Wrists=Wristband,Shoes=Shoes,Bottoms=Wide trousers,Design=Plaid|15,0,13|Curly|Accessory=Headband|7",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Fingerless,Shoes=Riding boots,Bottoms=Leggings|15,0,13|Curly||7",
            "Tunic|Layer=Tabard,Neck=Bandana,Wrists=Cuff,Shoes=Riding boots,Bottoms=Leggings,Sleeves=Rolled,Design=Chevrons|15,0,13|Quiff||7|Cap helm:Metal=Gilt,Plume=Plume,Cheeks=None|Auto",
        ],
        ["odile"] =
        [
            "Lab coat|Layer=Apron,Neck=Bowtie,Wrists=Watch,Shoes=Sneakers|0,3,9|Ponytail|Accessory=Goggles|9",
            "Sweater|Design=Chevrons,Bottoms=Cargo,Neck=Muffler,Wrists=Gloves,Shoes=Boots,Layer=Cape|9,3,3|Ponytail||9",
            "Leather armour|Layer=Vest,Neck=Gorget,Wrists=Gauntlets,Shoes=Boots,Belt=Studded,Sleeves=Cuffed|9,3,18|Ponytail||9|Face mask:Metal=Black,Face=Grim,Plume=None|Auto",
        ],
        ["teasel"] =
        [
            "Merchant|Neck=Bowtie,Bottoms=Wide trousers,Wrists=Watch,Shoes=Shoes,Trim=Piping,Belt=Sash|14,3,3|Bowl|Accessory=Headband|9",
            "Waistcoat|Layer=Coat,Neck=Scarf,Wrists=Gloves,Shoes=Lace-ups,Design=Check,Trim=Buttons|14,3,3|Bowl||9",
            "Guard|Layer=Tabard,Neck=Bandana,Wrists=Gloves,Shoes=Tall boots|14,3,3|Wolf cut||9|Mail coif:Metal=Iron,Cap=Iron cap|Auto",
        ],
        ["halvard"] =
        [
            "Sailor|Design=Anchor,Bottoms=Capris,Shoes=Boots,Neck=Kerchief,Wrists=Watch|13,5,21|Short crop||5",
            "Winter|Neck=Muffler,Wrists=Gloves,Shoes=Tall boots,Layer=Poncho,Design=Stripes|13,5,21|Short crop||5",
            "Guard|Layer=Cloak,Neck=Bandana,Wrists=Gloves,Shoes=Cuffed boots|13,5,21|Short crop||5|Great helm:Metal=Iron,Face=Breaths,Plume=None|Auto",
        ],
        ["yarrow"] =
        [
            "Beachwear|Bottoms=Culottes,Shoes=Sandals,Neck=Pearls,Wrists=Bangles,Layer=Sash,Design=Hem band|11,10,19|Shaggy|Accessory=Headband|11",
            "Cozy|Bottoms=Long skirt,Layer=Shawl,Neck=Scarf,Legwear=Socks,Shoes=Mary janes,Design=Dots|11,10,19|Shaggy||11",
            "Berserker|Layer=Braces,Sleeves=Rolled,Wrists=Wristband,Shoes=Boots,Neck=Bandana|11,10,19|Pigtail braids||11|Face mask:Metal=Bronze,Face=Grin,Plume=None|Always",
        ],
        ["pell"] =
        [
            "Button-up|Layer=Sash,Neck=Bandana,Bottoms=Shorts,Shoes=Sneakers,Wrists=Wristband,Sleeves=Short,Trim=Pockets|12,0,3|Slicked back||5",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Gloves,Shoes=Boots,Bottoms=Joggers|12,3,18|Slicked back||5",
            "Ranger|Layer=Brigandine,Wrists=Fingerless,Shoes=Riding boots,Neck=Bandana|12,3,18|Slicked back||5|Nasal helm:Metal=Black,Plume=Ridge|Auto",
        ],
        ["mags"] =
        [
            "Sailor|Bottoms=Skirt,Shoes=Boots,Neck=Necktie,Wrists=Wristband,Layer=Sash,Design=Stripes|18,5,19|Bob|Accessory=Bandana|5",
            "Winter parka|Neck=Fur collar,Wrists=Gloves,Shoes=Boots,Layer=Cape|18,5,19|Bob||5",
            "Chain mail|Layer=Brigandine,Neck=Bandana,Wrists=Cuff,Shoes=Riding boots,Belt=Rope,Bottoms=Kilt,Sleeves=Rolled|18,5,19|Quiff||5|Kettle hat:Metal=Bronze,Brim=Narrow,Plume=Plume|Auto",
        ],
        ["tobias"] =
        [
            "Lab coat|Layer=Vest,Neck=Cravat,Wrists=Watch,Shoes=Lace-ups|0,6,3|Bald||5",
            "Scarf and coat|Neck=Scarf,Layer=Cape,Wrists=Gloves,Shoes=Riding boots,Trim=Buttons|6,3,3|Bald||5",
            "Jacket|Layer=Cloak,Neck=Bandana,Wrists=Gloves,Shoes=Tall boots,Trim=Pockets|6,3,3|Bald||5|Face mask:Metal=Steel,Face=Plain,Plume=None|Always",
        ],
        ["isolde"] =
        [
            "Sailor|Bottoms=Shorts,Design=Chevrons,Neck=Kerchief,Shoes=Boots,Wrists=Wristband,Layer=Sash|0,17,18|Twin tails|Accessory=Bandana|5",
            "Raincoat|Neck=Muffler,Shoes=Wellingtons,Layer=Cape,Wrists=Fingerless|17,3,18|Twin tails||5",
            "Berserker|Layer=Vest,Bottoms=Kilt,Sleeves=Rolled,Wrists=Gauntlets,Shoes=Greaves,Neck=Bandana|17,0,18|Twin tails||5|Crested helm:Metal=Black,Crest=Horns,Plume=None,Cheeks=Guards|Always",
        ],
        ["brindle"] =
        [
            "Gardener|Neck=Kerchief,Design=Leaf,Sleeves=Elbow,Wrists=Bracelet,Shoes=Sandals|9,18,19|Ponytail|Ornament=Leaf|9",
            "Cardigan|Bottoms=Long skirt,Legwear=Tights,Neck=Scarf,Shoes=Boots,Wrists=Gloves|9,3,20|Ponytail||9",
            "Hiking|Bottoms=Cargo,Neck=Bandana,Layer=Vest,Shoes=Boots,Wrists=Wristband,Design=Leaf|9,18,20|Ponytail|Ornament=Leaf|9|Cap helm:Metal=Bronze,Cheeks=None,Plume=Tuft|Auto",
        ],
        ["fenna"] =
        [
            "Island sarong|Design=Leaf,Neck=Beads,Wrists=Bangles,Shoes=Barefoot,Trim=Fringe|10,3,3|Spiky|Accessory=Headband|7",
            "Sweater|Design=Hem band,Bottoms=Cargo,Neck=Scarf,Layer=Shawl,Wrists=Wrap,Shoes=Boots|10,3,3|Spiky||7",
            "Battle robe|Layer=Pauldrons,Neck=Hood,Wrists=Wrap,Shoes=Boots,Design=Star|10,3,3|Pixie|Streaks=Accent streak|7|Mail coif:Metal=Bronze,Cap=None|Auto",
        ],
        ["ottoline"] =
        [
            "Merchant|Neck=Pendant,Bottoms=Capris,Wrists=Strap,Shoes=Shoes,Belt=Sash,Trim=Embroidery|15,0,18|Braid|Side=Right|8",
            "Winter parka|Neck=Fur collar,Wrists=Gloves,Shoes=Cuffed boots,Layer=Cape,Design=Chevrons|15,18,20|Braid|Side=Right|8",
            "Leather armour|Layer=Pauldrons,Neck=Hood,Wrists=Fingerless,Shoes=Riding boots,Belt=Studded,Sleeves=Cuffed|18,0,20|Braid|Side=Right|8|Nasal helm:Metal=Bronze,Plume=Ridge|Auto",
        ],
        ["soot"] =
        [
            "Tunic|Layer=Vest,Sleeves=None,Bottoms=Capris,Neck=Kerchief,Wrists=Wristband,Shoes=Sandals,Design=Hem band|18,0,13|Curly|Accessory=Goggles|7",
            "Jacket|Layer=Cloak,Neck=Muffler,Wrists=Gloves,Shoes=Tall boots,Trim=Piping|18,3,13|Curly||7",
            "Gambeson|Layer=Mail,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves,Design=Chevrons|18,3,13|Flat top|Temples=Sideburns|7|Great helm:Metal=Iron,Face=Cross,Plume=None|Always",
        ],
        ["varga"] =
        [
            "Blacksmith|Layer=Tabard,Sleeves=None,Wrists=Cuff,Neck=Bandana,Bottoms=Cargo,Shoes=Boots|21,0,3|Buzz|Accessory=Goggles|5",
            "Flannel|Layer=Poncho,Neck=Muffler,Wrists=Fingerless,Shoes=Tall boots,Design=Stripes|21,0,3|Buzz||5",
            "Plate armour|Layer=Pauldrons,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves,Belt=Studded|3,4,21|Buzz||5|Great helm:Metal=Black,Face=Breaths,Plume=Ridge|Always",
        ],
        ["pyra"] =
        [
            "Dancer|Bottoms=Capris,Shoes=Barefoot,Wrists=Cuff,Neck=Choker,Belt=Sash,Trim=Fringe,Design=Gradient|5,7,20|Pixie|Accessory=Headband|5",
            "Hoodie|Design=Star,Bottoms=Joggers,Shoes=Boots,Wrists=Fingerless,Neck=Scarf,Trim=Piping|5,3,4|Pixie||5",
            "Chain mail|Layer=Pauldrons,Neck=Bandana,Wrists=Cuff,Shoes=Boots,Belt=Rope,Sleeves=Rolled|5,3,4|Pixie||5|Crested helm:Metal=Bronze,Crest=Wings,Plume=Plume|Auto",
        ],
        ["brisa"] =
        [
            "Summer|Bottoms=Capris,Design=Fish,Shoes=Sandals,Neck=Kerchief,Wrists=Strap,Sleeves=Short|12,3,18|Long straight|Accessory=Headband|12",
            "Winter parka|Neck=Hood,Wrists=Gloves,Shoes=Cuffed boots|12,18,3|Long straight||12",
            "Ranger|Layer=Brigandine,Neck=Bandana,Wrists=Gloves,Shoes=Riding boots|12,18,3|Wolf cut||12|Nasal helm:Metal=Steel,Plume=None|Auto",
        ],
        ["ivar"] =
        [
            "Graphic tee|Design=Fish|6,13,3|Slicked back||5",
            "Raincoat|Neck=Fur collar,Shoes=Cuffed boots,Wrists=Gloves,Layer=Cape,Design=Chevrons|6,3,18|Slicked back||5",
            "Gambeson|Layer=Plate,Neck=Hood,Wrists=Gloves,Shoes=Boots,Design=Plain|6,3,18|Slicked back||5|Cap helm:Metal=Iron,Cheeks=Guards,Plume=Ridge|Auto",
        ],
        ["hilde"] =
        [
            "Pinafore|Design=Flower,Bottoms=Long skirt,Shoes=Clogs,Neck=Pearls,Wrists=Bracelet,Legwear=Socks|13,0,17|Curly|Accessory=Flower|9",
            "Scarf and coat|Neck=Scarf,Layer=Shawl,Wrists=Gloves,Shoes=Tall boots,Bottoms=Leggings,Trim=Embroidery|13,0,17|Curly|Accessory=Headscarf|9",
            "Battle robe|Layer=Pauldrons,Neck=Hood,Wrists=Gloves,Shoes=Greaves,Design=Cross|13,0,3|Bun||9|Mail coif:Metal=Gilt,Cap=Iron cap|Auto",
        ],
        ["ansel"] =
        [
            "Button-up|Layer=Vest,Neck=Cravat,Wrists=Strap,Shoes=Lace-ups,Bottoms=Trousers,Sleeves=Rolled,Trim=Pockets|21,0,20|Side part|Parting=Right|5",
            "Jacket|Neck=Scarf,Wrists=Gloves,Shoes=Tall boots,Trim=Buttons,Layer=Vest|21,0,20|Side part|Parting=Right|5",
            "Tunic|Layer=Cloak,Neck=Bandana,Wrists=Strap,Shoes=Riding boots,Sleeves=Long|21,0,20|Side part||5|Kettle hat:Metal=Steel,Brim=Wide,Plume=Tuft|Auto",
        ],
        ["linden"] =
        [
            "Apron|Bottoms=Maxi skirt,Neck=Kerchief,Sleeves=Elbow,Wrists=Wrap,Shoes=Boots,Design=Flower|7,0,20|Bun|Accessory=Flower|7",
            "Sweater|Bottoms=Maxi skirt,Neck=Scarf,Legwear=Tights,Wrists=Gloves,Shoes=Boots,Design=Hem band|7,18,20|Bun|Accessory=Bandana|7",
            "Gambeson|Layer=Tabard,Neck=Hood,Wrists=Gloves,Shoes=Boots,Design=Diamonds|7,18,20|Bun||7|Mail coif:Metal=Iron,Cap=None|Auto",
        ],
        ["dace"] =
        [
            "Waistcoat|Layer=Sash,Neck=Kerchief,Bottoms=Capris,Shoes=Barefoot,Wrists=Strap,Design=Stripes,Trim=Pockets|7,3,18|Messy||5",
            "Raincoat|Neck=Hood,Shoes=Wellingtons,Wrists=Gloves,Trim=Pockets|7,3,9|Messy||5",
            "Chain mail|Layer=Pauldrons,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves,Belt=Studded|7,3,9|Short crop||5|Kettle hat:Metal=Iron,Brim=Narrow,Plume=None|Always",
        ],
        ["rue"] =
        [
            "Apron|Bottoms=Long skirt,Neck=Bandana,Sleeves=Rolled,Wrists=Wristband,Shoes=Clogs,Design=Stripes|18,23,3|Long wavy|Accessory=Headband|3",
            "Winter|Bottoms=Maxi skirt,Neck=Scarf,Layer=Shawl,Wrists=Gloves,Shoes=Boots,Legwear=Stockings,Design=Diamonds|18,23,3|Long wavy||3",
            "Monk robe|Layer=Cape,Wrists=Wrap,Shoes=Boots,Sleeves=Long,Bottoms=Leggings|3,23,18|Pigtail braids||3|Mail coif:Metal=Black,Cap=Iron cap|Always",
        ],
    };

    private IReadOnlyList<VillagerInfo> Dressed(IReadOnlyList<VillagerInfo> villagers)
    {
        List<VillagerInfo> dressed = [];
        List<string> problems = [];

        foreach (VillagerInfo villager in villagers)
        {
            try
            {
                dressed.Add(Dressed(villager));
            }
            catch (InvalidOperationException problem)
            {
                problems.Add(problem.Message);
            }
        }

        return problems.Count == 0 ? dressed : throw new InvalidOperationException(string.Join("; ", problems));
    }

    private VillagerInfo Dressed(VillagerInfo villager)
    {
        if (!Wardrobes.TryGetValue(villager.Id, out IReadOnlyList<string>? lines) && !TownsfolkWardrobes.TryGetValue(villager.Id, out lines))
        {
            return villager;
        }

        Attire warm = Wearing(villager.Id, lines[0], out _);
        Attire cold = Wearing(villager.Id, lines[1], out _);
        Attire combat = Wearing(villager.Id, lines[2], out HelmetMode mode);

        return villager with { Look = villager.Look.Wearing(warm), Cold = cold, Combat = combat, Helmet = mode };
    }

    private Attire Wearing(string who, string line, out HelmetMode mode)
    {
        string[] parts = line.Split('|');
        int outfit = Wardrobe.Outfits.ToList().FindIndex(item => item.Name == parts[0]);
        int hair = Wardrobe.Hairs.ToList().FindIndex(item => item.Name == parts[3]);

        if (outfit < 0 || hair < 0)
        {
            throw new InvalidOperationException($"{who} wears an outfit or hairstyle that does not exist: {line}");
        }

        int[] colors = [.. parts[2].Split(',').Select(int.Parse)];
        int helmet = 0;
        Choices helmetChoices = default;
        mode = HelmetMode.Auto;

        if (parts.Length > 6)
        {
            string[] named = parts[6].Split(':');
            helmet = Wardrobe.Helmets.ToList().FindIndex(item => item.Name == named[0]);
            helmetChoices = Picked(who, Wardrobe.Helmets[helmet], named[1]);
            mode = Enum.Parse<HelmetMode>(parts[7]);
        }

        return new Attire
        {
            Outfit = outfit,
            OutfitChoices = Picked(who, Wardrobe.Outfits[outfit], parts[1]),
            OutfitColor = colors[0],
            OutfitColor2 = colors[1],
            OutfitColor3 = colors[2],
            Hair = hair,
            HairChoices = Picked(who, Wardrobe.Hairs[hair], parts[4]),
            HairAccent = int.Parse(parts[5]),
            Helmet = helmet,
            HelmetChoices = helmetChoices,
        };
    }

    private Choices Picked(string who, IVariantSet set, string picks)
    {
        Choices choices = default;

        foreach (string pick in picks.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] named = pick.Split('=');
            int axis = set.AxisOf(named[0]);
            int option = axis < 0 ? -1 : set.Axes[axis].Options.ToList().FindIndex(item => item.Name == named[1]);

            if (option < 0)
            {
                throw new InvalidOperationException($"{who} wears {pick}, which {set.Name} does not have");
            }

            choices = choices.With(axis, option);
        }

        return choices;
    }
}
