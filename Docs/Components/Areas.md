# Areas

`Areas` in `Source/Simulation/`, with the streaming in `HostSession` and `ClientSession`: how the maps of the world connect, and which of them a player holds.

## Connections

A map is an area, and areas connect wherever a player can pass from one to another: by a warp (a way out of a map, in either direction, so both maps are next to each other whichever holds the warp), by a door (a building's inside, found from the building's identifier, and so next to the map the building stands on), by a stair (a dungeon floor is next to the floors above and below it) and by the airship's lift (the settlement and Skyholm). `IAreas.Neighbors` answers from the maps that exist, so a floor, a room or a sky isle nobody has entered yet is not there to be next to anything; they are made when first entered, as before. Connections are always mutual, which `AreasTests` checks over a whole world.

An area is loaded for a player when they are on it or it is next to one they are on (`IAreas.Loaded`), and unloaded otherwise. Waystones and similar jumps are not connections: the destination is loaded the moment the player is moved there.

## Streaming

The host keeps every map, because the day turn, saves and rules such as crops and machines work on all of them, but a joined player's copy of the game holds only the maps loaded for them, and is told only about those:

- Joining sends the game with only those maps.
- Each step the host works out what is loaded for each player and sends whole any map newly loaded, before the message that moves the player there, so the map they arrive on is always held. A map no longer loaded is let go with the existing `Gone` message, after the player messages, so that nobody is still thought to stand on it.
- Changed maps and tiles go only to those holding the map, and the snapshot of what moves (enemies, drops, insects, birds, balloons, arrows, spit, bombs, shoals and glints) lists only what is on the maps each receiver holds. Players, villagers, farm animals, hutch slimes and pets are always sent, since they are few and the menus list the whole roster wherever the player stands; the world view draws only those on the shown map.
- A map that comes back is sent whole, as it now stands, so a change made while it was away needs no replaying.

Because the next map is already held, travel needs no waiting and the screen never goes dark between maps: only a new day comes up out of the dark.

## What a player does not hold

The client never assumes a map beyond its own exists. What a screen needs from maps that may not be held is kept in the shared facts instead: `WorldFacts.Stones` lists where every waystone stands (the host refreshes it each second), so the waystone list names stones on maps the player does not hold, and `GameState.Waystones` merges the two. The host checks the journey itself against the real maps.
