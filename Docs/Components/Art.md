# Art

`Scripts/MakeArt.cs`, `Art`, `GroundLayer`, `WorldView` and `SoundBank`: how the pictures and sounds are made and shown.

## Atlas

The script draws every sprite and packs them into `Assets/Atlas.png`, with `Assets/Atlas.json` mapping each name to its rectangle. It uses no packages and seeded randomness, so unchanged code produces unchanged files. The JSON is listed in the export presets' include filter, without which an exported game would lack it.

## Names are the contract

Code finds a sprite by a name built from identifiers: `item_<item>`, `crop_<crop>_<stage 0-3>`, `char_<villager>`, `portrait_<villager>`, `house_<owner>_<tier>`, `obstacle_<obstacle>` (the bridge uses `bridge_broken`), `animal_<kind>`, `slime_<colour>` and `pet_<kind>` (two frames side by side), `critter_<insect>` (also two), `wild_<animal>` (two, facing left), `item_pet_<kind>`, `char_player<0-7>`, `char_child<0-1>`, `emote_<gesture>`, `hat_<item>` (a frame each facing down, left, right and up, drawn over the character), `tree_<fruit>` for a tree in fruit, `giant_<crop>`. The floors and walls a home can be given are tiles named by their identifiers in the catalog. A placed thing uses its item identifier, with `cauldron_brewing` for a cauldron that has something in it. Project buildings, the shrine, the arrow in flight, the hot spring, the merchant's cart, the horse, bombs and calendar icons have fixed names. New content therefore needs a sprite of the matching name. A missing one shows as the cursor sprite instead of failing.

## Drawing

The ground is drawn as tiles, one pixel art tile being 16 units; seasons tint or replace the grass, and the highlands' thin grass turns to snow in winter, while Frostpeak's snow, ice and trodden tracks are the same all year. Standing things are separate sprites sorted by the position of their feet. Colour is never baked into sprites: woven decorations are drawn cream and tinted by `Modulate` with their dye (the rug as a ground tile in `GroundLayer`, the others under an object key that carries the dye so the node is made again when it changes), and a player's outfit is a grey overlay of just the shirt (`outfit_player<N>`, cut from each look's walk sheet by `MakeArt`) drawn over the body and tinted the same way, so one sheet per look serves every colour. Maps are rebuilt only when the session's map revision, the season, the home's chosen floor or walls (which arrive with the shared facts and leave the revision alone), or the map shown or its width (an enlarged home) changes, while actors, animals, pets, enemies, insects, arrows, bombs and drops are updated every frame. `Wildlife` is the one thing on screen the state knows nothing of: each machine makes its own birds and frogs by chance, since no rule depends on them. Mine floors below the tenth use their own rock tiles. Barrow walls show a face where a room lies below them, and its traps are drawn with the ground, which is redrawn as the clock moves. Festival decorations and the horse waiting at the stable are drawn from the state and are not map objects, so nothing collides with them. Weather and sky events are drawn over the view in screen space (`WeatherOverlay`), only out of doors, while the light itself is tinted in `WorldView`. The map page of the menu draws the current area from the state in flat colors.

## Sound

There are no audio files. Effects are synthesized from a pitch sweep and noise per name, and each music mood (the four seasons, coast, marsh, dunes, isle, frostpeak, volcano, reef, arena, festival, night, mine, barrow) is a looped tune composed from a seed derived from its name. Each song is a short tune of its own.
