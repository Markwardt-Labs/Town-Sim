# Progression

How a campaign opens up, from the first tent to the last unlock: what gates each feature, area and mechanic. It is an overview for review, not a description of how each thing plays. `ProgressionDocTests` fails when a villager, mission, obstacle, project, home upgrade or great work in the catalog is missing from this file, so a new one cannot be added without a line here.

## The shape of a campaign

1. **Start.** A tent, a workbench beside it, an axe, a pickaxe and parsnip seeds. Only the Pack, Self and Journal tabs exist. The message board stands in the square.
2. **Settle.** Recruit villagers from the board, tier by tier, and feed them. Villagers teach recipes, sell goods, open areas and raise the settlement's tier.
3. **Open the valley.** Villagers clear obstacles, each opening an area with its own resources, creatures and villager.
4. **Go deeper.** The mine, the barrow and the Undervault give the materials for great works, which in turn open the sky, vehicles and automation.
5. **Fill the town.** Twenty villagers, finer homes, every building, friendship, festivals and achievements.

## First steps (the mission list, in order)

A step completes once its counter has reached its target, whatever order things happen in. What a step reveals is in the last column.

| # | Mission | Counter | Reveals |
| --- | --- | --- | --- |
| 1 | Read the message board | Board used once | Pell is listed |
| 2 | Gather wood | 20 wood | Rowan becomes recruitable |
| 3 | Break stone | 15 stone | |
| 4 | Gather fiber | 10 fiber | |
| 5 | Make a hoe | 1 hoe crafted | Marigold becomes recruitable |
| 6 | Make a watering can | 1 can crafted | |
| 7 | Plant parsnips | 6 planted | |
| 8 | Harvest parsnips | 6 harvested | |
| 9 | Put up a tent | 1 tent built | |
| 10 | Recruit a neighbor | 1 recruited | Relationships and Calendar tabs |
| 11 | Welcome three neighbors | 3 residents | |
| 12 | Build a thriving settlement | 8 residents | |
| 13 | Better homes | 1 home upgrade | |
| 14 | Feed the town | 30 meals given | |
| 15 | Raise the tavern | Tavern built | |
| 16 | Welcome twelve neighbors | 12 residents | |
| 17 | Open the market | Market built | |
| 18 | Five finer homes | 5 home upgrades | |
| 19 | A home for everyone | 20 residents | |

## Tabs and menus

| Tab | Available |
| --- | --- |
| Pack, Self, Journal | From the start |
| Relationships, Calendar | After the first neighbor is recruited |
| Map | After the first obstacle is cleared; it draws only the settlement and cleared areas |
| Crafting panel | At a workbench, furnace or campfire |
| Message board | At the board: Neighbors and Requests tabs |

Journal sections grow only once a record has an entry. Neighbors who have not moved in appear nowhere but on the board.

## Settlement tier

The tier is checked as things change and announced when it rises. Each tier decorates the square.

| Tier | Name | Needs |
| --- | --- | --- |
| 1 | Camp | The start |
| 2 | Hamlet | 2 villagers and a cabin |
| 3 | Village | 4 villagers and the well |
| 4 | Town | 6 villagers and the market |

## Villagers

The board lists a tier once enough villagers live here (tier 2 from 2, tier 3 from 4, tier 4 from 8); a villager must also be unlocked by the condition below. A villager who is not unlocked is a nameless note on the board. Each is recruited with a tent and supplies, moves in the next morning and then needs a meal a day.

