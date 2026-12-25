# Networking

`HostSession`, `ClientSession`, `ITransport`/`EnetTransport`, `IWire`, `NetMessage` and `Snapshot` in `Source/Net/`, which keep joined players' copies of the game current.

## Sharing

A game starts for one player: `GameLauncher` makes a `HostSession` with no transport, and the host opens one on demand (`IGameSession.Share` with a port and password, from the pause menu's Multiplayer page or the `--open` option), closes it again with `Unshare`, which turns every joined player away, and sends one away with `Kick`. Nothing about sharing is a setting or saved; each game starts alone. The password travels in the greeting (`NetMessage.Password`) unencrypted, so it only keeps out casual visitors.

## Joining

A client greets with `HostSession.Version`, the password it was given and its machine's secret (`Settings.Key`). The host refuses another version, a wrong password or a full town (`HostSession.Places` joined players; the transport takes twice as many connections so that the extra one can be told), and anyone it refuses is told why and then disconnected, so as not to hold one of the places. Otherwise it looks for a character claimed with that secret (`ISimulation.Own`), joins it and replies with its identifier and the `GameState` with only the maps loaded for the character (`Areas`); with none, it answers `Stranger`, the client shows the creator, and greets again with the name and look made there. A connection that sends nothing readable for 10 seconds is refused the same way. A greeting that carries a name from the start (the `--name` option) joins the character of that name instead. If the character wanted is still being played by another connection, one that dropped and has not timed out yet, that peer is rejected and removed first, so the machine gets its character back. A client that has no state after 15 seconds of waiting on the host gives up; time spent in the creator does not count. A newcomer sent to the creator is refused after 15 minutes.

The identifier is the lower-cased name, cut to 16 characters. A saved character is handed over if it is not being played and was claimed with the same secret, or never claimed (the first to join with its name then claims it). Otherwise the joiner gets the name with a number. A campaign holds 64 characters, so that joining under name after name cannot swell the save and the state every joiner is sent; a greeting that would make one more is refused. The look is the three attires with the helmet mode (`Attires`, one code), and matters only to a character the save does not know yet: it is made with that look, or with a pleasant random one when none was sent, and a character already in the game keeps the look it has.

The host takes up its own character the same way when it continues a campaign, preferring the one it last played (`WorldFacts.Host`), and failing that takes the first unclaimed one. `IGameLauncher.Knows` says whether there is one, so that the creator can be shown first for a campaign copied from elsewhere. The character stores only a hash of the secret, because the whole state, players included, goes to everyone. The secret itself crosses the network unencrypted, and there is no other authentication.

## What the host sends

| Message | When | Delivery |
| --- | --- | --- |
| The minute and world facts | First of all, when the day or its part changes | Reliable |
| Slices of maps (the whole of a one-area map) | Marked as changed as a whole, to players holding the areas, with only the areas they hold; and an area newly loaded for a player, before anything moves them there | Reliable |
| Changed tiles, each with its ground, object and soil | Marked, and the map was not sent whole, to players holding the area the tile is in | Reliable |
| World facts, players, villagers | Every 0.1s, or at once when a player changes map or with an event other than a sound or effect, and only those that differ from what was last sent | Reliable |
| A thrown-away area's name | A map marked as changed no longer exists (a neighbor's room outgrown), or an area is no longer loaded for the player, after the players who were moved out of it | Reliable |
| Events | Each step, to the players they concern | Reliable |
| Snapshot of positions, activity, drawn gestures and swings, riding, health, fullness, a runner's clock, the trap clock, the minute of the day (`Tell` sets it and the part of the day it falls in on the joined player), enemies, fishing spots (shoals), gold glints, farm animals, hutch slimes, pets, insects, birds at feeders, weather balloons, arrows, what monsters spit, boss hazard zones, lit bombs, drops, table game matches, hide and seek, the arena bout and the supper service | Every 0.05s, each player's of what is on the maps they hold (farm animals, slimes and pets always whole) | Unreliable, ordered |

State is sent before events, so an event that opens a menu finds its data in place. `EnetTransport` puts both kinds of delivery on one ENet channel, where ENet keeps them in the order sent: a snapshot never overtakes the map it moves someone to. The new hour leads so that a client never draws what a night cleared away as though it were breaking now.

"Differs" is decided by a fingerprint: the JSON of the object (`IGameJson.Fingerprint`, compared by `IGameJson.Changed`), which for a player being played or a villager who has arrived leaves out positions, timers, gestures, swings and a runner's clock, as snapshots carry those; a whole player still carries them, so that resending one does not wipe what is being drawn. Without that, anyone walking would resend their whole inventory ten times a second. The fingerprints last sent are forgotten whenever someone joins: the game they were handed may differ from them, and a change back would otherwise never reach them.

## Prediction

A client moves its own character at once with the same `IMovement` the host uses. A snapshot pulls it gently toward the host's position while walking and more firmly once still. A difference of 1.3 tiles or more (more for fast walkers and riders, by the distance covered in 0.35s), a leap of more than 1.2 tiles between two of the host's snapshots (a lunge or a roll), another map, or any activity other than standing free takes the host's position outright. A farmer a staged scene walks is shown walking.

## Untrusted input

Packets are a flag byte and JSON, deflated from 1000 bytes up. `Unpack` takes a size limit that applies both before and after inflating (16 KiB at the host, 8 MB at a client) and returns nothing for anything unreadable, which includes a null where the game has no use for one, in a member or in a collection. The host accepts only commands from a joined peer, and the simulation checks them against the sender's own character. A client also leaves a host that sends what does not fit the game held (a copy without its own map, a map without a tile for every cell, a tile outside its map, a pack or game board of the wrong size), before any of it is taken in. What one player can make the others see or hear (chat, moving on, mounting, putting something on) is rationed: a few may follow close on one another, then one a second.

The rules check money, items and ownership. Shopping (selling and buying animals included), upgrading, adopting pets, donating, feeding neighbors (at their supply box), giving what a favor needs (at the board), running errands, reading mail and starting or paying for construction are heeded only from a player the host showed that screen to. Chests, tile actions, signposts and shrine offerings are checked for distance. Words written on a signpost are cut to one short line of plain text before anyone is sent them.

## Reconnecting

A character is kept in the save when its player leaves, role, project credit and all, so a client that greets again with the same machine secret or name gets the same character back with both. A player who joins during a fight is set down where they were, or at home if that map is gone, and cannot be hurt for a few seconds if a beast is close. The host's day turn only counts players who are connected.

## Leaving

A disconnected peer's character leaves the world but stays in the save, set down on open ground if it was flying, with its shield lowered, its charge dropped and its place in a ride's queue given up. The transport hands over disconnections after the packets of the same poll, so that a greeting read late cannot bring back someone already gone. A client that loses the host returns to the title screen.
