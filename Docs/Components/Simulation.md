# Simulation

`Simulation`, `SimContext` and the rule classes in `Source/Simulation/`. Together they are the only code that changes a game.

## Chance

The rules draw from one `Random` (`ISimContext.Random`), seeded from the world's seed and day when a game is taken up, so the same save given the same commands plays out the same way in any process.

## Commands

A command comes off the network, so the host takes nothing in it on trust. What belongs to a screen (buying, selling, upgrades, animals, pets, the collection, errands, trade runs, the supper, the board and the mail) is heeded only from a player the host has let at that screen (`PlayerState.Visiting`): by opening a shop or board (`ISimContext.Show`), or by talking with the villager, whose screens open once the talk has ended. It is not asked how near they stand now, since keepers walk off while the screen is up. The visit ends when the menu closes, and on a change of map, a fall, leaving or a new day. Chat is paced on the host: five messages may follow close on one another and one a second after that, and the sender is told when one is held back and gets the line back (a `ChatHeld` event) to send again.

The reeling contest is played on the angler's own screen, so its outcome is the client's word. The host accepts a catch only for a fish it put on the line, and only once: a landing reported sooner than the gauge could fill is a fish that got away, and a chest is won only if one was snagged and there was time to hook it. That time is the line's own countdown, which waits while the world holds still; lag only ever makes a result arrive later.

## Stepping

A step with no connected players does nothing. While every connected player has a menu or a talk open, villagers, enemies, farm animals, pets, insects, arrows, lit fuses, the floor traps' clock and evening spawning hold still, as does a line in the water; pickups and other activities already under way go on. Time of day does not run: `GameState.Phase` (morning, afternoon or evening) only changes when everyone standing is ready to move on, and the day ends in the evening when they are, or once all players are asleep or downed with at least one asleep. `GameState.Minutes` is derived from the phase (8, 14 and 20 o'clock) so that rules and saves written in minutes still read a sensible value. A downed player gets up when their timer runs out, or at once when everyone connected is down, which is judged before anyone is woken so that they all rise together.

Walking is held state: a `Move` command sets a heading that applies every step until replaced, and is taken even from a downed player so that a key let go then is not missed. Moving cancels sleeping and casting. Headings are forgotten when the day turns, so the screen sends a held one again.

The Frostpeak spring mends a farmer in whole three second helpings counted by the simulation, only while the world is moving, so that an open menu cannot be used to soak for free.

Nothing counts down under the sea: there is no air, so a dive is as long as the diver likes and a reef is explored at leisure. What eases the water's drag is a ring or a brew, read by `PlayerState.Speed`, which the host and a joined player's prediction share.

## Changes are recorded, not detected

Rules call `SimContext.Touch` for a tile or a whole map, and add events for anything players should hear or see. The host sends what was marked. A change that is not marked stays invisible to joined players.

## Turning the day

`DayCycle.Advance` runs in an order that matters: crops on the farm and in the greenhouse grow from yesterday's watering (and, outdoors, rest without growing only if neither today's season nor tomorrow's suits them, so no watering at the turn of a season is wasted) before the date moves; then old mail is thrown out (never an unread letter with a gift), the weather chosen, then watering by rain, sprinklers and spouses, giant crops, flower crosses and harvest golems; then new wild growth (on a season's first morning the old season's unpicked finds are cleared first, since they count against the room each map has), meals counted, arrivals, villagers sent home (a husband or wife into the players' home), players woken at home, enemies, bombs, insects and arrows cleared, dungeon floors discarded (what lay in them is first carried to the doorstep; other drops stay, newest 60, though a hat left lying is never thrown out), villagers' schedules planned, and festivals, birthdays, animals, machines, fruit trees, the merchant, pets, children, the sky, the reef and the volcano (whose lava flows back) given their new day, along with the great works (`Inventions.NewDay`: what is due is finished and the airship comes home). The last come after the date and weather move, because they depend on today's.

## Recruiting, plots and needs

