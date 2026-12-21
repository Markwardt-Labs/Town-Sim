namespace Markwardt.TownSim;

/// <summary>The errands the wanderers set over several visits, and what they have heard of the settlement when they come back.</summary>
internal sealed partial class Catalog
{
    // A step is written as: item wanted, how many | item given, how many | what is asked | what is said when it is handed over. A step may begin with conditions in brackets.
    private IReadOnlyDictionary<string, string[]> TravellerChains { get; } = new Dictionary<string, string[]>
    {
        ["pimm"] =
        [
            "beeswax,3|honey,2|My oldest hive went silent in the frost. Bring wax, and I will see what is left.|Wax to warm the frame. There is a hum. A faint one.",
            "lavender,6|bee_bread,3|The queen wants sweet company. An armful of lavender would do.|She is laying again. Look at that.",
            "sunflower,4|bee_veil,1|The swarm needs flowers to settle on. Sunflowers, if you have them.|The hive is whole. You have my wax and my thanks, in that order.",
        ],
        ["sorrel"] =
        [
            "hay,6|straw_hat,1|I owe the festival a hat and I have no straw. Six bundles of hay would save me.|Hay! Dusty, golden, perfect. A hat for you as well.",
            "cloth,2|beret,1|The hat wants a lining. Two lengths of good cloth.|A lining like silk. Take this beret. It suits you.",
            "feather,5|flower_crown,1|One last thing: a plume. Five feathers, and the finest you can find.|It is the finest hat I have made. Wear the crown, and say nothing.",
        ],
        ["caspian"] =
        [
            "lamp_oil,5|torch,5|There is a lamp on the old road that has burned for forty years. It is low on oil.|Oil in the reservoir. The flame stands up straight again.",
            "beeswax_candle,2|lamp_post,1|The wick wants a better candle to light from. Two, if you can.|It lit on the first touch. I could weep.",
            "crystal,1|ice_lantern,1|A crystal to focus it, and the road will be bright from here to the bridge.|There. A light you can see from three villages. Keep this one.",
        ],
        ["hob"] =
        [
            "clay,10|gold_pan,1|The river brought up a pot, and the pot wants clay to mend it. Ten lumps.|Mended. It holds water again.",
            "sea_glass,3|kaolin,5|There is a bottle in the mud with something rolled up in it. Bring green glass to trade for the cork.|The cork is out. A map, soft as a leaf. Here, kaolin for your pains.",
            "rusty_key,1|ancient_coin,2|The map shows a lock. I have no key. Perhaps you have one that does not fit anything.|It fits. A little box, and two old coins in it. One each.",
        ],
        ["ysolt"] =
        [
            "elderflower,4|dye_crimson,1|I am chasing a colour. It begins in elderflower.|Purple, almost. A grey in it, like rain on a plum.",
            "rosehip,6|cloth,3|The colour wants warmth. Rosehips, six of them.|Warmer. A hint of dawn. I can almost name it.",
            "blackberry,8|angora_cloth,1|One more stain to ground it: blackberries, a basketful.|There. A colour nobody has seen. I will call it after the valley. Take the first cloth.",
        ],
        ["bartholomew"] =
        [
            "flour,10|honeyed_porridge,2|A wedding in the next valley wants a loaf the size of a cartwheel. Ten flour to start.|Rising nicely. It wants company.",
            "egg,6|cheese,2|The glaze wants eggs. Six, and not too clever ones.|Gold as a crown. The couple will weep.",
            "honey,2|honey_cake,3|And a drizzle of honey on the top, if it is no trouble.|Done. They say it fed the whole hall. Take a cake. I made one for you.",
        ],
        ["perrin"] =
        [
            "wood,30|char,8|A good burn wants thirty logs, stacked like a sleeping hedgehog.|Stacked and sealed. Now we wait, and cough.",
            "clay,5|coal,10|The mound wants sealing against the wind. Clay, five lumps.|Sealed tight. The smoke goes straight up. A good omen.",
            "coal,10|iron_bar,3|The first batch to a friend, as is the custom. Ten of coal for the next mound.|You have the first burn. It is the best I have made. Take iron for the road.",
        ],
        ["ilsabet"] =
        [
            "skyberry,2|storm_bell,1|There is a gale coming, three days off, and I have never been wrong. A skyberry or two to steady my nerves.|Calmer now. The bell will tell you first.",
            "feather,4|windcatcher,1|The gale wants a gauge. Feathers, to read the wind.|Read and written. It will turn at dusk.",
            "cloud_cap,1|cloud_globe,1|If you can find a cloud cap, I can show you what the storm is made of.|It was only a little one, after all. Keep the globe. It remembers.",
        ],
        ["kestrel"] =
        [
            "boar_hide,1|hide_cap,1|Judgement needs a new glove. The old one has her name worn through it.|A glove that fits. She approves, which for her is a sneer.",
            "quail_egg,2|arrow,20|She is moulting, and moody. Two quail eggs for her supper.|She ate them like a lord. The mood is better, I think.",
            "trout,3|trapper_hat,1|One last favour: trout. She has her heart set on it.|She flew a circle round the plaza. That is thanks. Here is mine.",
        ],
        ["marlowe"] =
        [
            "sardine,4|smoked_trout,2|They say a ghost walks the old pier on foggy mornings. Sardines draw the cats, and cats see ghosts.|The cats all looked the same way. That is evidence.",
            "sea_salt,4|pickled_mackerel,3|A line of salt across the planks keeps them at bay. Four measures.|Done. The air is cleaner already.",
            "mackerel,3|oilskin_hat,1|Mackerel, to leave out for him. It is only polite.|They were gone by morning. I think he was only hungry. Take this hat. It is dry.",
        ],
        ["odalys"] =
        [
            "mint_herb,4|health_potion,1|There is an old man in the next valley with a cough that has outlasted three doctors. Mint, to begin.|It eased a little. A little is a great deal.",
            "elderflower,4|vigor_tonic,1|The cough wants a cordial. Elderflower, four heads.|He slept the whole night. His daughter wept.",
            "honey,2|health_potion,3|Honey, to sweeten the last of it.|He is on his feet and complaining. The best of signs. These are for you.",
        ],
        ["rook"] =
        [
            "ale,2|tuning_fork,1|A fiddler plays better with company. Two ales, and I will play you the first verse.|A fine verse. It is the verse of a man who forgot the rest.",
            "cheese,2|chime_bar,1|The second verse is somewhere in a wheel of cheese. I am almost sure.|It was not in the cheese. It tasted wonderful all the same.",
            "honey,1|minstrel_cap,1|The last verse comes from a sweet thing, I think. A spoon of honey.|There it is! The third verse, and it is about you. Take the cap.",
        ],
    };

