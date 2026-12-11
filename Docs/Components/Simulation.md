# Simulation

`Simulation`, `SimContext` and the rule classes in `Source/Simulation/` (`Actions`, `Combat`, `Fishing`, `Economy`, `Social`, `Settlement`, `DayCycle`, `VillagerLife`, `DirectorActions`). Together they are the only code that changes a game.

## Stepping

A step with no connected players does nothing. When a building grows, anything players had placed where it now stands, or inside a room being rebuilt, moves to free ground, and whoever is inside a villager's house steps outside. While every connected player has a menu or a talk open, the clock, villagers and enemies hold still; pickups and activities already under way go on. One in-game minute is 0.7 seconds, minutes run from 360 (6:00) to 1560 (2:00), and the day ends at 1560 or once all players are asleep or downed with at least one asleep.

Walking is held state: a `Move` command sets a heading that applies every step until replaced. Moving cancels sleeping and casting.

## Changes are recorded, not detected

Rules call `SimContext.Touch` for a tile or a whole map, and add events for anything players should hear or see. The host sends what was marked. A change that is not marked stays invisible to joined players.

## Turning the day

`DayCycle.Advance` runs in an order that matters: crops grow from yesterday's watering (and die if tomorrow's season does not suit them) before the date moves; then the weather, then watering by rain, sprinklers and spouses; then new wild growth, arrivals, home upgrades, villagers sent home, players woken at home, enemies and drops cleared, mine floors discarded and villagers' schedules planned.

## Arrivals

`Settlement.IsEligible` holds each villager's condition, read from running totals (`WorldFacts.Totals`), projects, cleared obstacles and who already lives there. `CheckArrivals` notes at a day's start who has become eligible and moves in the first one noted on an earlier day, never two in a day. `Welcome` is also open to the director, which needs only eligibility.

Conditions never become false again, so an eligible villager is never lost.

## Growth

The settlement's tier (camp, hamlet, village, town) only rises. Each new tier places its decorations on free tiles. A villager lives in a tent for two days, then has a home one step below the tier; raising it discards their interior map, which is made again on the next visit.

Raising a building clears growth and soil under it and in a margin beside and below it. Placed things are removed only from under the footprint, and drop as items.

## Interiors and mine floors

Maps for homes and mine floors are made when first entered (`Actions.Map`). Rebuilding the players' home after an upgrade carries placed objects over, and the contents of the starting chest to the new chest's place. A mine floor is generated from the world seed, the day and the floor, and lasts until the day ends.

## Combat

Enemy health grows by half for each additional connected player, fixed when the enemy appears. Enemies on a map with no players are frozen. Bats and wisps ignore terrain.

## Friendship

Points are per player and villager, 250 to a heart, up to 2500. Talk replies carry a ticket; a reply for an older ticket, or for a talk that has ended, is dropped. Only the second to fourth exchange of a talk applies the reply's change in regard.

## Shared costs

Projects and obstacles take materials from every connected player's pack, the one asking first, and gold from the shared money. Nothing is taken unless everything can be paid.
