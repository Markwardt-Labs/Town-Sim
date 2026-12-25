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
            "Carpenter|Belt=Tool belt,Sleeves=Rolled,Shoes=Work boots|5,20,13|Short crop|Ornament=Hair stick|7",
            "Jacket|Neck=Scarf,Wrists=Gloves,Shoes=Work boots,Trim=Pockets|5,0,13|Short crop|Ornament=Hair stick|7",
            "Leather armor|Layer=Brigandine,Belt=Studded,Wrists=Bracers,Shoes=Boots|18,5,13|Short crop||5|Cap helm:Metal=Iron,Cheeks=Guards|Auto",
        ],
        ["marigold"] =
        [
            "Gardener|Bottoms=Capris,Neck=Kerchief,Sleeves=Rolled,Design=Flower,Wrists=Bracelet,Shoes=Clogs|7,9,18|Long wavy|Accessory=Flower|16",
            "Cozy|Bottoms=Long skirt,Neck=Scarf,Legwear=Tights,Shoes=Boots,Wrists=Gloves,Design=Flower|7,9,20|Long wavy|Accessory=Flower|16",
            "Ranger|Layer=Cloak,Wrists=Fingerless,Shoes=Tall boots|9,7,20|Long wavy|Ties=Low ponytail|16|Kettle hat:Metal=Bronze,Brim=Wide,Plume=Plume|Auto",
        ],
        ["bram"] =
        [
            "Blacksmith|Layer=Apron,Sleeves=Rolled,Wrists=Cuff,Neck=Bandana|6,3,20|Bald|Accessory=Goggles|6",
            "Turtleneck|Layer=Vest,Wrists=Gloves,Shoes=Boots|6,3,20|Bald||6",
            "Plate armor|Layer=Tabard,Wrists=Gauntlets,Shoes=Greaves,Neck=Gorget,Belt=Studded|6,2,3|Bald||6|Great helm:Metal=Black,Face=Slit,Plume=Plume|Always",
        ],
        ["sable"] =
        [
            "Hiking|Bottoms=Cargo,Neck=Bandana,Wrists=Wristband,Shoes=Lace-ups,Design=Emblem|21,3,4|Pixie|Accessory=Headband|5",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Gloves,Shoes=Riding boots|21,3,4|Pixie|Accessory=Headband|5",
            "Guard|Layer=Tabard,Neck=Bandana,Wrists=Gloves,Shoes=Riding boots|21,3,4|Pixie|Accessory=Headband|5|Nasal helm:Metal=Steel,Plume=Tuft|Auto",
        ],
        ["finn"] =
        [
            "Fisher|Bottoms=Capris,Shoes=Barefoot,Layer=Vest,Neck=Kerchief,Sleeves=Short|7,12,13|Messy||12",
            "Raincoat|Neck=Muffler,Shoes=Wellingtons,Wrists=Fingerless|7,13,12|Messy||12",
            "Gambeson|Design=Plain,Layer=Pauldrons,Neck=Gorget,Wrists=Gloves,Shoes=Tall boots|7,12,13|Messy||12|Kettle hat:Metal=Steel,Brim=Narrow,Plume=Tuft|Auto",
        ],
        ["elowen"] =
        [
            "Sundress|Shoes=Barefoot,Design=Flower,Neck=Beads,Wrists=Bracelet,Trim=Lace|10,0,18|Long straight|Accessory=Flower crown|9",
            "Cozy|Bottoms=Long skirt,Neck=Scarf,Legwear=Tights,Shoes=Boots,Wrists=Gloves,Design=Hem band|10,0,20|Long straight|Accessory=Flower crown|9",
            "Cloak and tunic|Layer=Cloak,Wrists=Gloves,Shoes=Tall boots|10,0,20|Long straight|Braids=Crown braid|9|Mail coif:Metal=Steel,Cap=None|Auto",
        ],
        ["juniper"] =
        [
            "Bodice and skirt|Bottoms=Long skirt,Layer=Apron,Sleeves=Puffed,Shoes=Clogs,Neck=Kerchief|17,5,0|Curly|Accessory=Headband|0",
            "Bodice and skirt|Bottoms=Long skirt,Layer=Shawl,Sleeves=Long,Neck=Scarf,Shoes=Boots|17,5,0|Curly|Accessory=Headband|0",
            "Leather armor|Layer=Vest,Neck=Bandana,Wrists=Strap,Shoes=Boots,Belt=Rope,Sleeves=Rolled|17,5,20|Curly|Accessory=Headband|0|Cap helm:Metal=Bronze,Plume=Tuft|Auto",
        ],
        ["cassius"] =
        [
            "Scholar robe|Design=Letters,Trim=Piping,Neck=Cravat,Wrists=Watch,Shoes=Lace-ups|13,7,3|Slicked back||5",
            "Scarf and coat|Neck=Scarf,Wrists=Gloves,Shoes=Riding boots,Trim=Buttons|13,7,3|Slicked back||5",
            "Doublet|Layer=Cloak,Neck=Gorget,Wrists=Gloves,Trim=Piping|13,7,3|Slicked back||5|Great helm:Metal=Gilt,Face=Raised,Plume=Plume|Auto",
        ],
        ["hazel"] =
        [
            "Overalls|Bottoms=Trousers,Shoes=Boots,Neck=Bandana,Sleeves=Rolled,Wrists=Wristband,Design=Patches|12,0,18|Braid|Side=Right|12",
            "Jacket|Neck=Fur collar,Wrists=Gloves,Shoes=Tall boots,Trim=Pockets|12,0,20|Braid|Side=Right|12",
            "Leather armor|Layer=Vest,Neck=Bandana,Wrists=Strap,Shoes=Riding boots,Belt=Belt|18,12,20|Braid|Side=Right|12|Kettle hat:Metal=Iron,Brim=Wide,Plume=None|Auto",
        ],
        ["tamsin"] =
        [
            "Summer|Bottoms=Shorts,Shoes=Sneakers,Wrists=Strap,Sleeves=Short,Layer=Vest,Design=Letters|7,3,18|Spiky|Accessory=Goggles|7",
            "Hoodie|Design=Star,Bottoms=Cargo,Shoes=Boots,Wrists=Fingerless,Neck=Muffler,Trim=Pockets|7,3,20|Spiky|Accessory=Goggles|7",
            "Leather jacket|Layer=Jacket,Bottoms=Cargo,Shoes=Work boots,Wrists=Fingerless,Belt=Studded,Neck=Bandana|3,7,4|Spiky|Accessory=Goggles|7|Kettle hat:Metal=Bronze,Brim=Narrow,Plume=Ridge|Auto",
        ],
        ["wren"] =
        [
            "Flannel|Design=Check,Bottoms=Rolled up,Sleeves=Rolled,Wrists=Wristband,Shoes=Boots,Layer=Braces|0,18,5|Ponytail|Ornament=Bell|5",
            "Jacket|Neck=Fur collar,Wrists=Gloves,Shoes=Tall boots,Trim=Pockets|18,5,20|Ponytail|Ornament=Bell|5",
            "Leather armor|Neck=Bandana,Wrists=Bracers,Shoes=Tall boots,Belt=Belt|18,0,20|Ponytail||5|Cap helm:Metal=Steel,Cheeks=None,Plume=None|Auto",
        ],
        ["orrin"] =
        [
            "Overalls|Sleeves=Rolled,Wrists=Strap,Shoes=Work boots,Neck=Bandana,Design=Patches|20,1,3|Buzz|Accessory=Headband|12",
            "Poncho traveler|Layer=Poncho,Neck=Scarf,Wrists=Gloves,Shoes=Boots|18,1,3|Buzz|Accessory=Headband|12",
            "Blacksmith|Layer=Vest,Wrists=Bracers,Sleeves=Rolled,Belt=Tool belt,Shoes=Work boots|1,20,3|Buzz|Accessory=Headband|12|Nasal helm:Metal=Iron,Plume=None|Always",
        ],
        ["samira"] =
        [
            "Festival tunic|Design=Chevrons,Trim=Fringe,Layer=Shoulder sash,Neck=Beads,Wrists=Bangles,Shoes=Sandals,Bottoms=Capris|10,17,18|Bun|Accessory=Headband|16",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Gloves,Shoes=Riding boots|10,17,18|Bun|Accessory=Headband|16",
            "Scale armor|Layer=Scales,Wrists=Bracers,Shoes=Tall boots,Belt=Belt|19,10,17|Bun|Accessory=Headband|16|Nasal helm:Metal=Gilt,Plume=Tuft|Auto",
        ],
        ["ione"] =
        [
            "Scholar robe|Design=Star,Trim=Embroidery,Neck=Pendant,Wrists=Watch,Shoes=Slippers|14,7,3|Bob|Accessory=Circlet|7",
            "Cozy|Design=Moon,Neck=Scarf,Bottoms=Long skirt,Shoes=Boots,Wrists=Fingerless|14,0,3|Bob|Accessory=Circlet|7",
            "Battle robe|Layer=Pauldrons,Neck=Gorget,Wrists=Gauntlets,Shoes=Tall boots,Design=Star|14,7,3|Bob|Accessory=Circlet|7|Crested helm:Metal=Gilt,Crest=Wings,Plume=None|Auto",
        ],
        ["lark"] =
        [
            "Doublet|Design=Sleeve bands,Neck=Ruff,Trim=Piping,Shoes=Shoes|15,7,13|Afro|Accessory=Headband|7",
            "Cloak and tunic|Layer=Cloak,Neck=Scarf,Wrists=Fingerless,Shoes=Riding boots,Bottoms=Leggings|15,7,13|Afro|Accessory=Headband|7",
            "Gambeson|Design=Diamonds,Wrists=Gloves,Shoes=Tall boots|15,7,13|Afro|Accessory=Headband|7|Cap helm:Metal=Gilt,Plume=Plume,Cheeks=None|Auto",
        ],
        ["odile"] =
        [
            "Lab coat|Layer=Coat,Neck=Bowtie,Wrists=Watch,Shoes=Sneakers|0,9,3|Wild mane|Accessory=Goggles|9",
            "Turtleneck|Layer=Coat,Design=Band,Wrists=Gloves,Shoes=Boots|9,0,3|Wild mane|Accessory=Goggles|9",
            "Leather armor|Layer=Vest,Neck=Gorget,Wrists=Gauntlets,Shoes=Boots,Belt=Studded|9,0,3|Wild mane|Accessory=Goggles|9|Face mask:Metal=Black,Face=Grim,Plume=None|Auto",
        ],
        ["teasel"] =
        [
            "Merchant|Neck=Bowtie,Bottoms=Wide trousers,Wrists=Watch,Shoes=Shoes,Trim=Piping,Belt=Sash|16,0,13|Bowl|Accessory=Headband|7",
            "Suit|Neck=Scarf,Trim=Buttons,Design=Check,Wrists=Gloves|16,0,13|Bowl|Accessory=Headband|7",
            "Gambeson|Design=Chevrons,Neck=Gorget,Wrists=Gloves,Shoes=Tall boots|16,13,3|Bowl|Accessory=Headband|7|Mail coif:Metal=Iron,Cap=Iron cap|Auto",
        ],
        ["halvard"] =
        [
            "Sailor|Design=Anchor,Bottoms=Wide trousers,Shoes=Boots,Neck=Kerchief,Wrists=Watch|13,0,20|Receding||5",
            "Turtleneck|Layer=Coat,Wrists=Gloves,Shoes=Boots|0,13,20|Receding||5",
            "Jacket|Trim=Epaulettes,Neck=Bandana,Wrists=Gloves,Shoes=Tall boots|13,0,3|Receding||5|Cap helm:Metal=Steel,Trim=Gold band,Cheeks=Guards|Auto",
        ],
        ["yarrow"] =
        [
            "Bathrobe|Shoes=Wooden sandals,Sleeves=Elbow,Bottoms=Capris|11,0,23|French twist||11",
            "Festival robe|Design=Hem band,Bottoms=Wide trousers,Layer=Shawl,Neck=Scarf,Shoes=Slippers|11,0,23|French twist||11",
            "Martial artist|Bottoms=Wide trousers,Shoes=Barefoot,Wrists=Wrap,Design=Sleeve bands|11,0,3|French twist||11|Kettle hat:Metal=Bronze,Brim=Wide,Plume=None,Trim=Gold band|Auto",
        ],
        ["pell"] =
        [
            "Button-up|Layer=Shoulder sash,Bottoms=Shorts,Shoes=Sneakers,Wrists=Wristband,Sleeves=Short,Trim=Pockets|12,0,3|Feathered||5",
            "Tracksuit|Design=Band,Bottoms=Joggers,Shoes=Boots,Wrists=Fingerless,Neck=Hood|12,0,3|Feathered||5",
            "Ranger|Layer=Cloak,Neck=Bandana,Wrists=Bracers,Shoes=Riding boots|12,0,3|Feathered||5|Nasal helm:Metal=Black,Plume=Ridge|Auto",
        ],
        ["mags"] =
        [
            "Graphic tee|Design=Stripes,Bottoms=Trousers,Shoes=Boots,Neck=Kerchief,Wrists=Watch|0,13,13|Curly bob|Accessory=Bandana,Streaks=Pale streak|5",
            "Winter|Design=Stripes,Neck=Muffler,Wrists=Gloves,Shoes=Boots|13,5,3|Curly bob|Accessory=Bandana,Streaks=Pale streak|5",
            "Chain mail|Layer=Brigandine,Neck=Bandana,Wrists=Bracers,Shoes=Riding boots,Belt=Rope|13,0,3|Curly bob|Accessory=Bandana,Streaks=Pale streak|5|Kettle hat:Metal=Bronze,Brim=Narrow,Plume=Plume|Auto",
        ],
        ["tobias"] =
        [
            "Smock|Layer=Apron,Sleeves=Rolled,Shoes=Boots|23,0,3|Bald||5",
            "Turtleneck|Layer=Vest,Wrists=Gloves,Shoes=Boots|23,3,4|Bald||5",
            "Gambeson|Design=Plain,Neck=Gorget,Wrists=Gloves,Shoes=Tall boots|23,3,4|Bald||5|Face mask:Metal=Steel,Face=Plain,Plume=None|Always",
        ],
        ["isolde"] =
        [
            "Doublet|Bottoms=Breeches,Shoes=Boots,Neck=Cravat,Layer=Shoulder sash,Trim=Epaulettes|17,7,4|Princess curls|Accessory=Bandana|5",
            "Jacket|Trim=Epaulettes,Neck=Cravat,Wrists=Gloves,Shoes=Cuffed boots|17,0,4|Princess curls|Accessory=Bandana|5",
            "Scale armor|Layer=Scales,Shoes=Cuffed boots,Wrists=Bracers,Belt=Studded|17,7,4|Princess curls|Accessory=Bandana|5|Kettle hat:Metal=Black,Brim=Narrow,Plume=Plume,Trim=Gold band|Always",
        ],
        ["brindle"] =
        [
            "Gardener|Neck=Kerchief,Design=Leaf,Sleeves=Elbow,Wrists=Bracelet,Shoes=Sandals|9,0,20|Box braids|Ornament=Leaf|9",
            "Cardigan|Bottoms=Long skirt,Legwear=Tights,Neck=Scarf,Shoes=Boots,Wrists=Gloves|9,0,20|Box braids|Ornament=Leaf|9",
            "Hiking|Bottoms=Cargo,Neck=Bandana,Layer=Vest,Shoes=Boots,Wrists=Wristband,Design=Leaf|9,19,20|Box braids|Ornament=Leaf|9|Cap helm:Metal=Bronze,Cheeks=Guards,Plume=None|Auto",
        ],
        ["fenna"] =
        [
            "Smock|Layer=Apron,Bottoms=Long skirt,Sleeves=Elbow,Shoes=Clogs|14,0,20|Long wavy|Ties=Low bun,Accessory=Headscarf|0",
            "Sweater|Bottoms=Long skirt,Neck=Scarf,Layer=Shawl,Wrists=Wrap,Shoes=Boots|14,20,18|Long wavy|Ties=Low bun,Accessory=Headscarf|0",
            "Monk robe|Layer=Cape,Neck=Hood,Wrists=Wrap,Shoes=Boots|14,0,20|Long wavy|Ties=Low bun,Accessory=Headscarf|0|Mail coif:Metal=Bronze,Cap=None|Auto",
        ],
        ["ottoline"] =
        [
            "Merchant|Neck=Pendant,Bottoms=Breeches,Wrists=Strap,Shoes=Boots,Belt=Belt,Trim=Buttons|18,6,20|Asymmetric bob||6",
            "Leather jacket|Layer=Jacket,Neck=Scarf,Shoes=Tall boots,Wrists=Gloves|18,6,20|Asymmetric bob||6",
            "Leather armor|Layer=Fur mantle,Wrists=Bracers,Shoes=Riding boots,Belt=Studded|18,6,20|Asymmetric bob||6|Nasal helm:Metal=Bronze,Plume=Ridge|Auto",
        ],
        ["soot"] =
        [
            "Hiking|Bottoms=Cargo,Neck=Bandana,Shoes=Boots|2,3,7|Short locs|Accessory=Bandana|7",
            "Jacket|Neck=Muffler,Wrists=Gloves,Shoes=Tall boots|2,7,3|Short locs|Accessory=Bandana|7",
            "Gambeson|Design=Plain,Layer=Pauldrons,Neck=Gorget,Wrists=Gauntlets,Shoes=Greaves|2,7,3|Short locs|Accessory=Bandana|7|Face mask:Metal=Bronze,Face=Plain,Plume=None|Always",
        ],
        ["varga"] =
        [
            "Blacksmith|Layer=Apron,Sleeves=Rolled,Wrists=Cuff,Bottoms=Cargo,Shoes=Work boots|0,20,3|Crew cut||5",
            "Jacket|Layer=Vest,Neck=Muffler,Wrists=Gloves,Shoes=Work boots|20,0,3|Crew cut||5",
            "Scale armor|Layer=Scales,Wrists=Bracers,Shoes=Greaves,Belt=Studded|18,0,3|Crew cut||5|Great helm:Metal=Black,Face=Breaths,Plume=Ridge|Always",
        ],
        ["pyra"] =
        [
            "Apron|Bottoms=Long skirt,Sleeves=Rolled,Neck=Kerchief,Shoes=Clogs|2,5,17|Bouffant|Streaks=Pale streak|5",
            "Winter|Bottoms=Long skirt,Layer=Shawl,Neck=Scarf,Wrists=Gloves,Shoes=Boots|5,2,17|Bouffant|Streaks=Pale streak|5",
            "Battle robe|Layer=Pauldrons,Neck=Hood,Wrists=Gloves,Shoes=Boots|5,6,3|Bouffant|Streaks=Pale streak|5|Nasal helm:Metal=Bronze,Plume=None,Trim=Gold band|Auto",
        ],
        ["brisa"] =
        [
            "Tunic|Layer=Vest,Sleeves=Elbow,Bottoms=Leggings,Shoes=Boots,Neck=Pendant,Design=Hem band|19,20,18|Pigtail braids||12",
            "Winter parka|Layer=Fur mantle,Shoes=Fur boots,Wrists=Gloves|19,0,20|Pigtail braids||12",
            "Ranger|Layer=Fur mantle,Wrists=Bracers,Shoes=Fur boots|19,23,20|Pigtail braids||12|Crested helm:Metal=Steel,Crest=Antlers,Plume=None|Auto",
        ],
        ["ivar"] =
        [
            "Fisher|Layer=Vest,Bottoms=Trousers,Shoes=Boots,Sleeves=Rolled,Belt=Rope|0,6,3|Shaggy||5",
            "Winter|Neck=Muffler,Layer=Vest,Wrists=Gloves,Shoes=Fur boots|0,6,3|Shaggy||5",
            "Gambeson|Design=Plain,Neck=Hood,Wrists=Gloves,Shoes=Boots|0,6,3|Shaggy||5|Crested helm:Metal=Iron,Crest=Horns,Plume=None,Cheeks=Guards|Auto",
        ],
        ["hilde"] =
        [
            "Pinafore|Bottoms=Long skirt,Shoes=Clogs,Legwear=Socks,Sleeves=Puffed|23,0,20|Milkmaid braid||9",
            "Scarf and coat|Neck=Scarf,Wrists=Gloves,Shoes=Tall boots,Trim=Embroidery|23,0,3|Milkmaid braid||9",
            "Battle robe|Design=Cross,Neck=Hood,Wrists=Gloves,Shoes=Boots|23,0,3|Milkmaid braid||9|Mail coif:Metal=Gilt,Cap=Iron cap|Auto",
        ],
        ["ansel"] =
        [
            "Button-up|Layer=Vest,Neck=Cravat,Wrists=Strap,Shoes=Lace-ups,Sleeves=Rolled|21,0,20|Side part|Parting=Right|5",
            "Jacket|Neck=Scarf,Wrists=Gloves,Shoes=Tall boots,Trim=Buttons|21,0,20|Side part|Parting=Right|5",
            "Tunic|Layer=Cloak,Neck=Bandana,Wrists=Strap,Shoes=Riding boots,Sleeves=Long|21,0,20|Side part|Parting=Right|5|Kettle hat:Metal=Steel,Brim=Wide,Plume=Tuft|Auto",
        ],
        ["linden"] =
        [
            "Apron|Bottoms=Long skirt,Neck=Kerchief,Sleeves=Elbow,Shoes=Boots,Design=Stripes|7,0,20|Beehive|Accessory=Flower|7",
            "Sweater|Bottoms=Long skirt,Neck=Scarf,Legwear=Tights,Wrists=Gloves,Shoes=Boots,Design=Stripes|7,20,18|Beehive||7",
            "Gambeson|Design=Stripes,Neck=Hood,Wrists=Gloves,Shoes=Boots|7,20,3|Beehive||7|Mail coif:Metal=Iron,Cap=None|Auto",
        ],
        ["dace"] =
        [
            "Fisher|Layer=Vest,Bottoms=Rolled up,Shoes=Barefoot,Sleeves=Rolled,Belt=Rope|0,9,3|Low tail||5",
            "Raincoat|Neck=Hood,Shoes=Wellingtons,Wrists=Gloves|9,3,20|Low tail||5",
            "Chain mail|Layer=Tabard,Neck=Hood,Wrists=Bracers,Shoes=Boots,Belt=Rope|9,0,3|Low tail||5|Kettle hat:Metal=Iron,Brim=Narrow,Plume=None|Always",
        ],
        ["rue"] =
        [
            "Apron|Bottoms=Long skirt,Sleeves=Rolled,Wrists=Wristband,Shoes=Clogs,Neck=Kerchief|1,8,20|Afro puffs|Accessory=Bandana|8",
            "Winter|Bottoms=Long skirt,Neck=Scarf,Layer=Shawl,Wrists=Gloves,Shoes=Boots|8,1,20|Afro puffs|Accessory=Bandana|8",
            "Leather armor|Layer=Vest,Wrists=Strap,Shoes=Boots,Belt=Rope,Sleeves=Rolled|18,8,20|Afro puffs|Accessory=Bandana|8|Kettle hat:Metal=Bronze,Brim=Narrow,Plume=None|Always",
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
