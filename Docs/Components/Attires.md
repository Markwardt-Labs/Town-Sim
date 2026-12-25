# Attires

A character, a player or a villager, owns three attires: **Warm**, **Cold** and **Combat**. Which one is worn is decided by the host from the weather and from fighting, never by a client's say-so, except that the player, once they have been in a fight, may put the combat attire on and off out of one.

## Data

`Attires` holds three complete `Appearance` values (what is worn right now is always a single flat `Appearance`, the painter and the art cache never see an `Attires`) and a `HelmetMode`. An attire changes only the outfit (with its options and three colors), the hairstyle (with its options and the color of what is worn in it) and, for Combat, the helmet. Body, skin, eyes, hair color, facial hair and the child flag are shared: `Attires.With` and `Refit` copy them to all three, so a change to a shared trait can never leave the attires disagreeing. `Attires.Code` joins the three appearance codes and the mode with `|`; `Attires.Parse` refuses anything that is not four parts and repairs every index, so a code from the network always paints. The same code is the save and wire format (`AttiresConverter`), carried by `PlayerState.Attires`, the join message (`NetMessage.Look`) and `Customize`.

`PlayerState` keeps `Worn` (the kind on the body now, set by the host and synced), `Armed` (the player's own choice of the combat attire) and `FightSeconds` (see Combat). `PlayerState.Appearance` is computed from them and is what every drawing reads, so the HUD, portraits, the map, dialogue, the board and cinematics all show the attire being worn.

## Concepts

Every outfit, helmet and every option of their axes carries `AttireConcepts` (Warm, Cold, Combat, any combination); hairstyles and their options are never restricted, so every attire offers all of them. `AttireTags` assigns the outfits' from the name, in one place, over the wardrobe tables: an option is tagged for every outfit by `Axis:Option`, and for one outfit alone by `Outfit/Axis:Option` where that outfit is nothing without it (the lab coat's coat in the warm attire, the berserker's bare arms and the martial artist's bare feet in the combat attire). The first option of every axis of an outfit is offered in at least one attire the outfit suits (`AttireTests`). Of the leg options, pencil skirts, flared and striped trousers, heels and leg warmers fit warm and cold; tiered and wrap skirts, harem trousers, wooden sandals and fishnets warm only; fur boots cold and combat; wraps warm and combat; breeches, work boots and socks every attire. Of the options above the belt, a short jacket and epaulettes fit every attire; a fur mantle cold and combat; scales combat only; a tool belt and bracers warm and combat; a chain belt warm and cold; puffed sleeves warm only. An attire offers only what carries its concept: the pickers hide the rest, `Pick` and `Customize` refuse it, `Parse` repairs it, and Randomize draws from it. A set is offered to an attire only when it has at least one combination that carries the concept (`Suits`). Warm has light clothes, Cold has coats, scarves, gloves and boots, Combat has the armor outfits (chain mail, plate, leather armor, ranger, gambeson, knight, battle robe, berserker, scale armor) and practical clothes; the helmet is Combat only. Defaults when an attire is made without a choice: Warm sundress or farmhand, Cold winter parka, Combat chain mail with the nasal helmet.

## Helmets

`Helmets.All` is a variant set like an outfit: None, cap helm, nasal helm, great helm, kettle hat, crested helm, mail coif and face mask, each with axes for metal, plume or ridge, trim and a style detail (face of the great helm and mask, brim of the kettle hat, crest of the crested helm). `HelmetPainter` draws it in every view and frame of both bodies over everything else, but for the eyes and brows of a face it leaves open, which are painted after it so that its line does not dim them. It replaces the hair, the head accessories and the hat sprite, and an open helmet has a neck guard, so that the head under it is not bare from behind or in profile; a helmet that covers the face (great helm unless its face is raised, face mask) also hides the eyes and beard. Plumes take the hair accent color. The painter keeps the helmet within the head's silhouette plus a short crest, so the head never grows by more than two columns behind and the guard tests (`HelmetTests`) enforce that no hair pixel shows outside a helmet.

`HelmetMode` is a per-character setting of the Combat tab: **Auto** wears the helmet only while a fight is on and takes it off when the fight ends, **Always** wears it whenever the combat attire is worn. The helmet is part of the worn look only when `PlayerState.HelmetOn` (Combat worn, and Always or fighting).

## Which attire is worn

Combat on the host (`Simulation.Dress`, every step, also while paused so it settles): a player is **fighting** while an awake enemy (not dozing, health above zero) on their map is within 7 tiles, or after a loss of health with any enemy within 14 tiles; `FightSeconds` is then held at 6 and counts down only while the game runs, so the attire does not flicker between blows. `PlayerState.Fighting` and `Worn` are in the player's synced state, so every client sees them.

