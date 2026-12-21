namespace Markwardt.TownSim;

/// <summary>What each neighbor says to a farmer who is hungry, carries a meal's effect or is ready, or not, for the far places.</summary>
internal sealed partial class Catalog
{
    private static readonly string hungerTalk =
        """
        rowan|hungry|You are walking like a plank that has not been fed. Sit, I have a heel of bread in the apron.
        rowan|hungry|A hungry carpenter measures wrong. A hungry farmer, I expect, plows crooked. Eat something first.
        rowan|starving|Empty as a barrel, you are. Eat, and then tell me what you came for. The work keeps.
        rowan|hearty|That is a good dish working in you. A full belly makes a straight line. I have said so for years.
        rowan|guard|You carry yourself like a man in good oak. Something you ate is turning blows aside, I would wager.
        rowan|bare|If you are heading for the deep floors, put something in you first. A bare stomach and a hard place make a poor joint.
        marigold|hungry|Oh, you look peaky! Has anyone fed you? I have a carrot in my pocket, a very clean one.
        marigold|hungry|Your stomach just spoke up, did you hear it? Mine does that too, in the middle of sentences.
        marigold|starving|You are running on nothing at all! Sir Radish says sit down, and he never says anything.
        marigold|sight|You have a carrot shine about you, eyes bright as lamps. I knew that flatbread would work on someone.
        marigold|hearty|Something hearty in you, I can tell. You are standing like a well rooted bean pole.
        marigold|ring|A ring against the heat, or the cold, or the dark. I would wear mine to bed. Sir Radish would not approve.
        pell|hungry|You are dragging a bit on the route, friend. I keep biscuits in the satchel for exactly this. Take two.
        pell|hungry|A courier learns to hear a stomach from three doors away. Yours is on the third door.
        pell|starving|Do not walk it off. I have seen what happens to a runner who does. Eat, then deliver anything you like.
        pell|speed|You are quick on your feet today. Whatever you ate, I would like the recipe and a head start.
        pell|coolness|Frostpeak road in a good coat and a better dish. That is how I would do it, if I did it. I do not do it.
        pell|bare|If you are going where the road is hot or cold or dark, eat the right thing first. I only carry letters. Meals I trust to you.
        bram|hungry|You look like a cold forge. Feed the fire or it dies. That goes for people too.
        bram|hungry|A tired stomach and a hammer are a bad pair. Eat. I do not say it twice.
        bram|starving|Nothing in you at all. You would not last a minute at the bellows. Go and eat, then come back.
        bram|warmth|I smell pepper and good sense on you. Warmth in the belly, then. The caldera is kind to that sort.
        bram|might|You hit like a man who had a proper dinner. Do not let the anvil see. It gets ideas.
        bram|bare|The volcano does not forgive an empty ring finger or an empty stomach. Ember ring, or a hot dish, or both.
        sable|hungry|You are slower than yesterday. A warden notices. Eat before the road, not after.
        sable|hungry|A hungry patrol makes mistakes. A hungry farmer makes bigger ones. Eat.
        sable|starving|Starving. Stop. Eat. I will watch the gate while you do.
        sable|guard|Something on you turns a blow aside, I can tell by the way you stand. A good meal is armor too.
        sable|warmth|You are dressed for heat by the plate and the dish. Good. Cinder does not give second chances.
        sable|bare|You are heading somewhere harsh with nothing against it. Heat, cold or dark, there is a dish for each. I would carry all three.
        finn|hungry|Hm hm. Your stomach and my stomach are the same bad singers. There is a sandwich in the tackle box.
        finn|hungry|The fish are not the only ones going hungry today, hm. Take the second half of my breakfast.
        finn|starving|Oh, you have not eaten in a long while. The fish know it. They always know. Eat, I will mind your line.
        finn|angler|I smell a fish dish on you. The river will like that. It is the only gossip it enjoys.
        finn|coolness|Cold hands on the water, a warm belly and a dish for the chill. Hm, that is an old fisher's habit.
        finn|ring|A ring on the finger, a rod in the hand. You look ready for the far water. I stay on the bank.
        elowen|hungry|The nettles say you have not eaten. They are rarely wrong, and never subtle.
        elowen|hungry|You are pale at the edges. Sit, I have broth steeping and it is entirely forgiving.
        elowen|starving|Empty. The hedge told me before you came. Sit down and eat slowly. The body distrusts a rush.
        elowen|sight|Your eyes have a lamp in them from something you ate. Carrot, or glowcap. The woods approve.
        elowen|vigor|You carry the smell of a good tonic. The body knits quietly when it is fed properly.
        elowen|bare|Whatever far place you mean to walk, eat for it first. Heat wants one dish, cold another, dark a third. The plants know.
        juniper|hungry|Oh, love, you are hungry as a heron. Sit down this minute, there is a bowl with your name in chalk.
        juniper|hungry|I can hear that stomach from behind the counter. Pull up a stool. It is on the house, whatever it is.
        juniper|starving|Not a crumb in you. I have fed a thousand and I know the face. Sit. Eat. We will talk after the pie.
        juniper|hearty|That is a hearty one you have in you. I can always tell. People stand taller after a proper meal.
        juniper|warmth|Pepper porridge, or I am a bad judge, and I am not. Good for the hot places. You are welcome.
        juniper|bare|Going somewhere hot, or cold, or dark? There is a dish for each on my board. I would not send a dog out bare.
        cassius|hungry|Ah. You have the look of a man who has forgotten luncheon. I know it well. I forgot mine in March.
        cassius|hungry|A scholar and a farmer share one weakness: they eat only when reminded. Consider yourself reminded.
        cassius|starving|Remarkable. A stomach emptied entirely, and still upright. Do eat, for the sake of the footnotes.
        cassius|sight|Your eyes are strikingly clear. The old texts mention certain dishes that sharpen sight in the dark. I believe it now.
        cassius|hearty|A hearty dish, yes. The ancients wrote that a full stomach thinks slower and lasts longer. I find it true.
        cassius|bare|The deeper ruins and the lower floors, I am told, are dark in a way that eats the unprepared. A carrot dish, perhaps.
        hazel|hungry|You look like the Alderman before breakfast. Eat something, you grumble worse than he does.
        hazel|hungry|There is a bun on the sill. Do not look like that. Take it. I am not asking.
        hazel|starving|Nothing in you at all. Sit down on the stool and eat. The cows can wait. So can the world.
        hazel|hearty|You are standing like someone with a proper dinner in them. That is the whole of farming, honestly.
        hazel|guard|Whatever you ate has put some bark on you. Blows will have a harder time of it.
        hazel|bare|If you are going to the deep floors, take food. Real food, not a handful of berries and good intentions.
        tamsin|hungry|My stomach is making a noise I did not build into it. Yours too, I think. Do you have a sandwich on you?
        tamsin|hungry|Quick diagnostic: when did you last eat? If the answer is a long pause, the diagnosis is lunch.
        tamsin|starving|Zero. Zero fullness. I measured. Do not move, I will bring a bun, and then we can both be brilliant again.
        tamsin|miner|Your pickaxe arm is humming. Whatever you ate, I should like to put it in a spring and see.
        tamsin|sight|Your eyes are very large and clear. That is a sight dish if I ever saw one. Ha. Ha. I am sorry.
        tamsin|ring|A ring that turns away heat, or cold, or dark. I would take it apart, but I would also never give it back. Keep it.
        wren|hungry|Notch is sniffing your pockets. He thinks you are hungry. He is a good judge.
        wren|hungry|A dog can tell an empty stomach by the walk. You are limping a bit, in the stomach way.
        wren|starving|You are starved. Sit down with the dogs and eat. They will share. Mostly.
        wren|hearty|You are well fed, I can tell. Notch approves, and Notch is a harsh critic.
        wren|guard|Whatever you ate, you stand like you have a good coat of fur. I like that.
        wren|bare|For the cold floors a dog wears a thick coat. A person wears a dish and a ring. Do not go bare.
        orrin|hungry|Hungry, young one. A mason knows an empty stomach by the way a back bends. Yours is bending.
        orrin|hungry|A good stone and a good meal build the same thing: something that lasts. Go and eat.
        orrin|starving|Nothing in you, and the day yet young. Eat. The mountain does not feed anyone, and never has.
        orrin|warmth|I feel the heat leave you when you eat like that. Good. Floors twenty and below breathe like an oven.
        orrin|sight|There is a lamp behind your eyes. A glowcap dish, I think. The deep floors will not bother you.
        orrin|bare|My knee says there is a hard place coming, and you have nothing against it. A ring, or a dish. Both, if you can.
        samira|hungry|You look like a camel on the last day of the crossing. Sit. Tea. Something to eat. No haggling.
        samira|hungry|An empty stomach drives a bad bargain. I have profited from several. I will not profit from yours today.
        samira|starving|You have nothing in you at all. I will give you bread, and I will not even write it in the book.
        samira|coolness|Cold dish, cold place, a fair trade in the end. You have been planning, I see.
        samira|hearty|A hearty meal in you, yes. A good caravan master always eats before the market opens.
        samira|bare|The worst bargain in the world is a hot road with nothing to drink and nothing against the heat. Take a dish.
        ione|hungry|I forgot to eat again. Saturn was out. Have you eaten? Neither of us has. Let us start with that.
        ione|hungry|Mm. Your stomach and a distant planet both want attention. Have something and look at the sky later.
        ione|starving|You have not eaten in a long while. The stars do not fill the stomach, I have checked.
        ione|sight|Your eyes are clear as a cold night. A good dish for the dark, I think. Take care in the deep floors.
        ione|vigor|You carry the glow of a tonic. The body mends faster under a good moon and a good dinner.
        ione|bare|The deep dark has no stars at all. Take light with you, and a dish against the dark. That is all my astronomy has to say.
        lark|hungry|A hungry bard is a flat note, and a hungry farmer, I imagine, is a bent plow. Eat something, friend.
        lark|hungry|My stomach and I have a duet going. Yours has joined in. We are a fine trio.
        lark|starving|Nothing in the belly and the song gone out. Come, I will fetch bread. We shall both be better for it.
        lark|speed|You are walking in time today, quick and light. Some dish has put a tune in your step.
        lark|warmth|You smell of pepper and ash. A song for the hot places, then. I will think of one.
        lark|ring|A ring against whatever the far places throw. Like a good key signature, it keeps the mood in order.
        odile|hungry|Observation: your stomach is audible. Hypothesis: you are hungry. Experiment: I have toast. Let us test.
        odile|hungry|Starvation is the one experiment I do not recommend. Have a bite. It improves every result.
        odile|starving|Zero! Zero in the stomach. Stop everything. I am handing you a tonic and a slice of toast. Argue later.
        odile|vigor|That is a vigor tonic, or I am a poor chemist. Your color has improved by about three shades.
        odile|sight|Your pupils are doing something interesting. A dish for the dark, I think. I should like to see the recipe.
        odile|bare|The hot floors and the cold floors and the dark floors all eat a stomach alive. Dishes against each, in the pack. That is my advice, and I give it rarely.
        teasel|hungry|I am so sorry, you look hungry, and I did not want to say, and now I have said it. Do have a biscuit.
        teasel|hungry|Oh, forgive me, your stomach has spoken up. I have a small tart. I made it nervously, so it is quite good.
        teasel|starving|Oh dear. Oh dear. You are starved. Sit down, I will find something. I am sorry I did not find it sooner.
        teasel|coolness|Your coat is lovely and your dish is better. A warm lining and a warm belly. I approve, quietly.
        teasel|warmth|You wear the heat well, somehow. I mean the dish. I am sorry, that came out strangely.
        teasel|bare|Going somewhere with no coat for the weather? I would be sorry to see it. A dish, then. Several, perhaps.
        halvard|hungry|You look hollow. The lamp wants oil. The keeper wants bread. So do you. Sit.
        halvard|hungry|Hunger is a fog that sits on the mind. I keep tea and biscuits against it. Take both.
        halvard|starving|Empty. I have seen sailors come to the door like that. Sit. I will warm the broth.
        halvard|sight|Your eyes are clear as a lamp glass. Good. The dark places are not kind to a tired eye.
        halvard|coolness|You are wearing a dish against the cold. The sea has always been kind to those who dress for it.
        halvard|bare|Far shores want a ring or a meal against what lives there. I have written the warnings in the ledger. Read them.
        yarrow|hungry|Oh, you look hungry. There is steamed bread by the pool. It is warm. Please, take it.
        yarrow|hungry|The steam has made me hungry too. We could share the egg. It is a good egg.
        yarrow|starving|You are very empty. Come, sit, I will not make you soak. Only eat. Slowly. There is no hurry.
        yarrow|warmth|You carry warmth in you. That is the best kind. I mean it kindly, not the soak kind.
        yarrow|hearty|A hearty dish, yes. Your shoulders are lower. I like when people eat properly.
        yarrow|bare|If you go to the hot places, take something warm and something cool. I know about hot places. I live in one.
        ansel|hungry|Sorry, I was mapping your stomach. It is on the chart, near the edge, labeled Here Be Hunger.
        ansel|hungry|A hungry surveyor draws crooked coastlines. A hungry farmer plows them. Eat first, always.
        ansel|starving|Your stomach is blank, a terra incognita. Sit down. I have bread, I have cheese, and I have a legend.
        ansel|sight|Your eyes have a lantern to them. A sight dish, then. I mapped the deep floors once. They were all dark.
        ansel|warmth|You smell of ember pepper. I should mark the cinder isles on your chart with a small flame.
        ansel|bare|Every far region I have charted has a hazard written beside it. Heat, cold or dark. Take a ward for each.
        linden|hungry|The bees would not like to see you hungry. They share honey with anyone who looks that thin.
        linden|hungry|You look like a hive in March, low on stores. Here, a spoonful. It is very good for you.
        linden|starving|Empty hive, empty belly. Sit. I will fetch the honey. The bees will understand. Probably.
        linden|hearty|A hearty meal in you, yes. Slow drain, long day. A good hive works the same way.
        linden|coolness|You carry a cold ward, and the bees approve. They cluster against winter the same way.
        linden|bare|The cold floors would not suit a bee, or a beekeeper. A dish against the chill, if you go. A warm one.
        dace|hungry|You look like a man who missed the ferry and the breakfast both. Have a roll. It is dry, but honest.
        dace|hungry|On the water, hunger comes first and the cold second. You have the first. Eat before the second.
        dace|starving|Nothing in you at all. Sit in the boat, I will row slowly, and you will eat.
        dace|coolness|A dish against the chill, and a coat to match. Good. The eels do not forgive the unprepared.
        dace|angler|You smell like fish pie. I like it. The eels tell me it is also what they like.
        dace|ring|A ring on a ferryman's finger, now that is a thing I should like. Cold, I suppose, turned aside. Handy.
        rue|hungry|I forgot lunch again, and so did you, by the look. There is stew by the kiln, still warm.
        rue|hungry|A hungry potter makes thin pots. A hungry farmer plants thin rows. Have a bite.
        rue|starving|You are empty. Sit by the kiln, I will bring something. It will be hot and it will be good.
        rue|warmth|The warmth is in you, I can tell. The kiln has the same look. Good for the hot places.
        rue|hearty|A hearty dish. Slow burn, slow drain. A pot behaves the same way when it is fired well.
        rue|bare|If you go where the ground is hot, take a dish for it. I fire at heat all day. Even I eat first.
        isolde|hungry|Landfolk, you look like a crew on short rations. Eat. A captain does not command a hungry deck.
        isolde|hungry|A hungry sailor makes poor decisions, and poor decisions sink ships. Take the biscuit. Orders.
        isolde|starving|You are starved. Sit down on my deck and eat. I will not have anyone starve under my flag.
        isolde|coolness|You are dressed against the cold, belly and back. Good. The sea has teeth in winter.
        isolde|guard|You carry yourself like a woman in good armor. A good dish is the best armor there is.
        isolde|bare|The far isles have heat and ice and dark. I never sailed to one without a dish or a ring against it.
        mags|hungry|Hungry. Logging it. Cost to correct: one meal. Please take one and I will cross it out.
        mags|hungry|Your stomach has been audible for four minutes. I counted. Eat something and spare the ledger.
        mags|starving|Empty. That is a deficit I cannot let stand. Sit. Eat. I will enter it as a loan.
        mags|hearty|A hearty dish in you. Slow drain, long profit. It is the best investment a stomach can make.
        mags|fortune|You have the look of a lucky one. A fortune dish, I think. I shall note it, for the record.
        mags|bare|Heat, cold and dark are three line items on every island ledger. A dish or a ring against each. Budget accordingly.
        tobias|hungry|Your pulse is fine and your stomach is empty. A standard presentation. Prescription: one meal, immediately.
        tobias|hungry|I diagnose hunger. Treatment is bread and patience. Take the bread. I will supply the patience.
        tobias|starving|Fullness zero. Do not stand up fast. Sit. Eat slowly. I will be watching your color.
        tobias|vigor|You are knitting nicely. Whatever tonic you took, it is working on you at a good pace.
        tobias|warmth|A dish against the heat, hm. A sensible patient. Fewer burns, fewer lectures.
        tobias|bare|The far places ask a great deal of the unprepared body. A dish or a ring against each. I have stitched too many to say otherwise.
        brindle|hungry|You are hungry. I can tell. Not by looking. By the way you are not looking at the pot.
        brindle|hungry|There is a broth. It is bitter. It is also food. Take some.
        brindle|starving|Starving. That is a state with a smell. Sit down. Eat. I will not make conversation.
        brindle|sight|Your eyes are clear. Some herb or other, I suppose. The marsh at night is darker than the deep floors. Almost.
        brindle|vigor|You have the color of a body being mended. A tonic, then. Keep the recipe quiet.
        brindle|bare|Whichever far place you go to, a ring, or a dish, or neither. Neither is the stupid one.
        fenna|hungry|You are hungry. Forgive me, I did not ask. I have bog tea and a soft loaf. Please.
        fenna|hungry|A hungry patient is the easiest to cure. Eat, and the pallor will pass.
        fenna|starving|Oh, you are quite empty. Sit down. Do not rise. I will bring broth, and you will sip it slowly.
        fenna|vigor|You are on the mend, I see. A vigor tonic, I think. The best kind of medicine is the kind you swallow with soup.
        fenna|hearty|A hearty dish. You will not tire so soon. That was always the point of good food.
        fenna|bare|The far floors do harm that a dish can soften. Heat, cold, dark. A bowl for each, before you set out.
        ottoline|hungry|Hungry customers pay more for bread. I will not charge you. This once. Do not mention it.
        ottoline|hungry|Your stomach has just quoted me a price. It is very low. Take something.
        ottoline|starving|Empty. That is a bad bargain for everyone. Sit. Eat. I will put it on no ledger.
        ottoline|fortune|You have the glow of a lucky dish about you. I would pay to have it bottled.
        ottoline|hearty|A hearty dish. Slow drain, long day. I sell the ingredients, you know. Dearly.
        ottoline|bare|Never go to the far places with an empty pack. A ring, a dish, a plan. I sell none of them, but I recommend all.
        soot|hungry|You are hungry. I can tell by the way you breathe. Here. It is hot. Eat while it is.
        soot|hungry|Hunger and the ground share a habit. Both rumble before the trouble. Eat.
        soot|starving|Nothing in you. The ground would not leave a man like that. Sit. Eat. I will keep watch.
        soot|warmth|Pepper in the dish, ash in the bowl. Good. You are warded, I can smell it, and the ground approves.
        soot|guard|Something in you turns the blows. Good. The vents are not kind to a bare chest.
        soot|bare|Heat is not a rumor on the isles. A ring or a hot dish, or the island will take it out of you. It always does.
        pyra|hungry|You look hungry. Sit by the hearth. There is stew. The coals are still hot. Eat while they are.
        pyra|hungry|A tender who does not eat feeds only the fire. Please do not be like me. Eat.
        pyra|starving|You are empty, friend. Sit. Eat. The hearth will not go out for the time it takes.
        pyra|warmth|You carry warmth in you now. Good. The hot floors are kinder to those who do.
        pyra|hearty|A hearty dish, yes. The coals burn slow when they are fed well. So do people.
        pyra|ring|An ember ring on a finger, I see. Good. Heat will not trouble you. Everything else still can.
        varga|hungry|My knees and my stomach both complain. I have bread by the kiln. Take half. Sit down.
        varga|hungry|A hungry glassblower breaks things. A hungry farmer, I suppose, plants them badly. Eat.
        varga|starving|Nothing in you. The glass has a lesson for that: it cracks when the heat is uneven. Eat. Warm slowly.
        varga|warmth|You are dressed for heat inside and out. I like that. A kiln is only a hot day with walls.
        varga|hearty|A hearty dish. Slow burn. That is how the best glass is annealed, and the best days.
        varga|bare|I have seen what the heat does to a man with no ring and no dish. It is not glass that cracks.
        hilde|hungry|You are hungry and underdressed. Sit down. Broth first, scarf after, lecture last.
        hilde|hungry|Cold takes the stomach first. You are well on the way. Drink this. All of it.
        hilde|starving|Starved and cold. You are a patient now, whether you agree or not. Sit. Broth.
        hilde|coolness|You carry a ward against the cold, belly and bone. Good. That is the whole of my medicine, really.
        hilde|hearty|A hearty dish. You will keep your warmth the longer for it. That is what warm food is for.
        hilde|bare|The floes and the cold floors are no place for a bare stomach. A ring, a dish, or best, both. Do not argue.
        brisa|hungry|Hungry. A trapper does not hide it. Eat when you can, because you will not always be able.
        brisa|hungry|There is jerky by the door. Take it. I will not ask what you were thinking, going out empty.
        brisa|starving|Empty. That is how people die out there. Sit. Eat. I will fetch the pot.
        brisa|coolness|You wear a dish against the cold. Good. Fur is for the outside. Food is for the inside.
        brisa|guard|Something in you is turning the blows. Good. A trapper learns to carry armor in the belly.
        brisa|bare|Do not go to the floes or the cold floors bare. A ring or a dish, or both. I have buried people who did.
        ivar|hungry|Hm. I was thinking. You are hungry. I was thinking of a way to say so. That is the way.
        ivar|hungry|The fish are slow and so is my breakfast. There is enough for two. Sit. Eat. It is a good thought.
        ivar|starving|You are very empty. I thought for a long time how to say it. I could not. Eat. Please.
        ivar|coolness|A dish against the cold, and a good one. I have fished the ice forty winters. It is what I would pack.
        ivar|angler|You smell like a good fish dish. The ice would approve. It takes a long time to approve of anything.
        ivar|bare|The cold is a long thought, and it is not kind to the unprepared. A ring, a dish, a coat. In that order.
        """;

    private List<HungerLine> HungerTalk()
        => [.. (hungerTalk + "\n" + hungerTownTalk).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(row => row.Split('|')).Select(parts => new HungerLine(parts[0], parts[1], parts[2]))];
}
