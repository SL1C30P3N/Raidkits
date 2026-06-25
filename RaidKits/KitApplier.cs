using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Profile;

namespace RaidKits
{
    public readonly record struct KitApplyResult(int KitsRenamed, int RoundsUpgraded);

    public static class KitApplier
    {
        public static KitApplyResult Apply(List<DefaultEquipmentPreset> presets, RaidKitsConfig config)
        {
            var byId = new Dictionary<string, Kit>(KitCatalog.Kits.Count);
            foreach (var kit in KitCatalog.Kits)
            {
                byId[kit.PresetId] = kit;
            }

            var renamed = 0;
            var rounds = 0;

            foreach (var preset in presets)
            {
                if (!byId.TryGetValue(preset.Id.ToString(), out var kit))
                {
                    continue;
                }

                if (config.RenameKits)
                {
                    preset.Name = kit.Name;
                    renamed++;
                }

                if (config.UpgradeAmmo)
                {
                    rounds += UpgradeAmmo(preset, kit);
                }
            }

            return new KitApplyResult(renamed, rounds);
        }

        private static int UpgradeAmmo(DefaultEquipmentPreset preset, Kit kit)
        {
            if (preset.Items is null)
            {
                return 0;
            }

            var newAmmo = new MongoId(kit.NewAmmo);
            var swapped = 0;

            foreach (var item in preset.Items)
            {
                if (LoadedRound(item.SlotId) || item.Template.ToString() == kit.OldAmmo)
                {
                    item.Template = newAmmo;
                    swapped++;
                }
            }

            return swapped;
        }

        private static bool LoadedRound(string? slotId)
        {
            return slotId is not null
                && (slotId == "cartridges" || slotId.StartsWith("patron_in_weapon"));
        }
    }
}
