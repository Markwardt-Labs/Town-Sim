# Areas

`Areas` in `Source/Simulation/`, `AreaState` and `MapState` in `Source/State/`, `MapStitcher` in `Source/World/`, and the streaming in `HostSession` and `ClientSession`: how the world is divided, how its parts connect, and which of them are loaded.

## Maps and areas

A **map** is a part of the world that is joined to the others only by warps: the overworld, the isles, a mine floor, a house. An **area** is a large section of a map that can be loaded and unloaded on its own. Whether a map has several areas depends on whether it is big enough for that to make sense: the overworld and the isles are cut into areas, while a mine floor, a room or the arena is a single area whose identifier is the map's own. Area identifiers are unique across the world, so most code names an area and finds its map with `GameState.MapOf`.

Areas are never separate maps joined together. A map with several is one `MapState` (one set of tiles, objects and soil) whose `Areas` and `AreaTiles` say which area each tile belongs to, so a tile, a building or a crowd of enemies has no seam at an area's edge, and the border between two areas is wherever the cut fell.

No identifier of an area or a map is ever shown; the world is simply there to walk through, and crossing a border says nothing. Where the game must say roughly where something is (news of a lost thing, a waystone list), `MapState.Whereabouts` gives in-world words for the area.

## Cutting a map into areas

`MapStitcher` builds a multi-area map from separately generated pieces (`MapGenerator`), so each piece still has its own authored layout and local coordinates:

1. Each piece is first grown (`MapGrower`, see Maps): wrapped in wild country into a much bigger area, whose own rectangle is `RegionInfo.AreaX/AreaY/AreaWidth/AreaHeight` and whose authored place lies inside it at `X/Y`. The grown areas are then laid at their places in `Catalog.Regions`, with a gap of about ten tiles between neighbors that are joined.
2. The exits that the pieces pair up are joined by a carved two-wide road from the outer edge of one area to that of the other, so every connection is open ground. Gated passes keep their obstacle objects.
3. Country of the same kind as the rim of each piece is then raised, four or five tiles deep, round every tile of land and road, so that areas and roads are walled in by cliff, wood or sea, and the edge of an area is the ragged edge of its land. Any rock cliff left narrower than three tiles by the roads and the ragged edge is then given back to the ground round it, once the areas are cut.
4. Each tile is then given to an area by a multi-source Dijkstra over the tiles with a noisy cost, seeded at each piece's tiles. The borders therefore follow the land rather than a grid: they fall near the middle of the gaps and corridors, and `AreaState.Borders` lists the areas that touch.

The place as authored keeps its coordinates (`AreaState.Origin` is the corner of the authored place, not of the whole area), so code that names a spot in an area's own terms goes through `MapState.At(area, x, y)`, `ICatalog.Spot` or `Zone.Local`, and named places of a multi-area map are keyed `area:name` (`PlaceOf`, `TryPlace`). A system that works on one area at a time (growth, spawning, scatter) uses a `Zone`, which is an area of a map with its tiles and objects.

## Connections

Two areas are connected where a player can pass from one to the other. Connections inside one map are **seamless**: the player walks across the border and nothing happens. Connections between maps are **warps**: a way out of a map (in either direction, so both are next to each other whichever holds the warp), a door (a building's inside, next to the area the building stands in), a stair (a dungeon floor is next to the floors above and below it) and the airship's lift (the settlement and Skyholm). `IAreas.Neighbors` answers from the areas that exist, so a floor, a room or a sky isle nobody has entered yet is not there to be next to anything; they are made when first entered. Connections are mutual, which `AreasTests` checks over a whole world.

## Loaded and live

An area is **loaded** for a player when they are in it or it is next to the one they are in (`IAreas.Loaded`), and unloaded otherwise. Waystones and similar jumps are not connections: the destination is loaded the moment the player is moved there. The areas loaded for any active player are **live** (`ISimContext.Live`), and everything that runs every frame works only on live areas: enemies move and fight, insects and birds come, villagers walk where someone can see them. The host keeps every area as plain data. A dormant area has no one watching it, so nothing in it moves; the day turn works on all of them, so crops grow and the world changes there as ever, and what it holds is saved with the rest. A system that needs a player to be somewhere asks about areas (`GameState.AreaOf`, `IsLive`), not maps.

## Streaming

A joined player's copy of a map holds only the areas loaded for them (`MapState.Held`); the tiles of the others are void and hold nothing:

- Joining sends the game with a slice of each map (`MapState.Slice`).
- Each step the host works out what is loaded for each player and sends a slice of any area newly loaded, before the message that moves the player there, so what they arrive on is always held. The client folds it in (`MapState.Merge`). An area no longer loaded is let go with the `Gone` message, after the player messages, so nobody is still thought to stand in it; a map with no area left is dropped.
- Changed maps and tiles go only to those holding the area they are in, and the snapshot of what moves (enemies, drops, insects, birds, balloons, arrows, spit, bombs, shoals and glints) lists only what is in the areas each receiver holds. Players, villagers, farm animals, hutch slimes and pets are always sent, since they are few and the menus list the whole roster wherever the player stands; the world view draws only those on the shown map.
- An area that comes back is sent as it now stands, so a change made while it was away needs no replaying.
- What a player sees past the areas they hold is drawn country, not void: the view extends the nearest held land (`Backdrop`, an assumption that it is typical of what the unheld area holds beside it), so a slice needs nothing extra sent.

Because the next area is already held, crossing a border or a warp needs no waiting and the screen never goes dark: only a new day comes up out of the dark.

## Rides between areas

A ferry or caravan ride is a plain warp to a place beside another stop's post, so the usual streaming applies: the rider's destination area is loaded through `IAreas.Loaded` before they arrive, and a single-area far map is made at the first ride. Whoever rides with them is another connected player waiting at the same stop. A storm or the part of the day closes the service, never a walk.

## What a player does not hold

The client never assumes an area beyond those it holds exists. What a screen needs from places that may not be held is kept in the shared facts instead: `WorldFacts.Stones` lists where every waystone stands and in which area (the host refreshes it each second), so the waystone list names stones in areas the player does not hold, and `GameState.Waystones` merges the two. The host checks the journey itself against the real maps.
