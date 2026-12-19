namespace Markwardt.TownSim;

/// <summary>The villagers who wait at the far islands' outposts, gathered from the four islands' own files.</summary>
internal sealed partial class Catalog
{
    private List<VillagerInfo> IslanderVillagers()
        =>
        [.. CorsairVillagers(), .. MangroveVillagers(), .. CinderVillagers(), .. GlacierVillagers()];

    private List<RecruitInfo> IslanderRecruits()
        =>
        [.. CorsairRecruits(), .. MangroveRecruits(), .. CinderRecruits(), .. GlacierRecruits()];

    private List<UpgradeInfo> IslanderUpgrades()
        =>
        [.. CorsairUpgrades(), .. MangroveUpgrades(), .. CinderUpgrades(), .. GlacierUpgrades()];

    private List<ErrandInfo> IslanderErrands()
        =>
        [.. CorsairErrands(), .. MangroveErrands(), .. CinderErrands(), .. GlacierErrands()];

    private List<CompanionInfo> IslanderCompanions()
        =>
        [.. CorsairCompanions(), .. MangroveCompanions(), .. CinderCompanions(), .. GlacierCompanions()];

    private List<KeepsakeInfo> IslanderKeepsakes()
        =>
        [.. CorsairKeepsakes(), .. MangroveKeepsakes(), .. CinderKeepsakes(), .. GlacierKeepsakes()];

    private List<ChoreInfo> IslanderChores()
        =>
        [.. CorsairChores(), .. MangroveChores(), .. CinderChores(), .. GlacierChores()];

    private List<KindnessInfo> IslanderKindnesses()
        =>
        [.. CorsairKindnesses(), .. MangroveKindnesses(), .. CinderKindnesses(), .. GlacierKindnesses()];

    private List<ChatInfo> IslanderChats()
        =>
        [.. CorsairChats(), .. MangroveChats(), .. CinderChats(), .. GlacierChats()];

    private List<PlayInfo> IslanderPlays()
        =>
        [.. CorsairPlays(), .. MangrovePlays(), .. CinderPlays(), .. GlacierPlays()];

    private List<TaskInfo> IslanderTasks()
        =>
        [.. CorsairHomeTasks(), .. MangroveTasks(), .. CinderTasks(), .. GlacierTasks()];
}
