namespace Markwardt.TownSim;

/// <summary>The happenings that need a player in the right place at the right time, and the scenes they play.</summary>
internal sealed partial class Catalog
{
    private OccasionInfo Occasion(string id, string title, string host, string guests, string place, DayPhase phase, int from, int to, string weekdays, string doing, string notice, string recap, string needs = "", string seasons = "", string rewards = "", string gossip = "", int cheer = 4, bool birthday = false)
        => new()
        {
            Id = id,
            Title = title,
            Host = host.Length == 0 ? null : host,
            Guests = Words(guests),
            Place = place,
            Phase = phase,
            From = from,
            To = to,
            Weekdays = [.. Words(weekdays).Select(int.Parse)],
            Seasons = [.. Words(seasons).Select(name => Enum.Parse<Season>(name, true))],
            Needs = Words(needs),
            Doing = doing,
            Notice = notice,
            Recap = recap,
            Rewards = Words(rewards),
            Gossip = gossip.Length == 0 ? null : gossip,
            Cheer = cheer,
            Birthday = birthday,
        };

    private List<OccasionInfo> FolkOccasions()
        =>
        [
            Occasion("market_stalls", "Market stalls", "samira", "teasel marigold hazel tamsin", "market", DayPhase.Morning, 540, 660, "2 5", "setting out stalls at the market", "{host} and the others are setting out stalls on the market square while the morning is young.", "The stalls were busy, and {host} sold out of the good cloth before the bell. You were missed at the haggling.",
                needs: "project:market", rewards: "item:bread:2", gossip: "news_merchant"),
            Occasion("tavern_rehearsal", "Tavern rehearsal", "lark", "juniper mags teasel", "tavern", DayPhase.Afternoon, 900, 1020, "3 6", "rehearsing a song at the tavern", "{host} is running through a new song at the tavern, and the benches are filling up.", "{host} got through the whole song with only one wrong verse. Juniper wept a little, they say.",
                needs: "project:tavern", rewards: "points:20", gossip: "song_juniper_lark"),
            Occasion("campfire_tales", "Campfire tales", "cassius", "marigold hazel finn wren", "plaza", DayPhase.Evening, 1140, 1260, "5", "telling tales round the plaza fire", "{host} has lit the fire on the plaza, and the neighbors are gathering with their cups.", "{host} told the old tale of the bridge builder by the plaza fire, and half the valley stayed past dark to hear it.",
                rewards: "points:20 item:honey:1"),
            Occasion("birthday", "Birthday party", "", "", "door", DayPhase.Afternoon, 900, 1020, "", "hosting a birthday party at their door", "{host} is having friends round to the door for a birthday party.", "{host}'s birthday party was lovely, with a lopsided cake and a great deal of laughing. They will remember you were not there.",
                rewards: "points:40", cheer: 6, birthday: true),
            Occasion("dawn_derby", "Dawn derby", "finn", "halvard dace ivar", "pond", DayPhase.Morning, 400, 500, "6", "taking part in a dawn fishing derby at the pond", "{host} and the anglers are lining the pond bank, with their lines in, before the sun is up.", "{host} took the dawn derby with a perch no longer than a spoon, and a great deal of dignity. Dace is demanding a recount.",
                rewards: "skill:fishing:25 item:bait:5", gossip: "news_fish"),
            Occasion("dusk_lamp", "Lamp lighting", "halvard", "ione finn", "work", DayPhase.Evening, 1090, 1160, "1 4", "lighting the lamp as the day ends", "{host} is climbing the lamp tower, and the neighbors are gathering to watch the light come on.", "{host} lit the lamp with a flourish, and the whole valley saw it from the water. A ship answered from far out, they say.",
                rewards: "points:20", gossip: "news_lamp"),
            Occasion("night_round", "Night round", "sable", "isolde brisa", "plaza", DayPhase.Evening, 1260, 1320, "2 6", "setting out on the night round", "{host} is walking the night round with a lantern, and has room for anybody who wants to come.", "{host} walked the night round and found nothing out of place but a goose. The goose was escorted home.",
                rewards: "points:20 skill:combat:15"),
            Occasion("stargazing", "Stargazing", "ione", "cassius halvard", "mine_entrance", DayPhase.Evening, 1170, 1290, "3", "watching the stars from the mine path", "{host} has spread a blanket on the mine path, and the sky is going clear.", "{host} named every star over the mine path, and made up a few. Cassius wrote some of them down.",
                rewards: "points:20", gossip: "news_star"),
            Occasion("tavern_tales", "Tavern tales", "juniper", "mags lark rowan bram", "tavern", DayPhase.Evening, 1140, 1260, "0 4", "swapping tales by the tavern fire", "{host} has the fire built up, and the tavern is full of people about to say something they should not.", "{host} kept the fire up till late, and the tales got taller by the hour. Bram's was the tallest, and he does not say it was true.",
                needs: "project:tavern", rewards: "points:20 item:berry_tart:1", gossip: "news_stew"),
        ];

