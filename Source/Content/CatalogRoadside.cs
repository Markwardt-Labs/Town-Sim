namespace Markwardt.TownSim;

/// <summary>Small finds and meetings on the way: a dropped pack, a bait tin, a torn map, a flush of wild greens and a tinker's spilled tray.</summary>
internal sealed partial class Catalog
{
    private List<HappeningInfo> RoadsideHappenings()
        =>
        [
            new() { Id = "dropped_pack", Area = "forest", Text = "A traveler's pack lies split open on the forest path, its owner nowhere to be seen.", Weight = 2, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["map_fragment", "traveler_flask"], Count = 2 }], Clustered = true },
            new() { Id = "bait_tin", Area = "river", Text = "Someone left a bait tin on the river bank, still wriggling.", Weight = 2, From = 360, To = 900, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["river_shrimp", "glow_grub"], Count = 4 }], Clustered = true },
            new() { Id = "torn_chart", Area = "coast", Text = "The tide has left a torn chart on the shingle.", Weight = 1, Rest = 20, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["map_fragment"], Count = 1 }] },
            new() { Id = "ramp_flush", Area = "forest", Text = "Wild garlic has come up in a green carpet under the forest trees.", Seasons = [Season.Spring], Weathers = [Weather.Rain], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["wild_garlic", "ramps"], Count = 7 }], Clustered = true },
            new() { Id = "chestnut_fall", Area = "forest", Text = "A gale in the night has brought the chestnuts down in heaps.", Seasons = [Season.Fall], Weathers = [Weather.Storm, Weather.Rain], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["sweet_chestnut"], Count = 8 }], Clustered = true },
            new() { Id = "sloe_hedge", Area = "ruins", Text = "The old walls of the ruins are hung with sloes this morning.", Seasons = [Season.Fall], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["sloe"], Count = 6 }], Clustered = true },
            new() { Id = "tinkers_tray", Area = "settlement", Text = "A tinker's tray has been left on the farm wall, with a note that reads: pay it forward.", Weight = 1, Rest = 25, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["spinner", "curd_bait", "spawn_bait"], Count = 3 }] },
            new() { Id = "marsh_greens", Area = "marsh", Text = "Bulrush shoots stand thick and tender in the shallows.", Seasons = [Season.Spring], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["bulrush_shoot", "glasswort"], Count = 6 }], Clustered = true },
            new() { Id = "dune_caravan_dates", Area = "dunes", Text = "A caravan passed in the night and a basket of dates fell from a saddlebag.", Seasons = [Season.Fall, Season.Winter], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["dune_dates"], Count = 5 }], Clustered = true },
            new() { Id = "thyme_bank", Area = "highlands", Text = "A sunny bank above the tree line is purple with thyme.", Seasons = [Season.Summer], Weathers = [Weather.Sunny], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["alpine_thyme"], Count = 5 }], Clustered = true },
            new() { Id = "ice_moss_seam", Area = "frostpeak", Text = "A crack in the ice shows a seam of pale moss.", Seasons = [Season.Winter], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["ice_moss"], Count = 5 }], Clustered = true },
            new() { Id = "grape_wrack", Area = "isle", Text = "A swell has strewn the beach with sea grapes.", Seasons = [Season.Summer, Season.Fall], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["sea_grape"], Count = 6 }], Clustered = true },
            new() { Id = "wrack_line", Area = "coast", Text = "The surf has thrown up a long rope of bladderwrack.", Seasons = [Season.Spring, Season.Winter], Weathers = [Weather.Storm, Weather.Rain], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["bladderwrack"], Count = 6 }], Clustered = true },
            new() { Id = "headland_beet", Area = "headland", Text = "Sea beet has crept over the headland rocks after the rain.", Seasons = [Season.Spring, Season.Summer], Weathers = [Weather.Rain], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["sea_beet"], Count = 5 }], Clustered = true },
            new() { Id = "hollow_moss", Area = "hollow", Text = "Steam has coaxed a thick green moss onto the warm stones.", Spawns = [new() { Kind = ObjectKind.Forage, Items = ["hot_spring_moss"], Count = 5 }], Clustered = true },
            new() { Id = "pilgrims_cairn", Area = "highlands", Text = "A pilgrim's cairn has toppled, scattering badges and trail markers.", Weight = 1, Rest = 25, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["pilgrim_badge", "trail_marker"], Count = 2 }] },
            new() { Id = "washed_ashore_relic", Area = "isle", Text = "Something old has washed up in the shallows, green with weed.", Weight = 1, Rest = 25, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["hook_bone", "whale_charm", "sea_lantern", "tide_tablet"], Count = 1 }] },
            new() { Id = "chanterelle_ring", Area = "forest", Text = "A ring of golden chanterelles stands in a sunlit gap among the trees.", Seasons = [Season.Summer, Season.Fall], Weathers = [Weather.Rain], Voice = new() { Villager = "juniper", Text = "Chanterelles in a ring? Bring me a few and I will make you toast." }, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["chanterelle", "morel"], Count = 5 }], Clustered = true },
            new() { Id = "fiddlehead_bank", Area = "river", Text = "Fiddleheads are unfurling along the river bank in their hundreds.", Seasons = [Season.Spring], Spawns = [new() { Kind = ObjectKind.Forage, Items = ["fiddlehead", "sorrel"], Count = 6 }], Clustered = true },
        ];
}
