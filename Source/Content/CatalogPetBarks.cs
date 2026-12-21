namespace Markwardt.TownSim;

/// <summary>What pets do when petted, in the character of their kind, and the letters villagers write home from the ferry.</summary>
internal sealed partial class Catalog
{
    // Each line is a kind, then "a" and the affection it needs and the conditions, all separated by spaces, then "|" and the words.
    private PetBark Barked(string kind, string line)
    {
        int bar = line.IndexOf('|', StringComparison.Ordinal);
        string[] head = line[..bar].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return new PetBark { Kind = kind, Affection = int.Parse(head[0][1..]), Needs = [.. head.Skip(1)], Text = line[(bar + 1)..] };
    }

    private List<PetBark> PetBarks()
        =>
        [
            .. new[]
            {
                "a0|{name} gives one polite sniff and decides you will do.",
                "a0|{name} sits and looks at your pocket for a long while.",
                "a0 weather:rain|{name} shakes a puddle off onto your boots.",
                "a0 weather:snow|{name} plows a furrow in the snow with their nose, thrilled.",
                "a0 season:fall|{name} rolls in the leaves and comes up with one on each ear.",
                "a30 hungry|{name} looks from your hand to your face and back, in tragic silence.",
                "a60|{name} leans their whole weight against your knee.",
                "a60 danger|{name} stands in front of you, ears forward, perfectly still.",
                "a100 phase:evening|{name} sighs the long happy sigh of a dog at the end of a day.",
                "a100|{name} drops a stick at your feet and waits, trembling with joy.",
            }.Select(line => Barked("dog", line)),
            .. new[]
            {
                "a0|{name} permits it, with the air of doing you a favor.",
                "a0|{name} looks past your shoulder at something that is not there.",
                "a0 weather:rain|{name} watches the rain from the doorstep and declines your offer to go out in it.",
                "a0 weather:snow|{name} lifts one paw out of the snow, then the other, offended.",
                "a0 season:summer|{name} flops on the warm step and presents a stomach that is a trap.",
                "a30 hungry|{name} sits by an empty bowl and looks at you as if you had hidden it.",
                "a60|{name} bumps your hand with their head, twice, as if filing a report.",
                "a60 danger|{name} flattens low and goes quiet, tail the size of a bottle brush.",
                "a100 phase:night|{name} purrs like a small engine that has just been told it is loved.",
                "a100|{name} kneads your sleeve and falls asleep mid-knead.",
            }.Select(line => Barked("cat", line)),
            .. new[]
            {
                "a0|{name} freezes, then thumps once, which means they have thought about it.",
                "a0|{name} wrinkles their nose at you, a great deal, for a very small reason.",
                "a0 weather:rain|{name} sits very flat under a dock leaf and will not discuss it.",
                "a0 weather:snow|{name} hops in a small circle to see whether the white will come off.",
                "a0 season:spring|{name} leaps straight into the air for no reason and lands as if nothing happened.",
                "a30 hungry|{name} looks at your pocket with enormous, unreasonable hope.",
                "a60|{name} lets you stroke the long ears and goes limp as a dropped glove.",
                "a60 danger|{name} thumps the ground hard and bolts behind your boots.",
                "a100|{name} licks your thumb once, solemnly, and returns to being a rabbit.",
            }.Select(line => Barked("rabbit", line)),
            .. new[]
            {
                "a0|{name} tips their head sideways and says something rude, to test you.",
                "a0|{name} repeats the last thing you said, wrong, and with great confidence.",
                "a0 weather:rain|{name} puffs up and sulks, and tells the rain it is wrong.",
                "a0 weather:snow|{name} whistles the first bars of a song about summer.",
                "a0 phase:morning|{name} announces the morning, loudly, several times, to be sure it heard.",
                "a30 hungry|{name} says the word for seed, very sweetly, over and over.",
                "a60|{name} climbs your sleeve and mutters to your ear like a small, loyal spy.",
                "a60 danger|{name} lets out a shriek that has no place in so small a bird.",
                "a100 phase:night|{name} whispers your name, softly, in your own voice, and settles.",
            }.Select(line => Barked("parrot", line)),
            .. new[]
            {
                "a0|{name} considers you with one eye, and does not hurry the decision.",
                "a0|{name} withdraws a little, and then not at all.",
                "a0 weather:rain|{name} is perfectly content, and rather smug about the weather.",
                "a0 weather:snow|{name} has pulled in entirely and wants it known that it is not a rock.",
                "a0 season:summer|{name} stretches a neck out in the sun and looks about sixty years younger.",
                "a30 hungry|{name} moves toward the lettuce at a speed best described as a promise.",
                "a60|{name} lets you rest a finger on the shell and blinks once, slowly.",
                "a60 danger|{name} pulls in at once and is a stone, and a very patient one.",
                "a100|{name} follows your boots for three whole steps, which is a great honor.",
            }.Select(line => Barked("turtle", line)),
            .. new[]
            {
                "a0|{name} curls into a bristly ball and uncurls in stages, to check.",
                "a0|{name} sniffs your finger and approves, with caution.",
                "a0 weather:rain|{name} trundles about the wet leaves, delighted, snuffling at every one.",
                "a0 weather:snow|{name} has gone somewhere warm in their head and is not coming out.",
                "a0 season:fall|{name} carries a leaf about with great seriousness and nowhere to put it.",
                "a30 hungry|{name} snuffles at your boots, then your pocket, then your boots again.",
                "a60|{name} lays the spines flat for you, which is the only compliment they know.",
                "a60 danger|{name} balls up with a hiss, spines out, small and entirely sure of themselves.",
                "a100 phase:evening|{name} makes a faint whistling noise that may be a hedgehog purr.",
            }.Select(line => Barked("hedgehog", line)),
            .. new[]
            {
                "a0|{name} swivels the head the whole way round and ticks, thoughtfully.",
                "a0|{name} blinks two lenses at different speeds, and appears to disapprove of the one.",
                "a0 weather:rain|{name} watches the drops on the glass of one eye and ticks sadly in time.",
                "a0 weather:snow|{name} fluffs the brass feathers against the cold, and whirs a little too loud.",
                "a0 phase:night|{name} lights the two small lamps behind the eyes and gazes at the dark, very pleased.",
                "a60|{name} clicks the beak against your thumb in a pattern that is nearly a tune.",
                "a60 danger|{name} spreads the brass wings with a snap and ticks as fast as it can.",
                "a100|{name} winds down in your hands and ticks once, slowly, as if to say thank you.",
            }.Select(line => Barked("cogowl", line)),
        ];

