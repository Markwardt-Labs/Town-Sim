[![Release](https://img.shields.io/github/v/release/Markwardt-Labs/Town-Sim?label=Release)](https://github.com/Markwardt-Labs/Town-Sim/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Build](https://github.com/Markwardt-Labs/Town-Sim/actions/workflows/build.yml/badge.svg)](https://github.com/Markwardt-Labs/Town-Sim/actions/workflows/build.yml)

# Town Sim

A fully cooperative farming and village life game in top-down pixel art, built with Godot 4.7.2 and C#. There is no clock to race: each day is a morning, afternoon and evening that pass gently by themselves, can be skipped ahead when everyone agrees, and end only when everyone sleeps. You start with a tent in the valley of Fernhollow, then farm, keep animals and raise their young, jar wild slimes and breed new colors in a hutch, grow fruit, make artisan goods, landscape with paths and hedges, dig clay and throw pots, build snowmen and sandcastles and pelt each other with snow, soak in the hot springs of a bathhouse hollow, fish, set crab pots, net insects, mine, crack geodes, chop, forage, dig, fight with sword, spear, war hammer or bow, cook, furnish and build, getting better at each, choosing perks and setting gems into your tools, with flowers that cross into rarer ones, a mill and baking, golems to gather the harvest and a farm stand where neighbors shop. Villagers with their own trades move in as the settlement meets their conditions, unlocking new things to do, and you can befriend them, hear what they only tell friends, bring one along for the day to help, run their errands, learn songs from a traveling minstrel, brew experimental potions with an alchemist, dye and weave cloth for a tailor, find what they lose, court and marry them, raise children who grow up to help while the camp grows into a town, with two festivals and a fishing cup every season, a summer Lantern Night of floating lanterns, fireworks and kites, messages in bottles, birthdays to remember, a collection of gems and relics to fill, a library of lost books to recover, feeders to watch birds at, hats and boots to wear, great fish to land, orders the whole settlement fills together, a founders' journal to piece together and achievements to earn. The mine has floors unlike the rest, from mushroom grottos to crawling ones to be cleared out. Some days bring rainbows, morning mist, northern lights or falling stars to gather, and an astronomer can tell what is coming. Under the forest lies the Undervault, whose old brass machines can be sketched and built anew as great works, up to an airship that flies to floating islands. Later come fish ponds, aging casks, a greenhouse, horses and steam vehicles (a velocipede, a tractor, a walking strider and a gyrocopter, each paintable, with weather balloons to chase from the air), six kinds of pet, giant crops, a traveling merchant, bombs, rings, a wyrm deep in the mine, the highlands above the forest and the snowbound peak above them, the marsh below the forest, a desert beyond the coast with a caravan stall and the trapped halls of the Sunken Barrow under its sand, a tropical island a mended sailboat away with a sunken reef to dive beneath it and a volcano above it whose lava your watering can quenches into stepping stones, a cliff-top headland where a keeper's lighthouse beacon is lit each dusk to guide the next day's fishing and the ships at sea, tallies of monsters seen off, and an old forest shrine grants lasting boons for offerings. Up to 8 players share one settlement, each a character of their own design, from build and skin to hair and clothes, with gestures to hail one another, race the day's flag course from a starting post, label things with signposts, show off finds on pedestals and win rosettes for them at the weekly Valley Show, cook and serve a supper rush at the tavern, fight wave after wave together in the warden's arena for a pot that is only safe once taken, and an AI agent (Claude Code, Codex or a local model, or none at all) can direct events and speak for the villagers.

## Requirements

- Windows 10 or 11, 64-bit, or Linux, x86-64 (glibc-based distro), with graphics that support OpenGL 3.3. No separate .NET runtime install is needed.
- To play with friends: UDP port 24680 reachable on the host.
- Optional, on the host only, for the AI storyteller: the `claude` or `codex` command line tool signed in, or `opencode` with a model server such as Ollama. The game plays without any of them.

## Installing

Download the `.zip` for your platform from the latest [Release](https://github.com/Markwardt-Labs/Town-Sim/releases/latest) and extract the whole of it. The executable needs the files and folders beside it.

- **Windows** - extract `Markwardt.TownSim-windows.zip` and run `Markwardt.TownSim.exe`.
- **Linux** - extract `Markwardt.TownSim-linux.zip`, mark the program executable if needed (`chmod +x Markwardt.TownSim.x86_64`), and run it.

The AI storyteller is set to Claude until you change it under **Settings** on the title screen. Choose `Off` if you do not want the game to use an AI tool.

## Documentation

| File | Covers |
| --- | --- |
| [Docs/Usage.md](Docs/Usage.md) | Player guide: starting, controls, farm, skills, villagers, companions, hats, errands, obstacles, festivals, courtship, co-op, AI setup |
| [Docs/Api.md](Docs/Api.md) | The game's internal interfaces: launch options, sessions, commands, events, the director's tools |
| [Docs/Architecture.md](Docs/Architecture.md) | Design decisions and their reasons |
| [Docs/Project.md](Docs/Project.md) | Repository tooling: scripts, running from source, publishing, CI |
| [Docs/Components/](Docs/Components) | One file per complex internal component |

## License

[MIT](LICENSE). Released builds include third-party software listed in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
