# Maps

`MapState`, `MapGenerator`, `Movement` and `Pathfinder`: the tile maps, how they are made and how characters cross them.

## Layers

A map is a grid of ground bytes with sparse dictionaries of objects and tilled soil by tile index, plus buildings, warps and named places, and, where it is big enough, a division into areas (`AreaTiles`). A tile is blocked by water, walls and rock walls, by a building, or by most objects; weeds, forage, saplings, ladders, dig spots, traps, paths, torches and rugs can be walked over.

## Areas

The overworld (the settlement, forest, river, ruins, coast, highlands, marsh, dunes, Frostpeak, Gannet Head and the hollow) is one map of many areas, and the isles (Gull Isle and the volcano) another; everything else is a map of one area. Areas are cut out of a stitched map along natural borders, are crossed with no seam, and are loaded and unloaded one by one as players move.

## Generation

The insides of the coop and barn are laid out when first needed, like the greenhouse, and persist. The overworld and the isles are stitched from a piece for each area (`MapStitcher`), and the reef, sea cave, arena, the tavern's dining room and the players' home are made once, from the world seed, when a world is founded, and persist. A piece is generated in its own authored coordinates, and the descriptions below speak of those. Stitching grows each piece into a much bigger area and moves it, but the authored place keeps its coordinates relative to `RegionInfo.X/Y`.

## Growing areas

`MapGrower` wraps each piece of the overworld and the isles in wild country, so that an area is two to four times the size of what was authored (the settlement is 128 by 96) and has a ragged, lobed outline rather than a box. The margins round the authored place are `RegionInfo.Left/Top/Right/Bottom`, and how each area's country is made is `Catalog.Growths` (open ground, knolls, pools, patches and what grows or lies about, by density). The country is a lumpy blob round the place, whose reach varies with a value noise; where the place's own water runs off its edge it runs on a little way. The authored place's ring of trees or rock is worn away where open country lies beyond it, so the country runs into it. Knolls, pools and patches come from other noises, thinned of scraps and kept clear of the place's edge. Sea areas (the isle and the headland) are open water with islets, crossed by bridges.

Every way out of the place is carried to the edge of the whole area (a gated pass takes its obstacles with it) and a winding track, bridged over water, is trodden from there to where it was, after a straight stub of four tiles that the arrival beside the way in is kept on. A few more tracks lead to clearings. Anywhere a way in arrives at a place's edge (`ICatalog.Entry`, used by `MapGenerator.Exit`) it is carried out the same way, so a way from another place arrives at the outer edge. Land that no way reaches is flooded or raised, so nothing grows where a walker cannot go. Landmarks (`Catalog.Landmarks`, small layouts of existing objects drawn as rows of characters) are stood next, one of every kind before any kind is repeated (so every kind is found before a favorite crowds the others out), on open ground with a tile of clearance all round, off the tracks, away from the ways out and from one another, and each is kept as a place named `<landmark>_<n>`; the clearance is then kept clear of scatter, so what is inside can always be walked to. Scatter is laid last, off the tracks, with trees in stands and never within two rows of another in a column or in the shade of rock.