    // News is written as conditions (separated by spaces), then | and the words.
    private IReadOnlyDictionary<string, string[]> TravellerNews { get; } = new Dictionary<string, string[]>
    {
        ["orla"] = ["total:bosses:1|They say something huge fell in the deep, and the whole valley is walking taller.", "total:festivals:2|Two festivals, I hear, and not a seed packet left unsold in the valley."],
        ["wick"] = ["total:festivals:1|Candles sold out in every village this week. Yours was the lit one, they say.", "total:kindnesses:5|A rumour says you leave soup on doorsteps. I did not believe it. I do now."],
        ["dagny"] = ["total:bosses:1|I heard the big one finally fell. The bomb-makers are very put out.", "tier:2|Your forge smoke reaches the pass these days. I smelled it from two ridges away."],
        ["fenwick"] = ["total:voyages:1|They say you have been on the water in a proper boat. About time. I have tales to trade.", "total:champions:1|A champion of the angling cup! I told the whole bank. They told me to stop."],
        ["quill"] = ["total:lessons:1|The valley schooling is the talk of three roads. Some say it was your doing.", "total:arcs_told:3|A good many hearts mended in the valley, I hear. I hold the gossip, and it is lovely."],
        ["moss"] = ["total:festivals:1|Mum says the flower festival was the best one yet. She wants to know who did the daffodils.", "home:1|You have a bigger house now! Can I see the pantry? Only the pantry."],
        ["aldric"] = ["total:voyages:2|Two voyages! The harbour crowd are all saying your name, and it is not the rude one.", "total:docks:1|A dock of your own! I will have to buy you a drink there. A very small one."],
        ["juno"] = ["total:outposts:1|They say you have planted a lantern out past the hedges. I walked by. It is cheerful.", "total:great_works:1|A great work, in the valley! I stopped to look. I am still looking."],
        ["bellamy"] = ["total:expeditions:1|Your expedition is in my charts now, in the margin. In ink. It is an honour.", "total:islands:1|An island of your own on the chart. I drew it twice, for luck."],
        ["tallow"] = ["total:festivals:2|My girls tell me the harvest feast was grand. They want to know who carved the pumpkin.", "total:supper_served:10|They say the tavern is the best in three counties. I lay off my wool for the supper table."],
        ["pimm"] = ["total:festivals:1|The festival drew every bee in the valley. I counted. I had no choice.", "fact:trav_pimm|The hive you saved has a name now. I will not tell it to you. It is private.", "total:recruited:2|New faces in the valley, I hear. The bees like a crowd. I do not."],
        ["sorrel"] = ["total:festivals:1|The festival hats were all the talk. A few of them were mine, I hear.", "fact:trav_sorrel|They say a plume of yours is in the mayor's own hat. I cried in a draper's.", "total:kindnesses:3|Three kindnesses I heard of, and not one by accident. I like a town like that."],
        ["caspian"] = ["total:lanterns:1|You lit a lantern walk! I heard it from three villages. The old road is brighter for it.", "fact:trav_caspian|The old lamp burns bright. I walk past it every year. It never fails to say hello."],
        ["netta"] = ["total:kites:1|A kite in the valley sky! I felt it from the road. The string hummed.", "total:festivals:2|Two festivals, and a balloon in each. I will take the credit. Not all of it."],
        ["hob"] = ["total:panned:5|Word is you have been panning the river. Good. Leave me a little. Only a little.", "fact:trav_hob|The little box is under my bed. I do not open it. I like knowing."],
        ["ysolt"] = ["fact:trav_ysolt|The colour I made with your berries sold out in a day. It has a name, and the name is the valley.", "total:dyes_found:3|Dyes found, I hear, and in a good number. I am envious in a friendly way."],
        ["bartholomew"] = ["fact:trav_bartholomew|The couple sent me a card. It said the loaf lasted till the first snow. In a way.", "total:supper_served:5|The tavern is busy, I hear. I may sell them the dough, and the secret."],
        ["linnet"] = ["total:bird_kinds:5|Five kinds of bird on your feeder! The sparrows are insufferable about it.", "total:festivals:1|A festival in the valley, and the finches never stopped singing. A good sign."],
        ["greta"] = ["total:sets:1|They say you keep a museum. A real one. With a roof. I may weep.", "total:great_works:1|A great work has gone up, and I did not see it built. I am furious, and delighted."],
        ["tobit"] = ["total:bottles:3|A few bottles opened, and a few answered. I like to think I started something.", "total:voyages:1|They say you sailed. I told the sea, and it did not seem surprised."],
        ["perrin"] = ["fact:trav_perrin|The mound burned well. I still smell it in my coat, and I do not mind.", "total:bosses:1|There was a smoke like a mountain over the hills. They say it was your doing. I was impressed."],
        ["ilsabet"] = ["fact:trav_ilsabet|The gale came, as I said. You were ready. I like a farmer who reads a bell.", "total:festivals:1|Fair weather for the festival, they say. I would like that on my card."],
        ["kestrel"] = ["fact:trav_kestrel|Judgement has a nest again. She sends her disapproval and her love.", "total:bosses:1|A great beast fell, I hear. She circled the town for an hour and came back smug."],
        ["marlowe"] = ["fact:trav_marlowe|The pier is quiet of a morning. The cats are fat. I count it as a victory.", "total:voyages:1|You have your own ship! I told the whole harbour. They said I was lying."],
        ["thessaly"] = ["total:fruit:5|An orchard in the valley, I hear. I will be back in the season with a very big basket.", "total:festivals:2|Two festivals, and a fruit stall at each. I am in the wrong business."],
        ["bodkin"] = ["total:great_works:1|A great work, and not a single nail of mine in it. I am quite hurt.", "total:upgrades:3|Your house has been mended three times over. I am out of a job. I am delighted."],
        ["ferrol"] = ["total:festivals:1|The festival coats were all the rage, I hear. A good few of them had my stitching.", "total:recruited:2|New neighbours, and new coats to sew. I see a pattern."],
        ["odalys"] = ["fact:trav_odalys|The old man is walking to market, they tell me. He still coughs. Just to remind us.", "total:kindnesses:3|Three kindnesses, and no fuss about any. That is the best medicine there is."],
        ["rook"] = ["fact:trav_rook|I play the third verse at every inn. They sing the chorus. They get your name right.", "total:songs:3|Three songs sung in your hall, I hear. I would have liked to hear the second one."],
        ["yrsa"] = ["total:expeditions:1|An expedition to the heights! I felt the pass shake. Or perhaps it was my knees.", "total:festivals:1|A winter festival, and not a frostberry left in the valley. I take the credit. Mostly."],
    };

    private IReadOnlyList<VisitorInfo> Told(IReadOnlyList<VisitorInfo> visitors)
        => [.. visitors.Select(visitor => visitor with
        {
            Chain = TravellerChains.TryGetValue(visitor.Id, out string[]? chain) ? [.. chain.Select(Stepped)] : [],
            News = TravellerNews.TryGetValue(visitor.Id, out string[]? news) ? [.. news.Select(Reported)] : [],
        })];

    private VisitorStep Stepped(string line)
    {
        string[] parts = line.Split('|');
        string[] wants = parts[0].Split(',');
        string[] gives = parts[1].Split(',');

        return new VisitorStep { Wants = wants[0], Count = int.Parse(wants[1]), Gives = gives[0], GivesCount = int.Parse(gives[1]), Ask = parts[2], Words = parts[3] };
    }

    private VisitorNews Reported(string line)
    {
        int bar = line.IndexOf('|', StringComparison.Ordinal);
        return new VisitorNews { Needs = [.. line[..bar].Split(' ', StringSplitOptions.RemoveEmptyEntries)], Text = line[(bar + 1)..] };
    }
}