| Villager | Tier | Unlocked by | Teaches or opens |
| --- | --- | --- | --- |
| Pell | 1 | The start | Letters and parcels by post |
| Rowan | 1 | 20 wood gathered | Building, the bridge, the log, Gannet Head's stair |
| Marigold | 1 | A hoe made | Seeds, the greenhouse, the bug net |
| Bram | 2 | Rowan lives here | Tool upgrades, smelting, rings, the rockslide and icefall |
| Sable | 2 | The ancient fallen log cleared | The bow, the warden's arena |
| Finn | 2 | The broken bridge mended | Fishing gear, the causeway, the sailboat, the diving helmet |
| Elowen | 2 | The ancient fallen log cleared | Herbs, the boardwalk, the mushroom log, pottery |
| Hazel | 2 | Marigold lives here | Animals, coop, barn, stable and hutch |
| Juniper | 3 | 4 villagers and the well | Dishes, the supper service |
| Cassius | 3 | Mine floor 5 reached | Gems, relics, curios, the thorn ward, the barrow door |
| Tamsin | 3 | Bram lives here | Machines, the hatch to the Undervault, the workshop |
| Wren | 3 | Hazel lives here and 5 animal goods collected | Pets |
| Orrin | 3 | Bram lives here and mine floor 8 reached | Geodes, the rockfalls, the dunes road, the crater path |
| Samira | 3 | The buried caravan road cleared | Trade runs |
| Ione | 4 | Settlement tier 3 and Cassius lives here | The sky: telescope, moon and stars |
| Lark | 4 | The tavern built and Juniper lives here | Songs |
| Odile | 4 | Elowen lives here and mine floor 6 reached | Slimes, brewing |
| Teasel | 4 | Tamsin lives here and 3 woven goods made | Weaving, dyes |
| Halvard | 4 | The washed-out sea stair mended | The lighthouse, the seeker's needle |
| Yarrow | 4 | The steaming rockfall cleared | The bathhouse and hot pools |

### What a villager asks, and what they teach

- **Home levels.** A tent is raised to a cottage, then a house, then a villa. Each level first needs the villager's **request** (one item in a number, different at every level; delivered from the pack on the board), then materials and gold. Each raises the meal they expect, widens their stock and unlocks their finer recipes.
- **Learning.** Whatever a villager can newly teach (after moving in, and again after each upgrade) must be learned by talking to them, with the **Learn** button in the talk. Until then those recipes cannot be crafted. Lessons belong to each player. Songs are learned on talking, as hearts allow. The Relationships tab marks who has something to teach.
- **Unhappy villagers.** Three days without a meal closes a villager's shop, lessons, errands and services until they are fed.

| Level | Home | Materials | Gold | Meal they expect |
| --- | --- | --- | --- | --- |
| 0 | Tent | Wood and fiber or stone | Up to 300 | Any food |
| 1 | Cottage | 50 wood, 20 stone | 300 | 40g |
| 2 | House | 100 wood, 60 stone | 1200 | 90g |
| 3 | Villa | 150 wood, 100 stone, 3 iron bars | 4000 | 180g |

## Buildings

Built where the player places them, from Rowan's shop (a villager's tent or home is started from the board). Each is listed once its prerequisite stands.

| Project | Needs first | Opens |
| --- | --- | --- |
| Cabin | | Marriage; hamlet tier |
| Farmhouse | Cabin | A fireplace; children |
| Manor | Farmhouse | The finest player home |
| Village Well | | Village tier; wishes; Juniper |
| Tavern | Well | Evenings and festivals; Lark |
| Market Square | Tavern | 15% more for everything sold; weekly crop call; town tier |
| Coop | Hazel | Birds and rabbits |
| Barn | Coop, Hazel | Cows, sheep, goats, pigs, alpacas, yaks |
| Slime Hutch | Hazel | Slimes |
| Greenhouse | Marigold | Crops of any season |
| Stable | Hazel | A horse to ride |
| Tinker's Workshop | Tamsin | Great works and steam vehicles |

## Areas and obstacles

An obstacle is cleared by interacting with it, once a villager who can help already lives here, with materials from every pack and money from the shared purse. Cleared areas also unlock the villagers listed above.

| Obstacle | Helper | After | Opens |
| --- | --- | --- | --- |
| Broken Bridge | Rowan | | The river; Finn |
| Rockslide | Bram | | The mine |
| Ancient Fallen Log | Rowan | | The forest; Sable and Elowen; the forest shrine |
| Thorn Ward | Cassius | | The ruins and the Ruin Golem |
| Washed-out Causeway | Finn | | The coast |
| Mountain Rockfall | Orrin | | The highlands |
| Sunken Boardwalk | Elowen | | The marsh |
| Buried Caravan Road | Orrin | | The dunes; Samira |
| Holed Sailboat | Finn | | Gull Isle and the sunken reef |
| Choked Crater Path | Orrin | Holed Sailboat | The volcano |
| Washed-out Sea Stair | Rowan | Washed-out Causeway | Gannet Head and its sea cave; Halvard |
| Steaming Rockfall | Orrin | Mountain Rockfall | The Steaming Hollow; Yarrow |
| Seized Brass Hatch | Tamsin | Ancient Fallen Log | The Undervault |
| Frozen Icefall | Bram | Mountain Rockfall | Frostpeak |
| Sealed Barrow Door | Cassius | Buried Caravan Road | The Sunken Barrow |

