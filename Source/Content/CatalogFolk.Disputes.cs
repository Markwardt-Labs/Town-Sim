namespace Markwardt.TownSim;

/// <summary>The quarrels between villagers a player can hear out and settle.</summary>
internal sealed partial class Catalog
{
    private DisputeInfo Quarrel(string id, string a, string b, string title, string sideA, string sideB, string mediation, string compromise, string item, string wordsA, string wordsB, string needs = "")
        => new()
        {
            Id = id,
            A = a,
            B = b,
            Title = title,
            SideA = sideA,
            SideB = sideB,
            Needs = Words(needs),
            Gossip = "quarrel_" + id,
            Resolutions =
            [
                new ResolutionInfo("a", "Back " + Called(a), wordsA, 14, a, null, null),
                new ResolutionInfo("b", "Back " + Called(b), wordsB, 14, b, null, null),
                new ResolutionInfo("mid", mediation, compromise, 24, null, item.Length == 0 ? null : item, null),
            ],
        };

    private string Called(string villager)
        => char.ToUpperInvariant(villager[0]) + villager[1..];

    private List<DisputeInfo> FolkDisputes()
        =>
        [
        Quarrel("hinge_order", "bram", "sable", "the order for her new blade", "Sable ordered a blade and says it came back dull. Bram says she never told him what she wanted it for.", "Bram says he made it exactly as asked. Sable says she asked for the other thing, and he will not hear it.", "Offer to pay for a second edge", "Bram sharpens it free, and Sable pays for the steel. Both look relieved to have a reason.", "iron_bar", "Bram nods, and holds a little straighter. Sable says nothing for a while, and then leaves.", "Sable nods, and holds a little straighter. Bram says nothing for a while, and then leaves."),
        Quarrel("guard_isolde", "isolde", "sable", "who stands the gate watch", "Isolde says the gate watch is hers by turn, and Sable keeps taking the best hours.", "Sable says Isolde swaps hours behind her back and thinks nobody notices.", "Offer to stand a watch", "You offer to stand a watch yourself. They both laugh, and sort out the roster by the evening.", "", "Isolde nods, and holds a little straighter. Sable says nothing for a while, and then leaves.", "Sable nods, and holds a little straighter. Isolde says nothing for a while, and then leaves."),
        Quarrel("map_bank", "ansel", "cassius", "the map of the river bank", "Ansel says Cassius defaced his map, drawing the bank where it used to be.", "Cassius says the map is wrong, and Ansel will not look at his own survey.", "Offer to walk the bank", "You offer to walk the bank with both of them. The map is wrong in two places, and both of them are pleased to be a little right.", "", "Ansel nods, and holds a little straighter. Cassius says nothing for a while, and then leaves.", "Cassius nods, and holds a little straighter. Ansel says nothing for a while, and then leaves."),
        Quarrel("race_tea", "dace", "finn", "who owes the other a pot of tea", "Dace says Finn lost the race to the far bank and has never paid for the tea.", "Finn says the race was a draw, and Dace knows it.", "Settle it with a pot of tea", "A pot of tea on you, and the matter is closed. They share it on the dock.", "", "Dace nods, and holds a little straighter. Finn says nothing for a while, and then leaves.", "Finn nods, and holds a little straighter. Dace says nothing for a while, and then leaves."),
        Quarrel("haggle_price", "ottoline", "samira", "the price of the gray cloth", "Ottoline says Samira undercut her at the market, and on cloth she dyed herself.", "Samira says Ottoline has been telling buyers her cloth is stolen. She is not sure how to prove it.", "Offer a fair middle price", "You offer a fair middle price. They glare, shake on it, and glare at each other as buyers go by.", "", "Ottoline nods, and holds a little straighter. Samira says nothing for a while, and then leaves.", "Samira nods, and holds a little straighter. Ottoline says nothing for a while, and then leaves."),
        Quarrel("weeds_herbs", "brindle", "elowen", "the weeds on the herb bank", "Brindle says Elowen's herb bank has gone to seed all over his pasture.", "Elowen says the herbs grew first, and Brindle's cows are the trouble.", "Offer a fence and some daffodils", "You offer a few daffodils to mark the line. It is nearly a truce.", "daffodil", "Brindle nods, and holds a little straighter. Elowen says nothing for a while, and then leaves.", "Elowen nods, and holds a little straighter. Brindle says nothing for a while, and then leaves."),
        Quarrel("bang_garden", "elowen", "odile", "the bang at the herb garden", "Elowen says Odile's experiment shook her herb garden, and she lost a month of chamomile.", "Odile says her experiment was a tiny bang, and Elowen's chamomile was already ailing.", "Offer to replant it together", "You offer to help replant the chamomile with both of them. By evening they are arguing about spacing.", "", "Elowen nods, and holds a little straighter. Odile says nothing for a while, and then leaves.", "Odile nods, and holds a little straighter. Elowen says nothing for a while, and then leaves."),
        Quarrel("fence_cows", "hazel", "marigold", "the fence and the cow", "Hazel says Marigold's fence leans over the cow lane, and the cows have noticed.", "Marigold says Hazel's cow leans on the fence, and always has.", "Offer to mend the fence yourself", "You offer to mend the fence yourself. They both stand and watch you do it, and agree it is a fine job.", "", "Hazel nods, and holds a little straighter. Marigold says nothing for a while, and then leaves.", "Marigold nods, and holds a little straighter. Hazel says nothing for a while, and then leaves."),
        Quarrel("hinge_bet", "bram", "rowan", "the wager over the beam", "Bram says Rowan lost the beam wager and has been dodging the cider.", "Rowan says the beam is not down yet, so the wager is not decided.", "Offer to pay for the cider", "You pay for the cider, and they sit and argue over it in a friendly way.", "", "Bram nods, and holds a little straighter. Rowan says nothing for a while, and then leaves.", "Rowan nods, and holds a little straighter. Bram says nothing for a while, and then leaves."),
        Quarrel("stew_credit", "juniper", "mags", "the credit for the pepper stew", "Juniper says Mags took the praise for the pepper stew, which was hers from start to finish.", "Mags says she suggested the pepper, and Juniper never thanked her.", "Offer a bowl for both", "You buy a bowl for each of them. They taste it, and agree it needs more pepper.", "", "Juniper nods, and holds a little straighter. Mags says nothing for a while, and then leaves.", "Mags nods, and holds a little straighter. Juniper says nothing for a while, and then leaves."),
        Quarrel("tune_rights", "lark", "teasel", "the tune that was hummed first", "Lark says Teasel hummed her tune to a customer as her own.", "Teasel says the tune is an old one, and half the valley hums it.", "Ask each to teach the other a verse", "You ask each to teach the other a verse. The tune comes out better with both of them.", "", "Lark nods, and holds a little straighter. Teasel says nothing for a while, and then leaves.", "Teasel nods, and holds a little straighter. Lark says nothing for a while, and then leaves."),
        Quarrel("pots_clay", "pyra", "varga", "the clay for the great pot", "Pyra says Varga took the good clay, and left her the gritty.", "Varga says Pyra took the good clay last time, and keeps count.", "Offer to dig fresh clay", "You offer to fetch fresh clay from the river. They agree to split the haul, and the best of it goes in the middle.", "", "Pyra nods, and holds a little straighter. Varga says nothing for a while, and then leaves.", "Varga nods, and holds a little straighter. Pyra says nothing for a while, and then leaves."),
        Quarrel("hem_stain", "rue", "teasel", "the stain on the third bolt", "Rue says Teasel is blaming her clay for a stain it did not make.", "Teasel says the stain smells of clay and nothing else.", "Offer a clean bolt", "You offer to buy a clean bolt of linen. It is a poor substitute, but it will do.", "", "Rue nods, and holds a little straighter. Teasel says nothing for a while, and then leaves.", "Teasel nods, and holds a little straighter. Rue says nothing for a while, and then leaves."),
        Quarrel("star_dusk", "halvard", "ione", "who keeps the lamp at dusk", "Halvard says Ione keeps moving the lamp, and the ships will not see it.", "Ione says the lamp blocks her star on the clearest evenings.", "Offer to light it together", "You offer to light it together at dusk. They find a spot that serves the ships and the stars.", "", "Halvard nods, and holds a little straighter. Ione says nothing for a while, and then leaves.", "Ione nods, and holds a little straighter. Halvard says nothing for a while, and then leaves."),
        ];
}
