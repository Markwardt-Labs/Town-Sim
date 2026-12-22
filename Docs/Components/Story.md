# Story

`StoryDirector`, `AiStoryteller`, `ScriptedStoryteller`, `StoryWorld` and `WorldDigest` in `Source/Story/`: when the AI is asked, what it is told, and what happens when it does not answer.

## Threads

AI work runs on other threads and reaches the game only through `StoryWorld.Run`, which queues a function for the director's next update on the game's thread. Nothing else on those threads may read or write the state.

## When the AI is asked

- A new day: the authored storyteller adds its bit of life (small events, and now and then a rumor: a letter from `Catalog.Rumors` whose conditions the settlement meets, rested for its own number of days, kept as `rumor_<id>`; a rumor may ask for a season, weather, one or two named neighbors living here, island outposts, bosses felled or still standing, ship refits, docks, lost books found, songs learned, shrine boons, an honor chosen, festivals joined or armor worn, and every condition it gives must hold), then the AI plans. `WorldFacts.PlannedDay` is saved, so loading does not plan a day twice.
- News in the event log: after a quiet spell (at least 120 seconds between reactions), the newest entries, at most four, are sent together. Entries the AI's own tool calls write are not news, or it would keep answering itself.
- Time passing: every 300 seconds (first after 240), when there is no news.
- A talk: at once, one request per exchange. A villager answers one at a time, since several players may be talking to them, and a talk that has ended or moved on while waiting is not asked.

## Failure

A talk waits at most 45 seconds before the authored line is used (running out after waiting behind another player does not count as a failure of the AI); planning and reactions are cancelled after 4 minutes of their own turn, not counting the wait for the one before, and the tools of a turn still running once its day has ended do nothing. A part of an answer the model sends as null reads as empty. After 3 failures in a row the AI is left alone for 10 minutes. The reason shows on the pause screen. Closing a game cancels running work and disposes the sessions without waiting.

## Sessions

`Markwardt.LiveAi` runs the chosen command line tool. One director session (balanced model, low effort) and one voice session per villager (fast model, low effort) are used, each in its own folder under `user://ai/<save>/`, with the session records in `user://ai/sessions/`. Their identifiers are kept in the save and resumed later. A session that cannot be loaded is replaced; what a villager remembers is also in the save, so little is lost. About 3 voice sessions stay open: the longest unused is closed, never one in the middle of an answer.

A resumed session keeps the tool and model server it was made with, so the save records which AI its sessions belong to (`WorldFacts.AiSignature`) and drops them when the host chooses another.

## What the AI knows