    private PlayInfo Gathering(string id, string host, params BeatInfo[] beats)
        => Play(id, host, beats);

    private List<PlayInfo> FolkPlays()
        =>
        [
            Gathering("market_stalls", "samira",
                Say("samira", "Stalls up! Mind the cloth, mind the crates, and for the love of the spice, mind the cat."),
                Say("teasel", "Three bolts of linen and a hat. Do not ask what the hat is for."),
                Say("marigold", "Fresh from the beds, and the dew is still on it. That is the whole sales pitch."),
                Say("hazel", "Eggs. They are still warm. I would not say that of the market, with all this haggling."),
                Say("samira", "Now, a stall must be walked. Pick something, and tell me what you think it is worth."),
                Ask(
                    Answer("heart", true, Say("samira", "A fair price, said kindly. That is the whole trade, and most never learn it.")),
                    Answer("laugh", true, Say("teasel", "Half the price and twice the laughing. Take the hat."))),
                Say("samira", "The market is better with you in it. Take a loaf, and tell no one I was generous.")),
            Gathering("tavern_rehearsal", "lark",
                Say("lark", "Right. The new song. The second verse is a ladder, and I am about to fall off it."),
                Say("juniper", "Sing from the knees. It is where all my best stews come from."),
                Say("mags", "I will keep the count, and I will tell you every wrong note."),
                Say("lark", "One. Two. Three, and a-one!"),
                Emote("lark", "dance"),
                Say("lark", "That is it! That is the song. Did it carry to the back bench?"),
                Ask(
                    Answer("heart", true, Say("lark", "To the back bench and out the door. I could weep. I might. Pass the cloth.")),
                    Answer("dance", true, Say("juniper", "You danced! The song has never had a better review."))),
                Say("lark", "You stay for the performance, then. Front bench. I will sing it to you first.")),
            Gathering("campfire_tales", "cassius",
                Say("cassius", "Gather in, gather in. The fire is lit, and the tale is old, and I will tell it badly."),
                Say("wren", "He does not tell it badly. He tells it slowly. There is a difference."),
                Say("cassius", "Once, a builder was told to bridge a river that did not want a bridge. He asked it nicely, and it said no, and he built it anyway."),
                Say("finn", "And the river, being a river, came round in the end."),
                Say("cassius", "The river came round in the end. They always do. That is the whole tale, and the rest is the wall that stands by it."),
                Ask(
                    Answer("heart", true, Say("cassius", "A good ending needs a good listener. You are one, and I do not say it lightly.")),
                    Answer("laugh", true, Say("marigold", "He has not told the part about the goose, but I will, when the fire is lower."))),
                Say("hazel", "Stay a while. The fire is warm, and the dark can wait.")),
            Gathering("dawn_derby", "finn",
                Say("finn", "Lines in. Nobody speaks, nobody sneezes. The pond hears everything."),
                Say("dace", "I will sneeze if I like. The pond has heard worse."),
                Say("halvard", "The biggest fish of the dawn is always the one that got away. I have made my peace."),
                Say("ivar", "Something is on my line. It is heavy. It is, I think, a boot."),
                Say("finn", "A boot is an entry. We shall count it."),
                Ask(
                    Answer("laugh", true, Say("dace", "A boot takes second place, then. I will want a recount.")),
                    Answer("lookout", true, Say("finn", "Quiet! The big one is circling. Hold your breath."))),
                Say("finn", "That is the derby. The perch wins, the boot places, and the fishers go home hungry. Here is some bait for the next one.")),
            Gathering("dusk_lamp", "halvard",
                Say("halvard", "Up the tower, then. Mind the third step, and the fourth, and please do not lean on the rail."),
                Say("ione", "The first star is out. It is waiting for the lamp, I think."),
                Say("halvard", "Wick, flint, and a little breath. There. Look out over the water."),
                Emote("halvard", "wave"),
                Say("finn", "That is the lamp. Every boat on the water will see it, and know the way."),
                Ask(
                    Answer("heart", true, Say("halvard", "I have lit it every dusk for years, and never once thought anyone watched. Thank you.")),
                    Answer("wave", true, Say("ione", "Wave to the ships. They cannot see you, but they know."))),
                Say("halvard", "Good evening to you. The lamp is lit, and the valley is safe till morning.")),
            Gathering("night_round", "sable",
                Say("sable", "Keep close, keep quiet, and keep your lantern low. The dark does not like being looked at."),
                Say("isolde", "I have the gate side. Brisa has the hedges. You have the tavern and the plaza."),
                Say("brisa", "A goose. It is under the bench. It is looking at us."),
                Say("sable", "Escort it home. Politely. It has done nothing wrong yet."),
                Ask(
                    Answer("lookout", true, Say("sable", "Good eyes. That is a patrol's whole trade. Eyes, and not shouting.")),
                    Answer("laugh", true, Say("isolde", "A goose, and the whole night round holding its breath. I will tell that one at the tavern."))),
                Say("sable", "That is the round. Nothing out of place, and you were a decent hand at it.")),
            Gathering("stargazing", "ione",
                Say("ione", "Lie back. The ground is a little cold, and the sky is a lot of stars, and none of them are in a hurry."),
                Say("cassius", "That one is the plough. That one is the bridge. That one I have no name for."),
                Say("ione", "That one is mine. I named it years ago, and it never complained."),
                Say("halvard", "And that is the lamp, for anyone lost. It points at none of them, and it does not need to."),
                Ask(
                    Answer("heart", true, Say("ione", "Say its name aloud, then, and it will be yours too.")),
                    Answer("lookout", true, Say("cassius", "Look! A falling one. Quick, make a wish, and keep it to yourself."))),
                Say("ione", "Good night, then. The stars will be here tomorrow, and so, I hope, will you.")),
            Gathering("tavern_tales", "juniper",
                Say("juniper", "Pull up a stool. The fire is hot, the stew is hotter, and the first tale is owed by whoever sits down last."),
                Say("bram", "I once forged a horseshoe so large that the horse refused to wear it."),
                Say("mags", "I once heard that, from a man who did not know you."),
                Say("lark", "I have a song about it. It rhymes badly. It is called Bram and the Horseshoe."),
                Say("rowan", "I will say only that the beam held, and the wager is mine."),
                Ask(
                    Answer("laugh", true, Say("juniper", "That is the spirit. Another round, and a bowl for the one who laughed.")),
                    Answer("heart", true, Say("lark", "A good listener is worth a dozen tellers. Come, sit nearer the fire."))),
                Say("juniper", "That is the night. Go home slowly, and mind the dark. The stew is on the house.")),
            .. Villagers.Select(Birthday),
        ];

