# Networking

`HostSession`, `ClientSession`, `ITransport`/`EnetTransport`, `IWire`, `NetMessage` and `Snapshot` in `Source/Net/`, which keep joined players' copies of the game current.

## Joining

A client greets with `HostSession.Version` and its machine's secret (`Settings.Key`). The host refuses another version, and anyone it refuses is told why and then disconnected, so as not to hold one of the places. Otherwise it looks for a character claimed with that secret (`ISimulation.Own`), joins it and replies with its identifier and the whole `GameState`; with none, it answers `Stranger`, the client shows the creator, and greets again with the name and look made there. A greeting that carries a name from the start (the `--name` option) joins the character of that name instead. If the character wanted is still being played by another connection, one that dropped and has not timed out yet, that peer is rejected and removed first, so the machine gets its character back. A client that has no state after 15 seconds of waiting on the host gives up; time spent in the creator does not count.

The identifier is the lower-cased name, cut to 16 characters. A saved character is handed over if it is not being played and was claimed with the same secret, or never claimed (the first to join with its name then claims it). Otherwise the joiner gets the name with a number. The look matters only to a character the save does not know yet: it is made with that look, or with a pleasant random one when none was sent, and a character already in the game keeps the look it has.

The host takes up its own character the same way when it continues a campaign, preferring the one it last played (`WorldFacts.Host`), or in a save from before characters were claimed the first unclaimed one. `IGameLauncher.Knows` says whether there is one, so that the creator can be shown first for a campaign copied from elsewhere. The character stores only a hash of the secret, because the whole state, players included, goes to everyone. The secret itself crosses the network unencrypted, and there is no other authentication.

## What the host sends

| Message | When | Delivery |
| --- | --- | --- |
| The minute and world facts | First of all, when the day or its part changes | Reliable |
| Whole maps | Marked as changed as a whole | Reliable |
| Changed tiles, each with its ground, object and soil | Marked, and the map was not sent whole | Reliable |
| World facts, players, villagers | Every 0.1s, or at once when a player changes map or with an event other than a sound or effect, and only those that differ from what was last sent | Reliable |
| A thrown-away map's name | A map marked as changed no longer exists (a neighbor's room outgrown), after the players who were moved out of it | Reliable |
| Events | Each step, to the players they concern | Reliable |
| Snapshot of positions, activity, drawn gestures and swings, riding, health, energy, a runner's clock, the trap clock, the minute standing for the part of the day, enemies, fishing spots, gold glints, farm animals, hutch slimes, pets, insects, arrows, what monsters spit, lit bombs, drops, the arena bout and the supper service | Every 0.05s | Unreliable, ordered |

State is sent before events, so an event that opens a menu finds its data in place. `EnetTransport` puts both kinds of delivery on one ENet channel, where ENet keeps them in the order sent: a snapshot never overtakes the map it moves someone to. The new hour leads so that a client never draws what a night cleared away as though it were breaking now.

"Differs" is decided by a fingerprint: the JSON of the object (`IGameJson.Fingerprint`), which for a player being played or a villager who has arrived leaves out positions, timers, gestures, swings and a runner's clock, as snapshots carry those; a whole player still carries them, so that resending one does not wipe what is being drawn. Without that, anyone walking would resend their whole inventory ten times a second. The fingerprints last sent are forgotten whenever someone joins: the game they were handed may differ from them, and a change back would otherwise never reach them.

## Prediction

A client moves its own character at once with the same `IMovement` the host uses. A snapshot pulls it gently toward the host's position while walking and more firmly once still. A difference of 1.3 tiles or more (more for fast walkers and riders, by the distance covered in 0.35s), another map, or any activity other than standing free takes the host's position outright.

## Untrusted input

Packets are a flag byte and JSON, deflated from 1000 bytes up. `Unpack` takes a size limit that applies both before and after inflating (16 KiB at the host, 8 MB at a client) and returns nothing for anything unreadable. The host accepts only commands from a joined peer, and the simulation checks them against the sender's own character.

The rules check money, items and ownership, but not where the player stands for shopping (selling and buying animals included), upgrading, building, adopting pets, donating, answering requests, running errands or reading mail: those are limited by the game's own screens only. Chests, tile actions, signposts and shrine offerings are checked for distance. Words written on a signpost are cut to one short line of plain text before anyone is sent them.

## Leaving

A disconnected peer's character leaves the world but stays in the save. A client that loses the host returns to the title screen.
