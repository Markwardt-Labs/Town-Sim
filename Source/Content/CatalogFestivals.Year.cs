namespace Markwardt.TownSim;

/// <summary>The three scenes that look back over the year in the last days of winter, spoken from what the settlement has done.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<FestivalScene> YearScenes()
        =>
        [
            new FestivalScene([Occasion("year_fields", "The year in the fields", "marigold", "hazel yarrow", "farm", DayPhase.Morning, 540, 660, "5", "going over the year's rows at the farm", "{host} has pulled a stool into the farm rows and is counting the year back, a bed at a time.", "{host} counted the year's harvest back to the first seed, and said the number out loud twice, in case it changed.", "dayofseason:26", "Winter", "points:20", cheer: 4)],
                [FestivalPlay("year_fields", "marigold", ["Year {year} is nearly out. Let me count it back. {total:harvest} things pulled from the ground, if the tally is true, and I have no reason to think it is a liar.", "?year:2|Last year I said the number out loud, and it was smaller. The beds are not tired. They are only proud.", "?fact:fest_harvest_fair_played|The fair put a face on the whole thing. Bram said acceptable. I will take that to my grave, and perhaps beyond.", "@hazel And the hens laid on. I have the count, and it is unreasonable. I will not say it. Not in front of the chickens."],
                [Entry("+heart", "fact:resolve_grow;points:50", "Next year, more beds? Yes. A bed is only a very large promise, and I have room for a few more of them."),
                 Entry("laugh", "fact:resolve_rest;skill:farming:40", "Next year, a little rest? That is wise. Even a field must lie fallow, and so must a farmer, now and then."),
                 Entry("wave", "fact:resolve_trade;item:turnip_seeds:5", "Next year, something new? Then take these. A turnip is only a very old argument, and it still has a few good points.")],
                "A year in the ground is only a very long sentence, and every harvest is a comma.")]),
            new FestivalScene([Occasion("year_town", "The year in the town", "samira", "teasel juniper", "market", DayPhase.Morning, 540, 660, "6", "tallying the year at the market", "{host} has a ledger open on the market scale, and a very serious pencil.", "{host} read the year's ledger aloud, and ended with a small cheer for the line that said everyone.", "dayofseason:27", "Winter", "points:20", cheer: 4)],
                [FestivalPlay("year_town", "samira", ["The market ledger, year {year}. {total:festivals} festival turns taken, {total:occasions} small gatherings, and one very long argument about a cart.", "?year:2|Compared to last year? Busier. Louder. More ribbons, fewer arguments. I would call it a good trade.", "?fact:fest_potluck_played|The potluck was a line of its own. It said: eaten. I have never seen a ledger so satisfied.", "@teasel I mended four hundred hems this year. One of them was a flag. It is still flying, and I am quietly smug."],
                [Entry("+heart", "fact:resolve_gather;points:50", "Next year, more feasts and fairs? A town is only a very long invitation. Let us send out more of them."),
                 Entry("laugh", "fact:resolve_quiet;skill:cooking:40", "Next year, a bit quieter? Fair. A town that is always loud forgets what it sounds like. I will keep one evening of silence."),
                 Entry("wave", "fact:resolve_open;item:cloth:4", "Next year, a new stall, a new trade? Then cloth, and a good ribbon to cut. The market is only a shop that has grown a heart.")],
                "A ledger is only a very long thank you, written in numbers.")]),
            new FestivalScene([Occasion("year_ahead", "The year ahead", "cassius", "ione lark", "plaza", DayPhase.Morning, 540, 660, "0", "reading the year back from his notebook on the plaza", "{host} is on the plaza with a notebook, reading the year back and looking, now and then, at the sky.", "{host} read out the whole year from his notebook, and ended on a blank page he said was for the next.", "dayofseason:28", "Winter", "points:20", cheer: 4)],
                [FestivalPlay("year_ahead", "cassius", ["The notebook for year {year} has {total:arc_scenes} pages of the things the neighbors told each other, and {total:saga_scenes} of the things they told in company. It is a very full book.", "?year:2|I have two books now, and I check one against the other. The second is kinder. I think that is the neighbors, and not the paper.", "?fact:fest_starlight_feast_played|The Starlight Feast is on page four. It is smudged. It is a good smudge. It is soup.", "@ione The stars were generous. I counted three new ones, and two that moved. The moved ones I am keeping an eye on."],
                [Entry("+heart", "fact:resolve_learn;points:50", "Next year, more reading, more asking? Yes. A question is a very good seed, and a book is its field."),
                 Entry("laugh", "fact:resolve_wander;skill:foraging:40", "Next year, more wandering, and fewer books? Ha. I will pretend that is a joke. The best books are written in boots."),
                 Entry("wave", "fact:resolve_rest;item:cheesecake", "Next year, only to be here? That is a plan. Here, cheesecake, for the planning. It is the only planning I trust.")],
                "A year is only a very large page, and you have written on it more than you know.")])
        ];
}