    private List<SouvenirInfo> Souvenirs()
        =>
        [
            new() { Text = "The ferry was a slow cow of a boat and the gulls were rude, and I had a lovely time. I found this on the quay and thought of you. It still smells of salt.", Item = "shell" },
            new() { Text = "I went across for a button and came back with an opinion about the mainland. It is loud. Take this, the sea left it at the harbor wall, smooth as a thumb.", Item = "sea_glass" },
            new() { Text = "A day of ropes and gulls and bad coffee, and I would not swap it. This piece of coral was in a basket of rubbish, and it looked like it belonged to someone kind.", Item = "coral" },
            new() { Text = "The crossing was rough and I told the sea so. A woman on the quay was selling these for nothing, which is the right price for a thing like this. It is yours.", Item = "seaweed" },
            new() { Text = "The ferryman let me steer for a whole minute. I will not discuss it. I found this on the beach after, and it is the shape of a small hope.", Item = "starfish" },
            new() { Text = "Over to the market town and back in a day. I bought nothing for myself, which is a lie, but I bought this for you, which is true. I hope it travels well.", Item = "driftwood" },
            new() { Text = "I sat on the upper deck and counted whitecaps until I lost my place and began again. The urchin was a gift from a child with very serious hands. Mind the spines.", Item = "sea_urchin" },
            new() { Text = "The mainland has a bakery that sells nothing but crusts, and a line round the corner for it. I joined the line. I did not buy any. I found an oyster instead, for you.", Item = "oyster" },
            new() { Text = "A short trip, a long wind, a letter to myself that I forgot to post. Here is a cockle shell from the tide line, and a promise to tell you about the rest.", Item = "shell" },
            new() { Text = "I spent the whole crossing arguing with a pelican. I lost. It has the better argument and the larger beak. I brought you this, from the harbor steps.", Item = "sea_glass" },
        ];
}