Rock cliff (`Ground.Cliff`, `Crag` and `Bluff`) stands only as mountains, so that no knoll, bar or arm of it litters the country. Wild country raises them from a broad noise, few and large, and the ridge along the north of the farm has a mountain raised behind it (`GrowthInfo.Massif`), so that it is the face of one. `MapState.TrimSmallRock` then gives back to the commonest ground round it, neither water nor a path where it can, every part narrower than three tiles and every body with fewer than 120 tiles or no block of five by five (the map's edge and the dark counting as rock). It runs on each grown area after land that nothing reaches is flooded or raised (so before landmarks and scatter are placed), on the stitched map after the areas are cut, and on an island once its ridges, pools, patches and landing are laid. The crosses of cliff that are the headland's sea stacks and rock a way is cut into are left alone, and the sea cave, being a room, keeps its cliff walls as authored.

A road is planked wherever it meets water, which leaves a stray plank or two where it only clips the corner of a pool. `MapState.PaveStrayDecks` turns into path each deck that has water on no two opposite sides of it, and runs on the stitched map after the areas are cut.

Roads are authored as rectangles, so `MapState.WindRoads` bends them once the areas are stitched: any stretch up to three tiles wide that keeps to the same columns or rows for eight tiles or more drifts aside and back by a tile (two on long ones), differently on each seed. Both ends stay put, as does any part beside a way out, a building, a named place or water, and it only moves onto open soft ground, so every road still leads where it did and causeways stay straight.

Every area where trees grow wild has a kind of country (`Catalog.Biomes`, keyed by area) naming its one tree, so that nothing natural in an area looks out of place beside the rest: it is the only tree the generator scatters there and walls the area in with, and the only one a sapling that comes up there by itself grows into (`DayCycle`; a sown one grows true to its seed). The settlement and the river are oak woodland, the forest and the ruins pinewood, the highlands fir, Frostpeak snow-laden pine, the marsh willow, and the coast, Gull Isle and the oasis of the Dunes palm (the Dunes walled in by cacti). Seasons change how each tree looks, never which tree it is.

The settlement is shaped around the places the game names: a ridge of cliffs along the north (broken only by the mine road, with rock right up to the road on both sides), a ragged treeline on the other sides, a spring pool in the west and a lake in the south east whose two brooks are crossed on planks, winding roads meeting at a rounded green, footpaths past the house plots, and trees gathered into groves. Only the look of the ground varies with the seed (the ridge, treeline, groves and growth); roads, water, the farm and every site stay put, so buildings, pitches and places can be fixed tiles. Groves are kept off the water and the foot of the ridge, where crowns would hide them: a crown reaches four rows above its tree and a column to either side, so no tree, of the groves or the treeline, stands where it would hang over the rock, and no bush right below it. Nothing grows on the ridge itself. A scrap of land that the brooks or the treeline cut off from every road, where forage would come up with only a boat to reach it, is flooded or given to the woods. On every map a tree is never laid, nor comes up as a sapling, within two rows of another in its column (`MapState.Crowded`), where the two crowns would run together into one.

The settlement reserves the farm plot, the paths, every house plot and the ground for projects, including the animal yard below the coop and barn, from scattered growth, so later buildings have room. The forest keeps a clearing and a path for the shrine. The greenhouse, stable and slime hutch plots are not kept clear this way: building them sweeps away the wild growth, and none sprouts there afterwards. The slime hutch and its pen are swept the same way when built; the pen stays ordinary ground. Nothing comes up of itself, overnight or by the storyteller, on a way into or out of a map or before a door. House doors are fixed per owner; a home's footprint is derived from its door and tier. Natural scenery that never goes (cacti, banana plants, tikis, coral) can close a ring around a tile on the isle, the dunes or the reef, so each is opened up afterwards (`Unwall`), as are saved maps on load.

## Set pieces

The floors of the mine, the barrow, the Undervault and the sea cave carry a few small composed sights, in the same `LandmarkInfo` layout and legend as the landmarks of the wild country, kept apart in `Catalog.SetPieces` by the kind of floor (`mine`, `barrow`, `vault`, `seacave`). A mine floor also draws on `mine_<theme>`, `mine_<stratum>` and, from floor ten, `mine_deep`, and its first piece is one of those when it has any. Each floor lays up to three (four in the sea cave) at the end of generation, each at most once, using only objects and items that already have art. `MapGenerator.Stage` stands one on bare floor with a clear tile all round it, away from every way in and the spawn and from the pieces before it, and takes it up again if any tile that could be walked to before no longer can, or a thing to gather or dig is cut off. Each piece is kept as a place named `<name>_0`. The pieces are drawn from a random generator of their own, so a floor's walls and scatter are the same with or without them. The tenth floors of the barrow and the Undervault, and the mine floors where a boss waits, have none.

## The barrow

Floors one to nine are six rooms, one to a part of the map, dug and joined in a snake from the bottom, so they are connected by construction; the stair goes in the room farthest to walk to. The tenth is a fixed hall. Urns, braziers and sarcophagi are solid, so each is only stood where the open tiles stay one piece and nothing solid is beside it. Its doorway is a building in the dunes, sealed by an obstacle in front.

## The Undervault

Floors one to nine are a middle chamber ringed by five rooms and a landing, each joined to the middle by a passage (now and then two neighbours to each other as well), so they are connected by construction. The stair goes in the room farthest to walk to, and the floor's old machine (`Catalog.Studies`, a `relic_` fixture) stands in the middle chamber, where nobody can miss it. A two by two cistern is dug last, only where a ring of clear floor is left all round it, so it can cut nothing off. The tenth is a fixed hall with the colossus at `core`. Its hatch is a building up the forest's north road, sealed by an obstacle in front like the barrow's.

## Skyholm

Skyholm is four islets in open sky (`Ground.Chasm`, drawn as sky here), made from the world seed the first time anyone goes up and kept from then on, so a campaign needs nothing added to reach it. Its updrafts are warps whose target is the map they are on: each sets a traveller down beside the warp that blows back, never on one, so nobody is bounced to and fro. The pier's two warps are the way down, as is the balloon beside it. Nothing solid is scattered on a path, a rim, a bank of the tarn or beside an updraft, and `MapGenerator.Unwall` opens whatever is walled in anyway.

## Far islands

Each `IslandInfo` in the catalog is one map (its id is the map's and its area's), made by `MapGenerator.Island` from the world seed the first time a ship sails there and kept from then on, like Skyholm. The land is a radial blob with a wobbling edge, ringed by the island's shore ground, with ridges, pools and patches laid by its `GrowthInfo` and its scatter sown the way `MapGrower` sows a region, except that nothing is sown on the way up from the pier to the middle, which is always open ground. The island's landmarks (`Catalog.Landmarks`, keyed by the island's id) are stood on its open land before the scatter, the same way, but off the way up and its places. The pier is two warps back to the island's dock on the sea. Each island also has a `camp_site` scenery at `Places["camp"]`, places for the outpost's `hut` and `hall` buildings (raised by `IIslands.Raise` as its level climbs, stored as the world total `outpost_<island>`), `res0` to `res2` where its three islanders wait (`IResidents`), and its boss lair at `Places["boss"]`, the walkable cell farthest from the landing. Chests (`Bury`) are only put on tiles that can be walked to from the landing and at least fourteen steps from it, ten apart. Whether land or sea is meant by a tile is just its ground, so none of the region machinery (biomes, borders, stitching) applies, and the map carries no biome entry.

The slip is part of the coast: two beach tiles of one hull obstacle, which clearing turns into the `ship_<hull>` scenery on the first tile and an invisible `ship_berth` on the second, so the finished ship is one 2 tile wide thing to interact with.

## The sea

`MapGenerator.Sea` makes one 100 by 70 map of water the first time anyone sails, kept from then on. The home port is a sandy islet with a bridge at the south whose two warps lead back to the coast; every island has a dock (`IslandInfo.Dock`), another islet with a bridge whose top row warps to the island's landing. Sandbars carry a chest or a wreck, and reefs are obstacle scenery kept away from docks and bars. The map is crossed afloat: `Actions` lets a farmer in a boat use anything on this map. `IMapGenerator.Drift` raises or washes away the weekly drift isle, a sandbar with three chests and a wreck.

## Frostpeak ground

Snow, ice and spring water are grounds of their own, all walkable. Ice fishing needs no rule of its own: the holes in the lake are ordinary water tiles. A tile warms (`MapState.Warms`) when it or one of the eight around it is spring water, so the hot spring is only a matter of ground, with no object to keep.

## The reef

The reef has no walkable way in: its dive raft on the isle moves a diver, and its warps (the anchor line) only lead back to the pier. It counts as indoors (`MapState.IsIndoors`), which is what keeps weather, sky events, horses and bombs out of it, so code that means "has a roof" must allow for it. Chasms block, and vents are a ground of their own whose bubbles are only to look at, and nothing is set on them or the eight tiles around (`MapState.BesideVent`). Its sand channels are kept bare, so the anchor line always connects to the wreck.

## The volcano

The mountain's lava is a ground that blocks, and quenching turns it into basalt, a ground that does not. A river of it runs from cliff to cliff and a moat rings the summit, so the far side is reached only by quenching; only salamanders swim it. Since ground changes during play, a changed tile is sent with its ground. No tile of lava is left jutting alone from a pool or the river, since rounded banks make a knob of it.

Lava only ever gives way during the day, so ground once walked stays open, and it all flows back at the day change, when everyone has been sent home. Whoever or whatever is still on a closed tile is put at the way in. A new tile of basalt is never somewhere a lost keepsake or treasure is put, and nothing can be placed on the map, so a night takes nothing of a player's.

## Gannet Head

The headland is open heath and shingle ringed by `Ground.Cliff`, which blocks, and its sea cave is an indoor map (`MapState.IsIndoors`, so weather and sky stay out) of `Ground.Brine` floor in cliff. Both have a trodden way from their entrance to every place the game sends someone: the lighthouse door, the looking glass, the chest and the cave mouth, and the scatter keeps the lookout and chest clear. The coast gains a track north to the foot of the stair so that the way up is never lost under sand. The lighthouse is an ordinary building sprite, drawn 32px taller than its footprint, with a second, lit sprite that the view swaps in while the beacon burns.

## The Steaming Hollow

The hollow is a walled valley: `Ground.Bluff` blocks and forms its rim, `Ground.Tuff` is the walkable warm rock, and `Ground.Onsen` is a walkable pool that is the only ground a player can soak in (nothing is placed or sprouts on it, and no lost thing is put there). The cold tarn is ordinary `Ground.Water`. A road runs from the west entrance past each pool and to the bathhouse door, with spurs to the chest and pools, and the rims and the ground around pools are kept clear of scatter, so the bathhouse front, every pool bank, the tarn's bank, the chest and the way out can be walked to whatever the seed. `MapState.BesidePool` finds the tuff a pool warms, which the view draws bare in winter while the rest lies under snow, and which sprouts nothing. The highlands gain a paved road along their east end to the rockfall that gates the hollow. Bamboo that would wall anything else in against the bluff is cleared once it has grown (`MapGenerator.Unwall`).

## The arena

The arena is a walled yard of sand entered through a gate building at the east end of the forest road, which only opens once Sable has arrived. It counts as indoors (`MapState.IsIndoors`) for the same reasons as the reef, and nothing can be placed on it. Its enemy gates, gong and strongbox are fixed, so a bout never finds them built over.

## The dining room

The tavern's supper has an indoor map of its own with fixed tables, entered by the tavern door only while a service runs (the door opens the shop otherwise). Nothing can be placed or swung there, so a seat is never built over.

## The far stops

The Reed Delta (`delta`) and the Northern Fjord (`fjord`) are separate single-area maps, made from the world seed on the first ferry ride to them and kept in `GameState.Maps`, like Skyholm. Each has a pier landing with its ferry post, scenery places, forage, a stall and a keeper, and its beasts are set out afresh each morning. They are reached only by ferry, so no area stitching or growing applies to them.

## Seasonal ground

Some ground changes with the season, on the host, tile by tile, marking each change: the river's shortest crossing and the marsh ford turn between water, ice and mud (found once from the map itself, a run of water with banks at both ends, so it needs no authored coordinates), and winter snow drops breakable drifts on the highlands road. Everyone standing on a tile that closes is set on the nearest open one, and drifts can always be broken with a pick, so no season traps a player. These use the ordinary grounds (`Ice`, `Mud`, `Water`) and objects, so they draw and sync like any other change.

## Obstacles

Each gated way (out of the settlement, from the river to the coast, from the coast to the dunes and to the isle, from the forest to the highlands and the marsh, from the highlands up to Frostpeak, from the isle up the volcano from the coast up to Gannet Head and from the highlands east to the Steaming Hollow) is two warp tiles with two obstacle objects in front, the border or the sea making them the only way through. The dunes' cacti block, so their buried road, bare of everything, keeps the way to the caravan stall and the far chest open on every seed; the isle's winding sand tracks do the same from its landing to every shore, and Frostpeak's trodden tracks to its lake, spring and chest. One of the pair draws the picture. Clearing removes both, and mending the sailboat also leaves it moored beside the jetty.

## Home decor

The home's floor and walls are not part of its map: `WorldFacts` holds the chosen styles and the ground is drawn with their tiles. They therefore survive the map being made anew when the home grows. The first style of each is the plain look. A tent (`MapState.Tent`, every interior of the lowest home level) ignores them: it is drawn in canvas walls over a groundcloth, with no rug, rail, skirting, window, mat or frame of boards. It is a small peaked shape (five by six, three by three of floor) holding one sleeping bag and nothing else, for the players' tent and a neighbor's alike; the first chest comes with the cabin (`Settlement.Remodel` keeps the new room's own chest when the old room was a tent, and carries over whatever was set down in it).

## Walking

Positions are in tiles, at the character's feet, and collision tests a small box there, one axis at a time, so characters slide along walls. Ground, buildings and beds fill their tiles, but only the lower part of a standing object's tile is solid to farmers (`MapState.Behind`), so that they can step up behind a tree or a fence and be drawn behind it. That open strip and the box above the feet are together shallower than the box, so nobody slips between things stacked one above the other. A farmer in the strip still counts as standing on the tile above (`MapState.Underfoot`), which tools, prompts and throws are aimed from. Villagers, animals and enemies keep to whole tiles. A character already overlapping something blocked (a sapling that grew, a thing placed) is set down on the nearest open tile when next moved; letting them walk out would let them pass through whatever stands around.

Each thing fills a set of tiles of space (`MapObject.Solid`, a `Voxel` being a column, a row and a storey), and `MapState.Fits` lets one be set down only where all of them are free of other things and of buildings. A tree is a trunk two storeys high under a crown a tile out to every side, so two keep three tiles apart and none stands right against a building, while whatever is low (a bush, a rock, a fence) may stand right by a trunk. A bush, wild, of tea or of the woods' edge, fills two tiles of ground side by side; anything else fills its own. Whatever sets down a tree or bush checks `Fits` first, world generation ends by taking away any wild one that later building left without room (`MapState.Thin`), and a building going up clears the trees whose crowns would reach over it. The woods' edge (scenery trees) walls the land, so the places are first laid out with one on every tile of it, which real trees keep clear of. Once the stitched map is finished, those trees are thinned to the same spacing as any other, and every tile they leave is taken by another natural thing that can never be cleared, so the wall stays closed: mostly bushes, with the low things of the country between (`BiomeInfo.Underwood`), rocks and reeds where the ground is water so that boats stay out, and nothing on rock cliff, which walls by itself.

A thing with more than one tile of ground is still one object, kept at its left tile: `MapState.ObjectAt` finds a bush from the right tile too, so everything that asks whether a tile is taken or blocked needs to know nothing about it. Whatever changes or removes one goes by `MapState.Anchor` or `MapState.Remove`, so that the tile it is kept at is the one marked.

## Villager paths

Villagers use A* over the settlement with a cap on tiles explored. With no way found, they appear at the goal rather than stand stuck behind a player's fences. Indoors is not walked: at the door they appear in the middle of the room, or on open floor near it that no other villager has, and leaving puts them outside it. Nothing solid can be set down on a villager or a child, nor, by placing, planting, rebuilding or a home going up, before a building's door or where a way from another map lets out (`GameState.IsDoorway`). Each takes an offset from a shared spot so they do not stand on one another; one whose tile is built over or under water takes an open one nearby that is nobody else's.

## The town's new quarter

After the overworld is stitched, `MapGenerator.Raised` clears four stretches of wild country beside the settlement (`Catalog.TownGrounds`) to grass, removes what grew on them, and treads footpaths through them: a road winding north to south between the building sites, and narrower tracks of uneven length wandering off it past every neighbor's door (`Catalog.TownDoors`). The seed bows each stretch to one side or the other, so the quarter reads as trodden ground rather than a planned grid; a building site needs only open ground, not a lane of its own. It runs for every seed, so a building or a door never lands in rock, water or wood; `TownGroundsTests` checks the footprints are open and reachable from the plaza and that no footpath runs ruler straight.