New villagers are recruited, not noticed. `RecruitInfo` (catalog) gives each villager the villagers who must live here before the board lists them (`After`, empty for Rowan and Marigold, who are listed from the start), a tent (materials and gold) and the supplies they ask for. Two questions are kept apart: `Settlement.IsListed` (every `After` villager has arrived) and `Settlement.CanMoveIn` (what else they wait for: an open road, a mine depth or other running totals (`WorldFacts.Totals`), a project or the settlement's tier, with `VillagerInfo.ArrivalCondition` as its note); `IsEligible` is both. A villager who is not listed has no tent plot and is refused as if nobody of that name had come asking; a listed one can have a tent put up but is refused with their condition until `CanMoveIn`. Everything about them is done at the board, so a `tent_` plot is only started from a player who is visiting it (`Admitted`); `Advance` announces each newly listed villager once (the total `word_<id>`), except the two listed from the start. `Refusal` is the one place that says why a recruit cannot be made (not yet listed, tent not up, what they wait for not yet done, supplies short, already coming), `Recruit` takes the supplies from everyone on hand and puts the villager in `WorldFacts.Recruits`, and `CheckArrivals` at the next day turn calls `Welcome` for each: it raises the tent only if the plot's was never built, drops what the villager brings by their door and writes their letter. The command is admitted only from a player who is at the message board (`Visiting == "board"`), like requests.

Each villager also has one `VillagerRequestInfo` per home level (catalog): an item and a count that must be given (`Provide`, from the player's pack, admitted only at the board, capped at what is still asked and accumulated in `VillagerState.RequestGiven`) before the `upgrade_<villager>` plot is offered; completing the upgrade resets `RequestGiven`. `RequestOf` is null for someone who has not arrived or has the finest home. The director's `Welcome` works only on a recruit.

Everything built is a **plot** (`PlotInfo`, listed by `ISettlement.Plots`): a project from the catalog, a tent (`tent_<villager>`, at the villager's own door) or a home upgrade (`upgrade_<villager>`). A project with a `ProjectInfo.Site` is a building the player places: `Site` is only its default spot and the size of its footprint, and the **construction area** is that footprint plus its exterior (`Yard` rows below it for the doorstep, animals' yard or slime pen, `Wings` tiles at each side), a `Footprint`. The tent, upgrade and home plots are tied to doors and interiors and keep a fixed one-tile area. A plot is offered once its prerequisites stand. The message board is not a project: the map generator places it in the square. Placing is a two-step conversation. The `Plan` command (admitted only while visiting Rowan, or empty to cancel) sets the transient `PlayerState.Placing` (the project, or `move:` and the project) and answers with a `Place` event that has the client hold the area ahead of its player; `Begin` with `Other = 1` (admitted only for the planned project, and for a tent or a villager's home from the board) or `Relocate` (the planned move) then names the area's top left, and `Settlement.Layout` decides whether it is valid: every tile free by `Settlement.Free` (inside the settlement region with a margin, open ground, no building, no object but weeds and wild finds, no tilled soil, clear of the ways out and of the lots round each home's door, and unoccupied). `Layout` is a pure query so the client runs the same check for its green and red tiles, and the host repeats it, together with a nearness check, before anything changes. `Begin` adds a `SiteState` (the area's own `X`, `Y`, `Width` and `Height`) to `WorldFacts.Sites` and stakes the area as one solid `site_<plot>` building covering all of it: it blocks walking and placing through the ordinary building rules, and `Settlement.Sign` (tried in `Actions.Interact` before buildings and objects) opens the sign for any tile of it by showing `OpenSite`, which marks the player as at a site. `Deposit` (the `Deposit` command, admitted only from there) moves part or all of one item the player carries, or gold from the shared purse, into the site and caps it at what is still missing; `Contribute` (the older `Build` command) takes everything on hand from all players. The building is completed and `Raise`d when nothing is missing, replacing the `site_` building. `Relocate` moves a started site, or raises a standing building again at a new area: `Raise` keeps the places (`settlement:tavern`, `settlement:well`, `settlement:market`) at the new door front and relinks the doors of the interiors that open onto it, and the ranch yards and the hutch's pen are derived from the buildings, so nothing else records where they stand. The market is two stalls (`market_a`, `market_b`) placed together. There is no build tab: the workshop building opens the great works and vehicles to commission. Completing a plot is the only place that touches the settlement map for building, and marks it.

A villager must be given a meal a day (`Feed`, again only at the board; `Craving` picks the day's favourite dish from the day number and the villager's name, so it needs no state, and `Feed` gives it first and +10 points): any edible item worth at least `Meal(villager)`, which rises with their home level (`UpgradeInfo.Meal`). `Nightfall`, run at the day turn before arrivals (it also posts a cheap forage or fruit they love to anyone who is still `delighted` from a favourite meal), adds one to `VillagerState.Neglect` for each day without one and clears it for a day with one; at `UnhappyAfter` days the villager is `Unhappy`, which the host turns into refusals: commands for the villager's shop and services are not admitted and the dialogue offers nothing but talk. A shop's stock is gated by the villager's home level (`ShopItem.Tier <= HomeTier + 1`), and a home level is only raised by the upgrade plot (`Settlement.Grow` raises the settlement's tier and its decorations, never homes).

The first steps are `MissionInfo` entries in order; `WorldFacts.Mission` counts those done and `Advance` (twice a second, from the simulation step) completes the next while its counter, a running total or the number of residents, has reached its target, so a step is never lost to the order things happen in. `Advance` also records every item type a player carries in `PlayerState.Seen`, which is what the craft page lists recipes by. The first steps are, in order: read the board (`board_read`, counted when the board is used), gather wood, stone and fiber (`fiber`, counted as weeds are cut), make a hoe and a watering can, plant (`planted`) and harvest the starting parsnip seeds, then the tent and the first recruit. The tabs the menu offers follow `Mission`: the relationships and calendar tabs come once the recruit step is done, and the map once any obstacle is in `WorldFacts.Cleared`. `MapView` draws only the areas of a multi-area map whose obstacle is cleared (`Obstacle.Area`), plus the one the viewer stands in, and hides faces, ways and sights in the rest.

Crafting happens only at a station. `StationOf` gives a recipe's (a furnace for bars, a campfire, which a fireplace counts as, for food, a workbench for the rest), `Economy.Craft` refuses unless one stands within a few tiles of the player, and the craft page, which is a panel apart from the tabs (so it is shut when the player is carried off or knocked down, as a shop is), is opened by interacting with a station (`SimEventKind.OpenCrafting`, whose text names it) and lists only that station's recipes. The settlement is generated with a workbench in front of the player's tent, which is where the first steps are made. Only the campfire, workbench, hoe and watering can have no `RecipeInfo.Teacher`; for every other recipe `RecipeInfo.Taught` asks that the teacher has arrived and that their `HomeTier` has reached `RecipeInfo.Home`, so the finer recipes wait on a home upgrade, and `RecipeInfo.KnownBy` asks that this player has also been taught it: `PlayerState.Lessons` keeps, per teacher, the home level the player was last taught at plus one, set by the `Learn` command (admitted only in a conversation with that villager, and only if something is waiting; `Teaches` reports whether it is, songs included) so that a new level has to be talked through again. `Economy.Craft` and the craft page require both. Shop stock is not gated by lessons. A new character starts with parsnip seeds, and the first three recruits ask only for wood, fiber and parsnips, so the first steps can supply them.

## Villagers' days

`VillagerLife.Plan` gives every villager a plan at the day turn and `Update` walks them by it. A plan is `VillagerState.Schedule`: one or two `ScheduleEntry` (phase, named place, activity) for each phase, in the order of the day. A fair day's plan is the villager's `Routine` in the catalog, with the tavern's places taken by the plaza until the tavern is built. Rain, storms and snow send everyone home, with the evening at the tavern once there is one. A married villager's morning begins and evening ends at `player_home`. A festival replaces the evening with one place (`Festivals.Gather`), and the director's `SetSchedule` replaces only the phases it names, never a festival's evening. A save from the days of minutes loads with each old entry placed in the phase its minute fell in (`ScheduleEntry.Minute` can only be written, for that).

Where a villager is follows from the plan, the phase and `VillagerState.Turn` alone: at entry `Turn % count` of the phase's places. A phase with none of its own keeps the last place planned before it. A villager notices a new phase by `Settled` (not saved) and starts again at the first place. With two places, once they are at their spot, `Stay` counts the host's seconds up to `Dwell`, which is 40 to 90 and hashed from villager, phase and turn so that every machine agrees, and then `Turn` goes up and they walk to the other place. Only `Turn` and the plan are saved and sent, so a joined player knows where everyone is meant to be while the position itself comes with the snapshots.

They walk the settlement's `Pathfinder` at a steady pace. A way that something has since been set down across is worked out again. With no way through they wait 8 seconds, and a walk that has gone on for 75 seconds is cut short, and either way they are set down at the spot, so nobody is stranded. With no player on the settlement nobody walks: they are simply at the spot. A place the map does not have becomes the plaza, a map without a plaza gives the middle of the map, and a villager's own door and workplace fall back the same way. Several villagers at one place each keep a tile of their own around it. Someone out with a farmer, at the supper, in a talk or at a game keeps still, and goes back to their plan when that ends.

A pet that stays home follows the same idea with no plan: it spends each phase at a haunt from the catalog (`PetInfo.Haunts`) and walks there, giving up after 20 seconds if it cannot get through. Children out of the cradle are sent to new places in the home each time the day moves on (`Family.NextPhase`).

## Growth

The settlement's tier (camp, hamlet, village, town) only rises. Each new tier places its decorations on free, untilled tiles. Raising a villager's home discards their interior map, which is made again on the next visit.

Raising a building clears growth and soil under it and in a margin beside and below it, but never the map's treeline; what was growing there is dropped beside it, since an upgrade can come overnight without anyone choosing it. Growing never destroys what players placed: a thing or fruit tree under the footprint, with its contents, moves to the nearest free tile, as does everything placed in a villager's home when it is rebuilt (whoever is inside steps out, and what lies on its floor is carried to the door).

Tall grass is a weed with its own count and rule. It does not take the room of other weeds: the day turn creeps it from the tufts that stand and seeds a new patch once a map is down to under half its share, which also gives it to saves from before it existed.

Nothing solid is put down where somebody stands (`ISimContext.Occupied`: a farmer, a villager, an animal, a slime or a pet at its leisure), whether it grows, falls from one of the storyteller's events, is left as a reward or goes up with a project. What was due there goes elsewhere or waits.

## Interiors and dungeon floors

Maps for homes, the greenhouse and the floors of the mine, the barrow and the Undervault are made when first entered (`Actions.Map`). A bed is one object two tiles deep (`MapState.BedAt`): the tile below it is its foot, which is as solid as its head and answers for it. Rebuilding the players' home after an upgrade carries placed objects over, the starting chest taking the new chest's place. A villager's home is then furnished with their own pieces (`VillagerInfo.Furniture`, `IMapGenerator.Furnish`), which are scenery: along the back and side walls, more of them the larger the home, around whatever the generic layout already put there. A dungeon floor is generated from the world seed, the day and the floor, and lasts until the day ends. Since floors are made afresh, the day a floor's chest was opened is kept in the world totals, and the chest is left out for a week.

## Combat

Enemy health grows by three quarters for each additional connected player, fixed when the enemy appears (damage does not grow, so a group shares the blows and a boss takes about as long as it does alone; `Arena` scales its own beasts the same way). Enemies on a map with no players are frozen. Bats, wisps, ghosts, shades, hawks, mosquitoes and urn spirits ignore terrain. A dog's bite and an arrow go through `Combat.Wound` and count for the player followed or shooting. Arrows move in short hops so that a fast one cannot pass through anything between steps. Melee weapons differ in damage, reach and arc. The day each wyrm floor was cleared is kept in the world totals, since floors are made afresh.

Fighting is tuned as an ordinary action game, never a test of reflexes. Contact damage can land at most once a second on a player (the second of protection after any hit), every enemy walks slower than the players' 5 tiles a second, and a blow holds an ordinary enemy still for a quarter second and pushes it back about three quarters of a tile, which is why single fights are cheap. An enemy `EnemyInfo.IsHeavy` calls great (base health 200 or more) is pushed less than half as far and never flinches, or a crowd swinging at a boss would hold it helpless. A mine floor's monsters grow tougher below floor 10 by raising health and `EnemyState.Fierce` (a damage percentage, also used by the arena) when the floor is made. `Combat.Crown` now and then makes a champion of one ordinary monster as a mine, barrow or Undervault floor is made. A fall costs nothing: `Simulation` sends the downed home at half health with no fee. The numbers are kept honest by `CombatBalanceTests`, which plays `FightBot` through the real rules, a scripted fighter that walks up, swings about twice a second with one swing in five missing and, when careful, eats at 40% health and backs away with nothing left to eat, in starter, mid and late gear against single enemies, groups, bosses with one to eight players and mine floors, and asserts how the fights go (starter gear wins single early fights and loses to groups of three unless careful, late gear is easy but not trivial, bosses need preparation, and a floor's strength climbs without steps larger than a factor of about two).

A broken rock gives the same through `Quarry` whether a pickaxe or a bomb broke it, and `Quarry` also cracks geodes. A blast touches only rock, ore, weeds, bushes, urns and figures among map objects, so it cannot undo what players built or planted, and it leaves what cutting would (hay from tall grass).

`Arena` runs the warden's bouts from `GameState.Arena`: a short readying before the first wave, then a wave that is won when no enemy is left on its map, and over when nobody connected is standing on it. Between waves nothing is timed: the next wave comes only when the gong calls it (`Countdown` is above zero only for those few seconds of readying), and every way of ending pays the pot; mid-wave only the day turn does. Falling there is answered by `CarryOut` instead of the usual wake at home, and loading a save settles whatever bout it was in. Wave enemies are stronger by their own `Fierce` and health, ignore the usual notice distance and yield nothing when felled (`Combat.Defeat` returns early), so they cannot be farmed. What can be had is bounded by the day's purse, kept in the saved state rather than per character, with combat practice paid only until as much again has been won, kept or not (so losing a pot on purpose earns no endless practice), and by the rewards being worth no money and given once.

A kind's move beyond walking (`EnemyInfo.Move`: charge, pounce, spit, slam or call) is carried out by `EnemyMoves`, which `Combat` asks before letting an enemy walk up. Its state is on the enemy (`EnemyState.Act`) and what it spits is in `GameState.Shots`, so clients only draw them. Every move is meant to be seen and stepped out of: it is gathered in the open, its aim is fixed shortly before it goes, a blow or a lullaby breaks it off, and it starts only with a clear run or shot, which also keeps a monster from being wedged against what it cannot pass. The great beasts' moves are held to what the balance tests measure: a fighter who never dodges fares about as before. Calling is bounded for each caller (`EnemyState.Called`) and by how many of the called are about, since what is called drops loot, and those called join after every enemy has had its turn.

## Traps

A barrow or Undervault trap keeps no state. What it is doing follows from the trap clock and its tile (`CellExtensions.TrapPhaseAt`). The trap clock is `GameState.TrapSeconds`, real seconds counted by `Combat.Update` (not saved, and sent in every snapshot), so the host hurts by it and every screen draws it alike, and it holds still when the world does. A turn is six seconds: rest, a two second warning, then up for a second and a half, with neighbors a beat apart. The Barrow King, like a wyrm, is dated in the world totals when felled.

## The Undervault and great works

Progress is three things in `WorldFacts`: the machines sketched (`Studies`), the great works standing (`Works`) and the one under way (`Underway`, `UnderwayDue`). All are the settlement's, not a farmer's. `WorkInfoExtensions.Refusal` is the one rule for why a work cannot be started, cost aside, so the menu and the host agree. Only one is under way at a time, which paces the chain: the lamps and drill come early and cheap, and the drill and pump are also the keys to the floors below 3 and 6, where the later sketches and better salvage lie.

A finished work has no object of its own to consult: whatever it changes asks `Works` (the day's share of healing, ore and bar yields, machine times, the farm's watering, and `WorldFacts.Heated` for everything that asks about seasons). The airship's course is one more fact (`WorldFacts.Voyage`), read when she comes home. Its structure in the settlement is a building raised on finishing, and the lamps are scenery put only where their places are still clear, so nothing a player made is lost.

## Rides and steam vehicles

A vehicle is a horse with a different `PlayerState.Ride`: `Mounted` means aboard either, so everything that already puts a farmer off their horse (bed, a fall, a song, a seat) does the same for an engine. `Driving` and `Flying` derive from the two and are all the rest of the rules ask. Vehicles are built through `Inventions` in the same single place in the workshop as a great work (`WorldFacts.Underway` holds either), and then belong to the settlement (`WorldFacts.Vehicles`).

`Motors` owns boarding, coal and work. `PlayerState.Steam` counts what is left of the last lump in whatever unit the vehicle spends (tiles, blows or seconds), and coal is only taken when something is actually done. The work itself is in `Actions` (`Farm`, `Clear`), so a machine reaps, sows, chops and mines by the same rules as a hand does.

Flying is a flag to `Movement` that leaves only the map's edge in the way, passed by the host and by a client predicting its walk. Since a flight can be ended by anything that clears `Mounted`, `Motors` remembers who was up and sets them down on the nearest open tile the next step.

A coat or paint is a farmer's choice (`PlayerState.Paints`), while the right to a vehicle's paint, bought with a pot of dye, is the settlement's (`WorldFacts.Liveries`).

Weather balloons are state like any drifting thing: `Balloons` sends up a new few each morning once there is a gyrocopter, carries them along while the world runs and gives a parcel to whoever flies into one. They travel in every snapshot, and only a flyer can take one.

## Friendship

Points are per player and villager, 250 to a heart, up to 2500. Talk replies carry a ticket; a reply for an older ticket, or for a talk that has ended, is dropped. A reply's change in regard applies only to answers after a talk's opening, three per villager per day. A villager's presents at 3, 6 and 9 hearts are counted on the relationship, so each is handed over once, at a talk with room in the pack.

## Farm, collection and festivals

Machines, animals and fruit trees all work in whole days: state records progress, the day turn advances it, and interacting collects. Machines and trees are map objects. Animals and pets are lists in `GameState` that move about, so they travel in snapshots like other moving things. A giant crop is nine objects pointing to one that holds its health.

`AnimalState.Map` says whether an animal is in the yard or inside its building. `Ranch.Update` settles each one where the phase, weather and season put it (indoors only once its building stands), so nothing has to hook the moments those change; the inside of the coop or barn is laid out the first time an animal or a farmer goes in. A young one is promised by `AnimalState.Expecting`, which holds its place in the shelter (`Ranch.Taken`), and delivered at the day turn; youth is read from the day it was born, so nothing has to flip when it grows up.

Nothing on the request board runs out, so a notice can be taken down by hand, and nothing is asked for that cannot be had: `IProvisions.Requestable` refuses what is grown, raised or made without the means, what is gathered or falls from a creature somewhere still shut or too deep to have been reached (or, wild, out of its season), a crop that sown now would not ripen before its season ends (without a greenhouse), what is only bought or made with nobody to sell it and no way to make it, what only a boss carries and what only chance turns up. The scripted storyteller asks for items while fewer than three notices do (`IDirectorActions` holds any storyteller to that, leaving room for a bounty). A notice, letter sender or festival invitation a storyteller leaves blank is filled with authored words. A letter may name the one player it is for (`Letter.To`), and nobody else is shown it or handed its gift. A junk bite is drawn as an old boot in the water's table and only then turned into one of `Catalog.Junk`, so the odds of a fish are the same whatever the junk is.

The Valley Show is judged as a day ends, from what stands on the farm's pedestals. Everything that stood there, counted or not, is remembered so that the next judging gives it next to nothing, which is why a display set up once is not a weekly income.

Skills are practice points per player; the level is derived, and each rule that benefits reads it. A meal's boost is a kind and an end minute, cleared overnight. Boosts that last "the rest of this part of the day and the next" (brews, songs, kites, the glow) end at `DayPhase.BoostEnds`, the start of the evening when taken in the morning and the day's end otherwise.

What a villager tells only friends is authored, and takes the place of the storyteller's turn in that talk: the relationship counts how many have been told, so each is heard once, and the villager is given a memory of having told it so that later talk can build on it.

Saplings come up in the settlement, forest, river and ruins only while the area has room: grown trees count against that room along with saplings (`MapState.Woodland`), since capping saplings alone let the woods close over every path within a year.

Children are kept with the world, not the couple's relationship, because everyone in the home sees them. The day a couple wed is a world total, and a marriage older than that record counts from the next dawn. Their places in the home are chosen at each day turn and do not move in between, so they cost nothing to keep in step.

A cross-bred flower is an ordinary crop whose `CropInfo` names two parents instead of having a seed, so harvesting, golems and the screen need no special case; only what would hand out a seed skips it, and no request is posted for one (nor for a great fish), since neither can be had to order. Crossing comes before the golems, which would otherwise carry off the blooms first. It draws chance only when some pair has room, and raises at most one per map a night, so that a large flower field is not a mint.

A drying rack is the one machine that does not simply count nights: `DayCycle` hands `Machines.NewDay` the weather of the day just over, and a rack only moves on when that was sunny and it stands out of doors. It takes nothing indoors, since a loaded machine cannot be taken up and would be stuck there. A lightning rod is a machine that only a dawn can start: emptying it during a storm must not fill it again. A windcatcher counts wind in place of nights, its `Age` falling by what the day just over blew (`WorldFacts.WindOn`).

Perks are kept per player and the shrine's boons per world. A fish pond is a machine that reloads itself with the same fish when its roe is taken, and gives the fish back when picked up. A gem nursery works the same way, its recipes putting out the very gem put in, so whatever walks recipes back to what a thing costs must bound its depth.

Errands are one per villager per player, recorded on the player, while the achievement counts them for the whole world. Hats are items with no price, so one given for a deed cannot be sold by mistake.

Greatest health and energy come from level, perk and boons together, so `Skills.Refit` recomputes them on a level, a perk, a completed offering and a join, the last for boons won while the player was away. What an offering has been given is kept in the world totals.

Insects exist only in areas with players, up to four each, and are let go when their season, part of the day or weather passes. Each kind names the phases it is out in (`CritterInfo.Phases`), and an area fills up one insect a step, so they are there as a phase begins and stay until it ends. Netting is capped per place per day (`GameState.Netted`), counted in shares of 50g of an insect's worth (ten a day, fifteen where a bug hotel stands; a net is refused and the insects out are let go once the shares are spent, since several dear ones can be out together), since an unlimited supply would be free money and the rarest insects sell for as much as a good crop.

A seasonal festival is set up at the day turn and uses the same `Festival` name and villager schedules as one the director declares; `WorldFacts.Holiday` tells the two apart by name and date. Each has its own activity, and a declared festival has a shared bite with a villager. Interacting with a villager offers the activity first, then a gift, then talk. The egg hunt and the spirits also open during steps, once, marked by `FestivalOpened`. The evening opens the hunt and the spirits; nothing else is timed. Every ending (derby, feast, hunt, potluck, spirits, Lantern Night) runs once at the day turn (`Conclude`), marked closed, and villagers gather on the plaza in the evening phase of their schedule.

Bounty progress lives on the board notice and counts kills by anyone; only monsters the players can reach are asked for.

A mine floor's theme is drawn when it is made, apart from its layout, which depends only on the world, day and floor. On an infested floor monsters are placed only where a farmer can walk or dig to, since the way down waits for the last of them. A flooded floor keeps a pool only if everything that could be walked to still can be.

The storyteller's limits for a day are kept in `WorldFacts`, so loading a save does not renew them.

A wreath set on a neighbor is `VillagerState.Wreath` with the day it was set (`Crowned`), which is all there is to it: the view shows it while that is today, so nothing has to take it off again. A race between bark boats lives only on the host, in the second farmer's `PlayerState` (`Rival` and both distances), and is called when their boat comes to rest.

A cairn is a placed object whose `MapObject.Look` counts the stones balanced on it, so it is drawn by the same rule as an ornament's other looks without being one that can be cycled.

The courier (Pell, a neighbor who has already arrived in a new world, and the one `Visiting` must name for `ReadMail`, `SendParcel` and `SendCargo`) carries the post. `Post` keeps what is sent in `WorldFacts.Parcels` until `DayCycle` delivers it. A present for a neighbor spends the gift limits when it is sent, so that posting and handing over cannot both count in one day, while the friendship and the thank-you letter come with delivery. A note and a held stack for another farmer turn into an ordinary letter to them on delivery, with the stack enclosed, so that reading it hands the goods over by the usual rules; a few sendings at a time are kept per sender.

Prizes handed out as a day ends go through `ISimContext.Prize`, which mails what a full pack cannot take: the winner may have left the game and would never see it on the ground.

The Anglers' Cup is separate from the festivals, so it never takes the `Festival` name or the villagers' evening. `Festivals` passes it the day turn and each catch, and the cup runs the whole day and is judged only at the day turn. A neighbor's finishing points are authored per season and fixed when the cup opens, so arrivals during the day do not change the field; the shown tally is derived from the phase (`GameState.CupStandings`: none of it in the morning, half in the afternoon, all by the evening), which lets every screen draw the same board with nothing more sent.

Bottle notes are read in a fixed order and counted in `WorldFacts`. No bottle comes up once the unread notes are all spoken for by bottles in players' packs.

## The merchant and pets

The merchant's cart is a building added to the settlement for the day, placed only on ground clear of everything but snowmen, so nothing of a player's is moved. What it still sells is in `WorldFacts.Wares`, one of each, and is bought through the same command as a shop's goods.

What differs between kinds of pet (price, name, where it walks and waits, doorstep presents) is a row in the catalog; each knack is applied by the rule it changes (`Pets`, `Fishing`, and `GameState.HasOwl` for the wind-up owl, which works only once petted that day and at heel). A kind with a `Builder` is made by that villager from parts at the workshop instead of rehomed by the kennel. Pets walk with the same `Movement` as players. One following a player is set down beside them when they change map or get far away, or on the nearest bank while they are out in the rowboat, where it waits; one whose leader leaves the game goes home. A pet is tended only when the tile interacted with holds nothing else that answers, so paths and lamps do not hide it. A thrown ball is held on the dog (`PetState.Fetching`) rather than as a drop, so it cannot be picked up, lost or sold in flight, and the dog gives it up if the thrower changes map, leaves or the way is blocked for too long; the fondness it brings counts once a day.

## Settlement orders

At most one is open, kept in `WorldFacts.Order` as which it is, how much has come, with the words and rewards in the catalog. `Orders` posts one at the day turn when none is open, after arrivals, so a neighbor who moved in that morning counts. Only an order whose goods can be had as things stand (`Provisions`) is posted, except one that waits on a building, whose goods come from animals that can then be bought. An order has no deadline: one whose season ends is put by in `WorldFacts.SetAside` with what was brought, so the board is free, and goes back up first when that season returns.

## Trade runs

`WorldFacts.Expedition` holds the one run that is away, as its route and the day it is due. `Expeditions` brings it home at the day turn. The goods are taken when it leaves and the money is fixed by the route, without the market's bonus, so a route's price can be set against what its goods cost.

## Waystones and treasure

Waystones are ordinary placed objects: `GameState.Waystones` finds them on the maps held, and adds those the host lists in `WorldFacts.Stones` for maps a joined player does not hold, for the menu as for the rules. A journey is checked on the host to start beside one stone and end at another.

A hunted treasure is a map and tile on the player who read the map. `Hoards` picks the tile by flooding from the ways into an area, so it is never behind water, walls or scenery that cannot be removed.

## Kindnesses

What each villager does for a friend is a row in the catalog, and `Neighbors` carries it out. The day each was asked is kept on the player. The host only grants one to a player who is in a talk with that villager.

## Companions

A companion is a villager whose state names the player they follow, so it is saved and sent like any other part of them. While set, `VillagerLife` leaves their schedule alone and `Companions` walks them and does their chores (holding still while anyone, their own farmer or another, talks or plays a table game with them); clearing it hands them back, and a villager left off the farm is brought home by the usual schedule. There is no hour limit on an outing. One whose farmer leaves the game goes home even while the world is paused. The day's end dismisses everyone before the phase resets, and a release counts the time together (once a day) when the day moved on since they set out or the day is ending. When interacting, a companion comes after whatever else is on the tile, unlike other villagers. Chores act through the same services a player's own actions do. Knacks that only improve what the player does (wood, stone, bites, practice, the lantern's guard against blows) are asked about where that rule runs, through `SimContext`'s `Accompanied`, which needs the friend to be on the same map.

## Slimes

`Hutch` carries out the slime jar and the hutch; the colours are rows in the catalog, saying which wild monster or which two parents each comes from. Jarring goes through `Combat.Capture`, which clears an infested floor as a kill would but counts none, and `Combat.Strike` holds back a blow that would fell an unweakened slime of someone carrying an empty jar, since a strong sword would otherwise make catching impossible. Kept slimes are a list in `GameState` beside the animals and travel in snapshots. What bounds their income is the room, the nightly fiber and the slow gifts; breeding skips a colour already in the hutch so that the pen does not fill unasked. Jars are priced at nothing, so catching pays only through the hutch.

## Brewing

A recipe is a row in the catalog, matched on the set of things put in, and `Alchemy` carries it out. The cauldron is a placed object that borrows a machine's `Making` and `Age` but counts changes of phase rather than days, so it is not one of `Machines`: a mix is done at the next phase change or the night. The host checks reach, that the things are carried and that each may go in. A found brew and a tried dud are recorded on `WorldFacts`, so the whole settlement learns from both. Every brew is priced at nothing, which every buyer refuses, so no mix can be turned into money; gems come back from a failed mix, which is why a mix of gems alone is refused. A drinker holds one brew, apart from the meal buff, and each rule it touches asks the player for it. A brew lasts to `BoostEnds` (the day's end with Odile along), and the cordial gives energy back at each phase change while it lasts.

## Songs

A song is a row in the catalog naming its teacher and the hearts it takes, and `Songs` carries it out. What a player has learned and the day each was last played are kept on the player, so co-op farmers learn and play their own. The host refuses a song not learned, one already played that day, and one asked for while busy or talking; one that would change nothing is not used up. None makes goods or money, so they cannot be farmed.

A dozing monster is skipped by `Combat` until its time runs out. The heaviest doze only briefly, so that the lullaby is no free kill on a boss, and the minstrel as a companion cannot lull them at all. A mimic is a monster whose doze never runs out (`EnemyState.Lying`): coming near or hurting it wakes it, a lullaby leaves it as it is, and until then it is drawn as a chest.

## High fives

A wave is a `SimEvent` like any gesture, and also leaves `PlayerState.Waving` running for a moment on the host. A second farmer waving within reach while it runs turns the pair into a high five, so neither has to time it better than a couple of seconds. Only `HighFived`, the day its energy was last given, is kept.

## Pet tricks

A gesture command also goes to `Pets.Answer`, which the host alone decides: `PetState.Trick` and `Performing` are sent so that everyone sees the same trick, and the pet stands still until it is over. Neighbors answering a gesture, unlike pets, is only drawn and changes nothing.

## Hide and seek

`HideAndSeek` runs the game from `GameState.Seek`. A hidden villager's `Map` is `hiding`, which names no map, so whatever looks for villagers on a map passes them by without a rule of its own; `VillagerLife` and the farm stand also skip whoever `SeekState.Holds`. Hiding places are worked out as a game starts: tiles a farmer can walk to from the plaza (following the ways between the farm and the river) beside something that covers only part of a figure, clear, not a way through, and with nothing standing in front. Nothing can be set down on a tile in use. A hider is let go as soon as they are moved, are no longer free or their cover is gone, and every way of ending the game puts the unseen back, at their spot on the farm or else at their door. Loading abandons it, so a save never leaves anyone out of sight. Whether a neighbor asks is hashed from the world's seed, the day and the phase, not drawn from the game's chance.

## Gestures that are only drawn

Some things a player does hold nothing else up and only change how they are drawn: eating, gathering or harvesting, playing a song for as long as its tune lasts, handing over a gift, lifting a landed fish and putting something to use (planting, placing, throwing). `PlayerState.Do` sets the gesture, its seconds and, for what has already left the hand (food eaten, a present given), the item to draw, `Simulation.Update` counts them down, and neither is kept in a save. They are not `PlayerActivity` values because those stop walking and other actions until they end. `PlayerState.Swings` counts every swing, which is how a client tells a sword's two strokes apart, and the snapshot carries all of them. Gestures (waving, cheering and the rest) are not state at all: the clients draw them from the gesture event. An angel is the one the host can turn down, since it needs snow or sand underfoot, so no event is sent for one that cannot be made.

## Appearance

How a character looks is an `Appearance` of shapes and indexes into `Wardrobe`, written as its short code (`AppearanceConverter`) in the save, in every message and in the cache key of the art. `PlayerState`, `ChildState` and the traveller `DinerState` each keep one, and `Dressed` tells a save from before appearances apart, which `WorldUpgrade` dresses: a farmer from the old look they wore (`Appearances.Farmer`), a child as their parents' child, a diner as their kind of traveller. `Appearances` makes the rest: for a newcomer (the creator's first offer, and a joiner who sent no look) a random person with normal eyebrows in the fixed starting outfit, differing from the other players while it can, every part drawn again for the editor's Randomize but those the player locked (`AppearancePart`), with eyebrows always normal or long, the outfit's three colours all different, and facial hair and anything worn in the hair less often than not, a child's colouring from their parents and a girl's or boy's build, and a traveller varied by the diner's identifier. Villagers and the travellers' kinds carry theirs in the catalog.

A character is made with the look the joiner sent, grown, and a character already in the save keeps theirs. `Customize` carries a code in its text: the host refuses anything that is not a code of the right shape or is over 64 characters, brings every index inside the wardrobe, never keeps a child's look on a player, and allows one change a second for each player, since a change is sent to everyone. It works anywhere, and the pack and pause pages offer the wardrobe anywhere. The `Dress` command is a no-op kept for the wire. A dye still tints the outfit's first colour at drawing time and is untouched by a change.

## Children

`Family` gives children their new day. Chores are decided there from who was played with the day before, so they run before that record is cleared, and after the farm has had its night, so that what is watered counts for the new day. Each villager's child does the one chore the catalog gives them.

## Lost property

At most one keepsake is missing at a time, recorded on `WorldFacts` with where it lies. On the ground it is a map object that does not block, whose item names its owner. It never goes into a pack, so it cannot be sold, stored or thrown away; picking it up only marks it found, after which any farmer can hand it back. A missing keepsake is never given up on. If something built over it removes the object, the next morning puts it somewhere else reachable.

## Farm stand

The stand is a placed object whose contents open like a chest. `FarmStand` sends at most one buyer when the afternoon begins and one when the evening begins (`WorldFacts.StandVisit`), tracked with the day's buyers on `WorldFacts` so that saving and loading cannot bring them round again. Because it pays above the selling price, `Offer` caps what it pays at the cheapest way of getting the item for money (villagers' shops, the caravan stall or the merchant's cart), directly or by processing and cooking such goods, up to three steps deep; without that, buying and reselling would make money.

## Timed runs

A course is laid the first time a post is used in a day and kept in `WorldFacts` until the day turns, so everyone runs the same one even after a tree on the way is felled. Flags are picked from tiles reachable from the one before, measured going straight or slantwise without cutting corners, and the medal times come from that length at plain sprinting or riding speed, so gear and buffs help win them. Ways off the map are left out of the measure. A runner's clock ticks as motion rather than as part of the character, and any travel ends the run, so no shortcut counts.

## Sunpetals

The deeds are listed in the catalog and tested every step like achievements, but per player. `Skills.Refit` works out health and energy from the petals held along with everything else, so nothing is added up twice.

## Harvest golems

`Farmhands` runs at the day turn after growth, watering and the giant crop roll, so a ripe patch still has its chance to become one. A golem's basket is the same `Contents` a chest has, and is opened and emptied through the chest commands.

## Achievements

Each is a goal on one of the world's running totals. Every step checks them, so the rules that count a total need not know which achievements watch it.

## Lost books

`Library.Seek` is called by whatever rule does a kind of work, and counts it on a running total until the book it leads to is found. The count wanted is worked out from the world's seed rather than rolled, so finding a book is certain and seeking one never shifts the chance that other rules draw. Found books live in `WorldFacts.Books`; rules ask it directly, and the few effects that change a character's limits or pace go through `Skills.Refit`, for every character at the moment of finding.

## Decorations

A tank keeps its creatures as the object's `Contents`, so they are saved and sent with the map. They go in and out only through `Displays`, whose `Houses` answers which items may live there for the rule and the prompt alike, and chest commands pass a tank by.

Which placed pieces take a dye is the catalog's `Dyeable` set (woven pieces, pottery, seats, chests and two of the vases). Clay comes from the hoe (`Actions.Dredge`) on mud and wet sand before tilling is considered.

What a placed decoration does to movement and drawing comes from its item name alone (`IsFlooring`, `IsWalkThrough`), so that the map's blocking rule, placing rules and the ground layer cannot disagree about which pieces lie flat or let people through.

## Birds

A visit is real state (`GameState.Birds`) and sent in snapshots, so every screen draws the same bird on the same feeder. Birds only come while a farmer is on the map, so nothing runs for feeders nobody is near; one that has landed waits, watched or not, until the day moves on, so that stepping indoors does not cost a visit and a helping of food. A bird records the phase it came in (`BirdState.Phase`) and stays until the phase changes, so none flies off while it is being watched; each kind names the phases it comes in (`BirdInfo.Phases`). What a feeder holds is kept on its object (the food in `Text`, the helpings in `Yield`). The day's count lives in `WorldFacts` and restarts itself on the first update of a new day, so no day turn rule has to know about it.

## Snow and sand

`Pastimes` handles both, as one mechanic with two materials. A figure is an object of its own kind (`ObjectKind.Figure`) whose item says which it is and whose health how far it has been built, so no rule that treats placed things as property (reclaiming, moving when a room grows) takes it for one: it gives nothing back when knocked down, and only a hat on it has to be kept. A hoe knocks one down where treasure is buried under it, leaving the hat lying, so the dig is never blocked. It does not block, so it can never wall anyone in, and whatever needs its tile (a building, the merchant's cart, a town's new decorations) takes it, setting any hat down. Whether snow or sand lies on a tile is asked of `MapState`, which the screen's prompt asks too.

A skipped stone is also `Pastimes`: the host counts the open water ahead, rolls the hops and records the settlement's best, and the flight is only an effect whose value packs the hops and the facing, so there is no state for it.

## The rowboat

`Boating` puts a farmer on the water and takes them off it; in between they are only `PlayerState.Afloat`. Afloat, `Movement` asks the reverse of its usual question (is the whole of the wider hull on open water, `MapState.Floats`), so walking, prediction on a client and collision stay one piece of code. Everything that moves a player elsewhere (travel, being downed, a new day) clears the flag, and using or interacting from the boat is refused for all but the rod, food, floating finds, crab pots and the bank, so no other rule has to know about boats.

The day turn drifts finds only onto water with water for two tiles all round, which keeps them out of reach from any bank. They are ordinary forage objects, and rowing over one gathers it.

## The sky

`Sky` decides what happens overhead a day ahead, like the weather, so that it can be foretold: `WorldFacts` holds today's and tomorrow's. The day turn checks the foreseen one against the weather that came (and a forecast changed by the director clears one it has no room for). Each event belongs to one phase (mist in the morning, a rainbow in the afternoon, stars and lights in the evening), and `GameState.Overhead` answers what shows right now, which rules and screens both read so they cannot disagree. A song of rain, the storm bell on Skyholm and the storyteller can each turn tomorrow's weather; `WorldFacts.ForecastSung` marks the day it was asked by song or bell, after which nothing else changes it.

What a phase brings is welcomed once, as it begins, and `WorldFacts.SkyShown` remembers which phase that was so that loading a save does not repeat it: a rainbow is announced, and in the evening a fixed five stars fall near whoever is out and a star ring gives its energy. The northern lights rest each farmer outside once an evening (`PlayerState.AuroraDay`). The moon is no state at all: `WorldFacts.Moon` is the day number modulo eight, so a day's phase is always known for the calendar and the digest. Its effects are `Sky`'s too, given as the evening begins (the full moon is announced, the new moon lets one star fall for each farmer outside unless a shower is due) and through `Hail`, which the F5 dance already reaches (a dance under the full moon, once a night per `PlayerState.MoonDay`); `Fishing` shortens the wait under the full moon, and `WorldView` lightens or darkens the evening's color by `MoonPhase.Glow`. Star shards are forage objects, so they are saved, sent and picked up like any wild find. Each dawn removes them before leaving a few from a shower slept through, and only six can lie in a place, so they cannot be stockpiled by staying up.

`TidePools` leaves the shores' pools each morning; a pool is a map object nothing is blocked by, holding its creature's identifier. `Wonders` owns the passing sights, the rainbow's foot and the fairy ring. Both are map objects nothing is blocked by, so they are saved and sent like any find, and each is set only on open ground that the pathfinder can reach from the way in, in an area the farmers have opened. `Sky` brings the foot down and takes it away with the rainbow. What it holds is drawn as it comes down and kept in the object's `Item` (empty for the pot of gold), so that the picture and the reward are one thing. A farmer joining or coming back is told of either sight, since its news has already passed. The day turn clears both before anything else is placed, and grows a ring last, so that it draws on chance only after everything else. A ring is rewarded through the dance gesture, checked on the host against where the dancer stands.

## Dyes and weaving

A dye is an ordinary artisan item made by generic dye vat `MachineRecipe`s, one per source plant, so the machine code needs nothing special; the rare four name cross-bred flowers as their only source. `WorldFacts.Dyes` is the settlement's dye book, filled when a dye is first collected, and it alone decides which colours a player may choose. `Weaving` holds the two things a player does with colour. `PlayerState.Outfit` is only a dye identifier, so `Weaving.Dress` (the `Outfit` command) accepts it only for a dye that exists in the catalog and is in the book. `MapObject.Dye` colours a woven decoration, and the change is marked with `Touch` because `CellUpdate` carries the whole object. Taking a dyed decoration up gives its dye back, since the colour cannot be had again by dyeing and taking up. Both are plain strings in the state, so nothing else is saved or sent.

The sewing circle's commission is `WorldFacts.Commission`, posted by `Orders` on day 4 of each week when Teasel lives here and none is open. Its size grows with the farmers connected and a rare dye is drawn only once its flower is in `WorldFacts.Hybrids`, and a crop counts toward a colour only if it is at hand, grows under glass or could still ripen from seed (`CropInfo.CanStillRipen`), so the ask can be met. A week with no such colour, as at the end of winter, has no commission. It pays twice the dye's price, never more than the plants behind it were worth; like an order it has no deadline and stays until filled.

## The beacon

`Shoals` keeps the bubbling fishing spots in `GameState.Shoals`, at most one a map and none underground, on water with ground to cast from beside it. It stirs them anew when `WorldFacts.ShoalSpan` (day and phase in one number) changes, so loading a save keeps the ones it had. The glints a gold pan works (`GameState.Glints`, outdoors only) are kept and moved the same way, and `Shoals.Pan` rolls what each swill turns up. `Fishing` asks it for the shorter wait and the better chest odds, and takes a fish from it on each landing until it settles.

`Lighthouse` keeps the beacon in one number, `WorldFacts.BeaconDay`, the day it was last lit: `BeaconLit` and `Guided` (lit the night before) are derived from it and the date, so saving, loading and joining need nothing more. Lighting needs the evening phase, a fuel from `Catalog.Fuels` and the lamp not already lit, and is shared by everyone. `Fishing` reads `Guided` for a shorter wait and an easier fight. `DayCycle` calls `Lighthouse.NewDay` after the date moves: if the night just ended was lit and `ShipDue` (a chance derived from the world seed and the night, so the looking glass can foretell it, one night in three) says a ship passed, a crate from `Catalog.ShipGifts` is dropped on the coast, scaled up to double with the players present, and `Bottles.Leave` adds a message bottle only while unread notes remain. The gifts sell for at most a coin, the beacon is lit at most once a night and a ship comes at most one night in three, so none of it can be farmed for money. The keeper's kindness calls the same `Kindle` as the door does.

## The Steaming Hollow

`Bathhouse` runs soaking as a player activity (`PlayerActivity.Soaking`, which `Simulation.Update` hands to `Bathhouse.Update`). Interacting with a `Ground.Onsen` tile from within reach and with no enemy within six tiles puts the player in the pool; each update restores energy and health only while they stand on pool ground, carrying fractions between ticks, with winter mending half as fast again. A Move command, a hit from `Combat` or a full soak (`SoakSeconds`) ends it through `Rise`. Only a soak run to the end grants the glow: `PlayerState.Soaked` (the day) makes it once a day per player, and `MellowUntil` (a minute of the day, `WorldFacts.GlowEnds`: the boost end, or the day's end in winter) is cleared by `DayCycle`, so nothing needs saving beyond those two numbers. While the glow lasts `PlayerState.Speed` adds a little and a tool swing costs 1 less (never below 1), and the Towel kindness grants the same glow through the same fields. Nothing is bought or sold by soaking, so the only limits are the time it takes, the enemy check and the once-a-day glow, and a bigger company changes none of them. `Settlement` brings Yarrow in when the rockfall is cleared; `Bathhouse.Visit` opens the shop only once they have arrived. The steam cooker is an ordinary machine in `Catalog.Machines`. `WorldUpgrade.Unwind` adds the map and the highlands road, warps and rockfall to older saves.

## Seats and trees

`Seating` runs sitting as a player activity (`PlayerActivity.Sitting`), for the placed items `IsSeat` names. The farmer's position stays where they stood, so getting up never leaves them inside a solid chair; `PlayerState.Seat` says where they are drawn. The seat is checked on every update, so taking it up, or being carried away, ends the sit. A Move, Use or Interact command or a hit ends it too. `PlayerState.Rested` holds the part of a day in which the last rest was given. Once settled, `Daydreams` shows the sitter something in the sky (`PlayerState.Dreamt` keeps it to once a part of a day); the shapes found are shared (`WorldFacts.Daydreams`), and whoever else sits close is given the same one in the same step, so that friends never see different skies.

A picnic blanket is a seat that also keeps up to four dishes as its `Contents`, put there by `Picnics` and passed by for chest commands. `Seating` asks `Picnics` for a helping once, in the step where the sitter settles. What eating does is in `Eating`, shared with eating from the pack, so that a dish is worth the same wherever it comes from; company raises its energy and health only.

A vase (`Catalog.Vases`, which gives its room) keeps its stems as `Contents` too, filled and emptied only by `Florist` and passed by for chest commands. `MapObject.Age` counts the nights since a stem last went in: from seven the flowers are dried, can no longer be taken back and are discarded when replaced or when the vase is taken up, so that nothing is duplicated and no stray touch loses a display. Named arrangements (`Catalog.Arrangements`) are tests over what stands in a vase; each is paid once per settlement (`WorldFacts.Arrangements`), and admiration once a day for each player, which is what bounds what a vase can earn.

Ornaments in `Catalog.Looks` step through `MapObject.Look` when interacted with and nothing else on the tile answers.

`Recital` keeps what is sounding (tile, instrument, player and seconds left) in `GameState.Sounding`, which is neither saved nor sent: it lasts a few seconds and means nothing in a save, but belongs to one game, while the rules objects outlive it. A tile that is already sounding ignores another press, and a farmer can only be playing one of the instruments that need hands. It sends a `tune_<item>` sound and effect (the effect's value is the length), and a `revel` effect each time another kind of instrument joins within reach. The daily bit of friendship is remembered in `PlayerState.Serenaded`.

`Roasting` takes a fire's interaction only when the item in hand is in `Catalog.Roasts`. The farmer's `Roasting` act carries the raw item, and nothing is spent until it ends: then the same item must still be in hand and a fire still near, so that walking off, switching or losing the fire costs nothing and a save or a disconnect part way loses nothing. The daily bit of friendship is remembered in `PlayerState.Toasted`.

`Easels` runs painting as a timed act (`PlayerAct.Painting`) on the placed easel at `PlayerState.Easel`. Nothing is spent until it ends, when the easel, the painter's reach and the canvas are checked again, so walking off or losing the easel costs nothing. The picture is decided at that moment from the map (`Catalog.Views`), the season and the sky, and is an ordinary item (`ItemKind.Painting`, one per view and `PaintingMood`), so it needs no state of its own. The daily limit and the canvas bound what it can earn, and the director never asks for or gives one. A painting is the one thing placed on a wall (`MapState.HangsAt`), where the room's cosmetic furnishings make way for it.

Interacting with a grown tree shakes it (`Actions.Shake`). The tree's `MapObject.Yield` holds the day it last gave something, or nothing, so a tree is worth one shake a day.

## Lantern Night

`LanternNight` handles the lantern, the firework and the kite, and `Festivals` hands it the festival's own parts (sending a lantern up with a neighbor, the evening's end). The festival uses the calendar's day and the usual `Festival` name, so only the calendar can start it: the director's tool refuses once a festival is set, and a declared festival of the same name has no show because `Holiday` tells them apart.

The show is counted from `WorldFacts.Launches`, one entry for each rocket that went up on the settlement in the festival's evening, and one player's rockets count the same as eight players': it takes 4 whatever the number playing, so it is neither easier nor harder with company. Each player's own count is kept in `Derby`, which the day turn clears, and decides who gets the star lantern and the hat; a show happens once a night (`FestivalOpened`), and rockets after it are only for looking at. Nothing pays money, and the items made for it sell for less than their makings.

On an ordinary day a rocket needs an open spot, so that no one lights one among crops and buildings; on a festival evening the plaza is made ready and the rule is dropped. A lantern's wish and a kite's good fortune are each kept per player as the day they were last had (`PlayerState.Floated` and `Flown`), so they cannot be had twice in a day. The kite's quickened step is the same `StrideUntil` as a marching song's, so it lasts to `BoostEnds` and ends with the night's sleep.

The wind is derived, not stored: `WorldFacts.WindOn` makes a storm a gale, wet days calm and clear days breezy about two in five from the world's seed and the day, so tomorrow's wind can be told from the forecast and the weathervane, the digest and the kite all read the same answer.

## Money that cannot be farmed

Players share the purse, so what would otherwise pay out again for no work is limited: a request pays no more than a shop or the merchant's cart charges for the goods or for what goes into them (machine, recipe or campfire), an order no more than a shop does, a computer's later characters get no starting seeds and bread, its characters share a day's flag-run prizes and one racing trophy, a festival prize goes once per character and per machine, the Valley Show pays little for what stood on show the week before, a dye sells for less than the plants that made it, and the chests of the mine and the barrow refill weekly.

## The supper

`Supper` runs the tavern's evening from `GameState.Supper`, so a service saved or joined part way carries on as it was. The board of fare is drawn once a day from its own seeded chance and kept to dishes whose makings the settlement can come by (`IProvisions.Obtainable` follows recipes and machines a few steps, and does not count a crop resting out of its season), falling back on crops that could be sown only when fewer than two qualify. Opening the service calls Juniper home from any outing (`ICompanions.Recall`), and seated villagers do not shop at the farm stand. Seated villagers are held out of `VillagerLife` (`SupperState.Holds`) and out of reach of talk until they leave. Rewards go straight into a pack or wait for a later dish: nothing given once is dropped in a room that is shut when the service ends. Crowd size follows the players in the room at each step, never those merely connected, and with nobody in the room the service holds still. Nothing is timed against the players: diners wait as long as it takes, and `SupperState.Missed` counts those sent home unfed when the service is closed early or given a dish they dislike, which is what the flawless night depends on.

Money is bounded three ways: the day of the last service is saved, so reloading or rejoining cannot bring a second; a dish pays no more than selling it would, and where it can be had for money (`FarmStand.Cost`) pay and tip together stop at that price; and tips share one nightly jar.

## Shared costs

Projects, obstacles and trade runs take materials from every connected player's pack, the one asking first, and gold from the shared money. Nothing is taken unless everything can be paid.