`Worn` is Combat when the player is fighting or has chosen it (`Armed`), otherwise Warm or Cold by the climate. The `Arm` command does nothing before the player's first fight; after it, it toggles `Armed` and is refused with the words "Not in a fight." while fighting, so combat attire is locked on in a fight and the player's choice is untouched and returns afterward. The input action `combat_attire` (default R) sends it.

Climate (`AttireClimate.IsCold`), deterministic from the map, the area, the season and the weather:

| Place | Attire |
|---|---|
| Winter, anywhere below | Cold |
| Snow falling, anywhere below | Cold |
| Frostpeak, glacier | Cold always |
| Mine floors 30 to 39 | Cold always |
| Other mine floors, barrow, vault, reef | Warm always |
| Dunes, isle, volcano, corsair, mangrove, cinder, skyholm | Warm always |
| Home, tavern room, greenhouse, coop, barn, houses | As the settlement |
| Arena | As the forest |
| Sea cave | As the headland |
| Everywhere else | Warm in spring, summer and autumn without snow |

## Villagers

A villager has the three attires in the catalog: `VillagerInfo.Look` is the warm attire with the shared traits, and `Cold`, `Combat` and `Helmet` (the mode) are the rest. They are written by name, outfit, options, colors, hairstyle and helmet, in `CatalogAttires` (one entry per villager, read when the catalog is made, so a name the wardrobe lacks stops the game from starting) rather than as indexes. Each villager's wardrobe is chosen for their job and character and is one person's: the hairstyle is the same in all three attires, and one color other than the dark ones of boots and trousers is among the outfit's colors in all three. No two villagers share an outfit with the same options and color in any attire, or a hair color with the same hairstyle or one drawn much like it, and together they wear three outfits in four, more than half of the hairstyles and every helmet. `VillagerAttireTests` keeps all of that, and that every attire is made of what its concept offers. `VillagerInfo.WinterHat` and `SummerHat` name the hat of their trade that a villager wears outdoors in snow and in the summer heat. `AttireClimate.Attire(villager)` picks the kind from the same table as a player's, and Combat while the villager is in the arena, has an awake enemy within 7 tiles, or follows a player who is fighting; a villager in combat wears the helmet. It is a pure function of the shared state, so every machine draws the same attire. The painted portraits in the atlas always show the warm attire.

Villager portraits (the board, the menus, the map and the dialogue) show the villager as they are dressed now, from the same worn attire as the figure in the world, painted live and cached by attire. Wanderers at the carts, guests at supper and visitors all have the three attires, and each is drawn in the warm or cold one for the place they stand in. Theirs are written in `CatalogTravellers.TravellerWardrobes`, three lines each in the same form as a villager's, and `VillagerAttireTests` holds them to one hairstyle and one color through the three as well; nobody in the catalog, villager, wanderer or guest, wears an option that another of their choices hides.

## Known attires

A player starts with the Warm attire alone. `Simulation.Dress` sets `PlayerState.ColdKnown` the first time the climate calls for the cold attire and `CombatKnown` the first time the player is in a fight; both are saved and synced. At that moment the attire is dressed by the defaults from Warm as it is then (`Attires.WithDefaults`), which gives it Warm's hairstyle with its options and accent color and the first color of Warm's outfit, and it is the player's to change separately afterward. Until then nothing about it is shown, customized or randomized, and before the first fight there is no combat switch either: `Arm` is ignored, and the HUD and the Controls settings leave it out. `Customize` takes only the attires the player knows (and the helmet mode only with Combat): what is sent for an unknown attire is dropped, and the shared traits are refitted from Warm. A joiner's Cold and Combat are reset to the defaults, whatever the join message carried. The defaults (`AttireDefaults.Default`: a winter parka, and chain mail with a cap helm) take the first color of the warm outfit, unless that is the default outfit's own second or third color, and the warm hairstyle, so that a character is the same person in them. Villagers are not affected and have all three from the start.

## Interface

The character editor's top line chooses between Body, which holds what is shared (body, skin, eyes, hair color, facial hair), and each known attire (an only one is not named), whose tabs under it change that attire alone and list only the outfits and helmets its concept offers; the Helmet tab shows for Combat only: the helmet, its variant axes and the mode. After the first fight the HUD shows an icon of the worn attire and, beside it, the key cap of `combat_attire`. Randomize draws every known attire, each from its own concept, with the hairstyle, what is worn in it and the first color of the warm outfit in all of them unless that part is locked.

Whether choices keep to what suits the body (`PlayerState.AnyBody` off, the default) is an editor and Randomize rule only: `Attires.Matched` changes what does not suit when the body changes or the rule is turned on, while `Refit`, `Customize` and loading accept anything on either body.