The director gets a JSON digest of the settlement, which names the part of the day (`phase`: Morning, Afternoon or Evening, never an hour) and is told in its instructions that the day only moves on when the players choose, so it cannot hurry or advance time. It also says how the player-run systems stand (the supper and its board, the sewing circle, the arena, the Valley Show, the lost books, the birds, snow and sand play, Lantern Night with its lanterns, rockets and kites and the wind, how many have soaked in the Steaming Hollow and who glows (`steamingHollow`), and whether the beacon burns tonight and guides today's fishing) so that it can mention them but never run them. Each resident's entry carries their mood and the dish they are craving today (`cravingToday`). It also says how far the Undervault has been explored, which old machines are sketched and which great works stand or are being built (`undervault`). A voice gets the villager's character as instructions and, with each request, the day, today's sky (and tomorrow's, for the astronomer), mood, hearts, partner, neighbors, its memories (the newest 14 are kept), the songs it has taught and has still to teach, the riddles of brews still unfound (for the alchemist), how the supper stands (for the innkeeper), what the sewing circle asks (for the tailor), how the pit has gone (for the warden), recent news, the settlement's goals and any errand it is waiting on the player for.

Residents are listed with where they are now (`now`) and what they will do in each later part of the day (`later`), and a voice is told the same as `YourActivity` and `YourDayAhead`, so that the director can plan around the day. `set_schedule` takes entries by phase, at most two places for each, and a phase it leaves out keeps its plan; a festival's evening cannot be planned over and `player_home` is only for spouses. Without the AI, `ScriptedStoryteller` answers a greeting from the villager's own lines, with the greetings that fit the current phase (`VillagerInfo.Greetings`) three times as likely as one of those, and each line for the season (`VillagerInfo.SeasonLines`) and remark about the weather (`Catalog.WeatherLines`) twice as likely while it lasts. In a talk, remarks about what the farmer has with them (`Catalog.HeldLines`: a flower, fish, insect, gem, dish or rod in hand, or a hat on) join in.

The digest also lists the ties that matter (`ties`, each with kind and strength), the rumors going round and those the director could start (`rumorsGoingRound`, `rumorsYouMayStart`), the quarrels open (`quarrelsOpen`), the occasions today (`occasionsToday`) and the shops that are shut now (`shopsShutNow`). A voice is also told whether its own shop is shut (`YourShopIsShut`), what it is to the others (`WhatYouAreToTheOthers`) and the rumors it knows (`RumorsYouKnow`).

## What it writes

A letter from the AI may enclose only something small (`IDirectorActions.Giftable`, which the authored storyteller asks too): nothing won as a prize, found only where the way is still shut (`IProvisions.Shut`) or brought home by a trade run, and nothing that sells cheap but is dear to buy or build. What a voice is sent is written out as JSON while still on the game's thread, since the request leaves from another.

What the AI writes lands in labels that grow with their text, so it is cut to length and its line breaks are flattened (a letter keeps its lines, without the empty ones) before it enters the state.

`nudge_bond`, `seed_rumor` and `open_quarrel` change what villagers are to one another and are bounded by the allowances in `IBonds`: two nudges and two rumors a day, a rumor only from the authored pool, a quarrel only one written for that pair, and no more than three open. `ScriptedStoryteller.PlanDay` uses the same three through `IDirectorActions` on some days, so a game without the AI has the same social life.

What it leaves behind is bounded as well as what it says: one chest of its own waits to be found on a map at a time, only a few notes a day go into the event log so that they cannot crowd out what really happened, and awards are neither sent nor asked for.

## Authored voices and stories

The scripted storyteller speaks through `Voices`, which picks a line of a villager by kind (talk, greeting, farewell, idle, a gift loved, liked, taken or disliked, companion) from those whose conditions hold for the farmer and the speaker (`StoryNeeds`: facts, weather, phase, festival, tier, hearts, worn gear, meal, place, skills, mood, illness, danger and more, with the settlement's own conditions as fallback). A line is weighted by its square, rested for its own number of days (`FolkState.Said`), and filled with the farmer's own words (`{player}`, `{meal}`, `{pet}`, `{kin}`, `{remedy}`, `{total:key}`, `{year}`); while a villager is ill only their sick lines are picked.

Story scenes carry `Needs` on the beats, so a line can be told only to those who made an earlier choice. An outcome with `fact:` sets a fact of the world, and later scenes ask for it. A personal story's second act and the sagas use slots: scenes in one slot are alternative endings and the first whose conditions hold is told. `Errands.Chapter` chooses the next scene: the farmer's own story first, then the sagas whose whole cast lives here and which the villager tells.

Festival days have a scene in the afternoon and a scene the next morning that tells how it went and reacts to what the farmer chose. A festival that ends is remembered as the facts `fest_<name>` and `fest_<name>_played`; the year-end scenes read the world's counts. Seasonal letters are posted at the start of the day by `PostSeasonLetters`.

Wanderers at a cart (`Wayfarers`) set an errand of three steps, remembered per farmer and as facts of the world, and bring news of earlier deeds when they come back. Notices (`Notices`) are filled at the board by a command that the host validates.

Ill villagers (`Ailments`) keep to bed until someone gives them the one remedy they need; a villager away on the ferry comes back the next day by letter with a souvenir.

## The town's life

`TownLife` (host-only, run each morning after the episodes) keeps the town's standing, chronicle and happenings in `WorldFacts.Totals`, so nothing new is saved apart from `Annals`, a dated record of up to 300 lines that no page shows.

Standing is derived, not stored per deed: each axis sums weighted counters the game already keeps plus `rep_<axis>`, which buildings (`CivicInfo.Gains`), happenings and scenes add through the `rep` outcome. The level is the number of thresholds reached, so nothing is lost if a source falls. The same morning pass writes the chronicle (a building raised, a neighbor arrived, a boss felled, a festival kept, a level reached), sets the facts that open ferry stops, and sets out the festival dressing and monuments once as `Scenery` objects marked `civic`.

A town happening (`TownEventInfo`) is chosen once per season window by a hash of the year and its id, with a variant by the same hash, one at a time with a two-day gap. Each stage is the first of its day whose needs hold, and its effects are a small verb language (`fact`, `unfact`, `rep`, `gold`, `give`, `ware`, `ring`, `mud`, `mend`, `tidy`, `beasts`, `say`). The decision is an ordinary occasion and festival scene (`tev_<id>`, needing `event:<id>:1`) whose outcome facts the later stages read. The facts an event sets are forgotten when it next begins. `Needs` of voices, plays and activities can ask `rep:<axis>:<n>`, `unlock:<id>`, `event:<id>`, `variant:<n>` and `after:<id>`, and the year-end scenes read the same counts.

The newcomers (`Townsfolk`) are catalog packs assembled once: villager, wardrobe, taste, recruit, tasks, errand, companion, keepsake, chores, kindnesses, chats, plays, story, second act, voice lines, lore page, ties and banter. Their arrival is the condition list `ArrivalNeeds`, held as the building and standing named, not a fixed rule in the settlement. The neighbors' reactions to buildings, standing, happenings and newcomers are ordinary voice lines asking for `project:`, `rep:`, `event:`, `total:` and `villager:`; `DialogueAuditTests` guards length, tokens, repeats and conditions of all dialogue.

