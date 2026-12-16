# API

The game publishes no library. This document covers the surfaces its parts and its players' tools meet it through: how it is launched, how a screen plays a game, and how the AI acts on one.

## Shape

`Main` is the main scene. It shows the title screen, or starts a game straight from the command line, and runs one `GameScreen` over one `IGameSession`.

`IGameLauncher` makes the session: `Host` for a new or saved campaign, `Join` for a friend's. Both return either a session or a message fit to show the player. The two kinds of session look the same to the screen, which is the central asymmetry of the design: the host's session runs an `ISimulation` and an `IStoryDirector`, and a joined player's session only holds a mirror of the `GameState` that the host keeps current.

`GameServices`, an autoload, is the composition root. Services follow the `IThing`/`Thing` convention and are registered by `Markwardt.GodotServices`; the data folder, the AI prompter and the art assets are registered by hand. In a Debug build, `--run-tests` runs the test suite in place of the game.

## Launch options

Read from the user arguments, those after `--`:

- `--new`, `--continue=SAVE`, `--join=ADDRESS` start a game without the title screen.
- `--name=NAME` picks the character to play; `--ai=off|claude|codex|local` and `--closed` override the saved settings for that run.

## Flow

Until a joined game has arrived, a session whose `NeedsCharacter` is set has the screen show the creator, which answers with `IGameSession.Introduce`. Each frame after that, the screen drives its session:

1. Input becomes a `PlayerCommand` given to `IGameSession.Send`. The host applies it at once; a joined player's session sends it to the host.
2. `IGameSession.Update` advances the session and returns the `SimEvent`s meant for this player: sounds, effects, messages, which menu to open, a fish biting, a new day.
3. The screen draws `State`, redrawing a map only when `MapRevision` has grown, and handles the events.
4. A `Failure` ends the game and returns to the title screen with that message. Disposing the session leaves the game, and saves it when this machine hosts; a save that fails there is reported by `Trouble`, which the title screen shows.

## Commands

A `PlayerCommand` is a `CommandKind` with a few general fields (position or direction, two numbers, a text, a target) whose meaning depends on the kind. They cover walking, riding, gestures, changing appearance, wearing a ring, hat, tackle or boots, using and interacting with a tile, the inventory and chests, crafting, trading, upgrading, setting gems, building, buying animals, adopting pets, giving to the collection, making offerings, choosing perks, running errands, talking, asking a villager along or sending them home, asking the astronomer about the sky, playing a song, reporting a catch, requests, bounties and the settlement order, mail, writing on a signpost, filling a cauldron, chat and whether a menu is open.

Commands are requests, not changes. The simulation ignores one that its rules do not allow, and tells the player why with an event where that helps.

## Simulation

`ISimulation.IFactory` makes a new world from a seed and runs a world from its state. The host calls `Join` (with a name and a machine's secret) or `Own` and `Resume` (to take up the character a machine already has) and `Leave` for characters, `Apply` for commands and `Step` for time. Afterwards, `Context` holds what happened since last asked (events, talks awaiting an answer, changed tiles and maps), and `DayEnded` says that the day turned over.

## Director tools

The AI changes a game only through these tools. Each answers in words, saying what was done or why not.

| Tool | Effect and limits |
| --- | --- |
| `get_world` | Describes the settlement, players, residents, the current first step, who has been recruited and who is going hungry, and recent events. |
| `set_schedule` | Where a resident spends the parts of the day: up to two named places for each of the morning, afternoon and evening, and a part left out keeps its plan. A festival's evening cannot be planned over. |
| `say` | A speech bubble of up to 70 characters. |
| `send_letter` | Up to 3 a day, with an optional gift worth at most 160g, never a treasure map, a prize or a rare dye whose flower the settlement has not bred. |
| `post_request` | The board holds 4 notices, one per resident, bounties included, and requests take at most 3 of them so a place is always left for a bounty; the reward and the most that can be asked follow from the item's price, and the reward never exceeds what a shop charges for the goods; hybrids, legendary fish, prizes and unbred rare dyes cannot be asked for. |
| `post_bounty` | Up to 8 of one kind of monster the players can reach, never the golem or those of the deep mine; the reward follows from its health. |
| `start_encounter` | `monsters`, `treasure`, `forage` or `meteor` on an outdoor map, up to 3 a day; areas behind an obstacle only once it is cleared, and monsters reach the settlement only in the evening, and not on a festival day. |
| `start_festival` | At most once every 14 days, never on a calendar festival day, before the evening, with at least two residents. Everyone playing is refreshed with 60 energy as they gather. |
| `set_forecast` | Tomorrow's weather, within what the season allows. |
| `welcome_villager` | Moves in a villager the players have already recruited at the message board, ahead of the next morning. |
| `announce` | News for all players, kept in the event log, up to 4 a day. |
| `remember` | A note in the event log, up to 4 a day. |

Talking is separate: the AI is asked for a `DialogueReply` (a line, up to three choices, a change in regard, a mood and a memory), which the rules clip and bound before applying.

## Saves

A save is the `GameState` as JSON in `user://saves/<name>.json`. A file that cannot be parsed, does not hold together as a game (a null where something belongs, a map or pack of the wrong size) or names an item or villager there is no such thing as is reported as unreadable and left as it is; the save before the latest is kept beside it as `<name>.json.bak`, which stands in when the latest cannot be read. Settings are in `user://settings.json`, with the machine's secret, which is made on first run. Saves and settings are written to a temporary file, flushed to disk and moved into place; settings that cannot be written are only logged as a warning, a setting edited to null reads as left out (and an AI provider that is none as off), and a settings file that cannot be parsed is renamed to `settings.json.damaged`, not overwritten.
