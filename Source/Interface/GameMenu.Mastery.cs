namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    // How practiced they are with each class of weapon they have swung, and the perks that practice has opened.
    private void Mastery(VBoxContainer page, PlayerState self)
    {
        List<WeaponClassInfo> practiced = [.. services.Catalog.WeaponClasses.Values.Where(kind => self.Mastery.GetValueOrDefault(kind.Id) > 0)];

        if (practiced.Count == 0)
        {
            return;
        }

        Note(page, "Weapons", 8, services.Ui.Heading);

        foreach (WeaponClassInfo kind in practiced)
        {
            int level = self.MasteryOf(kind.Id);
            Note(page, $"{kind.Name} {level}/5, {kind.Special}", 7);

            foreach (MasteryPerk perk in services.Catalog.MasteryPerks.Where(perk => perk.Class == kind.Id && perk.Level <= level))
            {
                Note(page, $"* {perk.Name}", 7, services.Ui.Good);
            }
        }
    }
}
