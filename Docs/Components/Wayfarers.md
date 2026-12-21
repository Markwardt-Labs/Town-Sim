# Wayfarers, episodes, puzzles and challenge areas

Four host-only services lay things out in the open areas each morning, all driven by `Happenings` (`NewDay`, `Hour`, `Fixture`) so that the game works with no AI. Each lays map fixtures through `ILanding` and marks the map with `Touch`; only the fixture, the world totals and lore pages travel to clients.

## Wayfarers

`Encounters` lays at most one fixture (`encounter_<kind>`, text the encounter id) in each reachable area. `NewDay` sweeps yesterday's and, from day 2, gives each area a 55% chance of a new one; `Hour` also drops unsuited ones at each part of the day and may lay one in an empty area. A choice is drawn from the area's pool by season, weather, hour window and `Needs` (cleared obstacles, day, lore, totals), weighted, skipping the two most recent in that area and any within `Rest` days.

Using the fixture opens a `Conversation` with `Encounter` set (not `Staged`, which the cinema would clear) whose choices are the option labels with their cost, plus "Walk on". `Answer` validates the text against the live option, checks the fixture is still there, charges (a wrong riddle answer is `Spare`, free), applies outcomes from a small grammar (`item`, `gold`, `lose`, `lore`, `heal`, `hurt`, `feed`, `points`, `skill`, `letter`, `count`, `fight`), then sets `Closing`, records `Happened["enc_<id>"]` and writes the lore page of the same name. The fixture is removed unless the option says it stays.

The director's `start_happening` also lists and sends wayfarers (`Offers`, `Bring`), bounded by `WorldFacts.EncountersToday`.

## Multi-day events

`Episodes` holds at most one running event in `WorldFacts.Episode` and `EpisodeStage`. Each morning it either advances the running one (spawns, beasts, a letter, a resident's line and money of the next stage, then the announcement) or, with an 18% chance from day 3, begins one that fits the season and weather and whose areas are open. The last stage ends it, writes `ep_<id>` and bumps `episodes`.

## Puzzles

`Puzzles` lays a sequence (braziers lit in order) or a dials puzzle (each dial faces a direction, stored in `MapObject.Look`) as fixtures whose text is `<puzzle>|<index>`, next to a stele whose carving is the clue. A wrong brazier relights nothing and costs eight health; a solved puzzle ages every piece so it can no longer be used, pays money, an item and chests, and writes `puzzle_<id>`. Wild-area puzzles are laid by `NewDay`; dungeon ones by the floor room that names them (`FloorEventInfo.Puzzle`).

## Challenge areas

`Challenges` lays one entrance fixture per `ChallengeInfo` (`Age` 0 shut, 1 open) in its area once that area has no uncleared obstacle. A way in is an `ObstacleWay` met (held tool grade, friend out with the farmer, favor done) and paid for through `ISettlement.Pay`; opening sends champion guardians out and each morning sends them again if none stands. With none left alive, using the entrance pays out, lays chests and writes `chal_<id>`.

## Other ways past an obstacle

`ObstacleInfo.Ways` is filled from `Catalog.ObstacleWays`. `Settlement.Clear` tries the helper's route first; where the helper has not come, the favor is not done or the cost cannot be met, the first way whose condition holds and whose cost is paid clears the obstacle in the same way, announced with the way's text.