    private PlayInfo Birthday(VillagerInfo villager)
    {
        string[] friends = [.. FolkTies().Where(tie => (tie.A == villager.Id || tie.B == villager.Id) && tie.Kind is TieKind.Friends or TieKind.Family or TieKind.Coworkers or TieKind.Sweethearts).Select(tie => tie.A == villager.Id ? tie.B : tie.A).Take(2)];
        List<BeatInfo> beats =
        [
            Say(villager.Id, "You came! I was not sure anyone would remember. Come in, come in. There is cake, and it is only slightly lopsided."),
        ];

        foreach (string friend in friends)
        {
            beats.Add(Say(friend, "Many happy returns. I made the cake, and I would like it noted that the lean is deliberate."));
        }

        beats.Add(Say(villager.Id, "I have never been good at being the one at the middle of the table. It is a little warm. I do not mind it."));
        beats.Add(Ask(
            Answer("heart", true, Say(villager.Id, "That is a kind thing to do, and I shall remember it. A great deal of kindness is just turning up.")),
            Answer("dance", true, Say(villager.Id, "A dance! Yes. Round the table, and nobody mention the lopsided cake."))));
        beats.Add(Say(villager.Id, "Thank you for coming. Take a slice. It is lopsided, but it is also the best one."));
        return Play("birthday_" + villager.Id, villager.Id, [.. beats]);
    }
}