Other places have their own gate:

| Place | Gate |
| --- | --- |
| The warden's arena | Sable lives here |
| The sunken reef | The sailboat mended and a diving helmet (Finn's recipe) |
| Skyholm | The Skylark built |
| The traveling merchant | Anyone has moved in; days 5 and 6 of each week |
| The forest shrine | The forest open; six offerings, each blessing the settlement |

## Deeper places

- **The mine.** Floors go down as rocks uncover ladders; copper everywhere, iron from floor 4, gold from floor 8, crystal from floor 10. Floors below 3 wait for the steam drill, below 6 for the steam pump. Special floors and champions appear from floor 3.
- **The Sunken Barrow.** Ten floors, laid out afresh each day. The Barrow King drops the seal for the khopesh.
- **The Undervault.** Ten floors, one old machine to sketch on each of floors 1 to 9, and the Brass Colossus at the bottom. Its salvage and sketches feed the great works.

## Great works

Built at the Tinker's Workshop, one at a time, by a villager who lives here, from a sketch of an old machine found in the Undervault (the floor is in brackets).

| Great work | Builder | Sketch needed | Gives |
| --- | --- | --- | --- |
| Aether Lamps | Tamsin | Ever-Lamp (1) | Lit roads; more energy back each part of the day |
| Steam Drill | Bram | Flywheel (2) | Mine floors below 3; extra ore |
| Steam Foundry | Bram | Crucible (3) | An extra bar per smelting |
| Steam Pump | Finn | Bellows (4) | Beds watered each morning; mine floors below 6 |
| Boiler House | Orrin | Hearth (5) | Outdoor crops ignore the season |
| Clockwork Tower | Cassius | Escapement (6) | Machines finish a day sooner |
| The Skylark | Rowan | Sky-Bag, Helm, Orrery (7 to 9) | An airship: trade flights and Skyholm |

Four steam vehicles (tractor, strider, and the others on the workshop page) follow once their great works stand.

## The player

| Progression | How |
| --- | --- |
| Skills | Six skills, levels 0 to 10, raised by doing; a choice of two perks at levels 5 and 10 |
| Tools | Copper, then iron, then gold, at the blacksmith (5 bars and money each) |
| Hearts | 0 to 10 with each villager, per player; gifts, talks, festivals |
| Presents | At 3, 6 and 9 hearts |
| Errands | 4 hearts |
| Companions | 5 hearts |
| Kindnesses | 6 hearts |
| Courtship | 8 hearts and a bouquet |
| Marriage | 10 hearts, a lantern pendant and at least a cabin |
| Children | A married couple with a farmhouse or manor, a week after the wedding |
| Recipes | Learned from each teacher by talking, per player, and tied to the teacher's home level |
| Songs | Lark teaches one a talk as hearts allow |
| Brews | Odile, by hearts; discovered by trying ingredients in a cauldron |
| Achievements | 113 for the settlement |
| Lost books and founders' pages | Found through the valley's work; shared by everyone |

## Time-gated and recurring events

| Event | When it begins |
| --- | --- |
| Festivals | Once anyone lives here: days 14 and 24 of every season, and Lantern Night (summer 19) |
| Anglers' Cup | Day 7 of each season, once a neighbor who fishes lives here |
| Valley Show | Every seventh day: the 7th, 14th, 21st and 28th |
| Settlement orders | The first day of a week, once two villagers live here |
| Market's call | Weekly, once the market stands |
| Lost property | From day 3 |
| Skylark flights | Every seventh morning after she is built |
| Hide and seek | One game a day, in fair weather, with its seven players |
| Trade runs | Once Samira lives here |

## Keeping this up to date

Change this file with the change: a new villager, mission, obstacle, building, home upgrade or great work, a changed unlock condition or cost summary, or a new tab or area gate. `ProgressionDocTests` guards that nothing in the catalog goes missing; whether the conditions still read correctly is for the change to check.
