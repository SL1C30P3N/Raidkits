using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;

namespace RaidKits
{
    [Injectable]
    public class RaidKitsMod : IOnLoad
    {
        private readonly ISptLogger<RaidKitsMod> _logger;
        private readonly DatabaseService _database;
        private readonly ConfigService _config;
        private readonly ModHelper _modHelper;

        public RaidKitsMod(ISptLogger<RaidKitsMod> logger, DatabaseService database, ConfigService config, ModHelper modHelper)
        {
            _logger = logger;
            _database = database;
            _config = config;
            _modHelper = modHelper;
        }

        public Task OnLoad()
        {
            var config = _config.Config;
            if (!config.Enabled)
            {
                _logger.Info("RaidKits is disabled in config, leaving the standard kits untouched.");
                return Task.CompletedTask;
            }

            var presets = _database.GetTemplates().DefaultEquipmentPresets;
            if (presets is null || presets.Count == 0)
            {
                _logger.Warning("RaidKits could not find any default equipment presets to rework.");
                return Task.CompletedTask;
            }

            var result = KitApplier.Apply(presets, config);

            var added = 0;
            if (config.AddExtraKits)
            {
                added = AppendExtraKits(presets);
            }

            _logger.Info($"RaidKits loaded - rebranded {result.KitsRenamed} standard kits, upgraded {result.RoundsUpgraded} loaded rounds, added {added} new kits.");
            return Task.CompletedTask;
        }

        private int AppendExtraKits(List<DefaultEquipmentPreset> presets)
        {
            try
            {
                var folder = _modHelper.GetAbsolutePathToModFolder(typeof(RaidKitsMod).Assembly);
                var extra = _modHelper.GetJsonDataFromFile<List<DefaultEquipmentPreset>>(folder, "extra_kits.json");
                if (extra is null || extra.Count == 0)
                {
                    return 0;
                }

                presets.AddRange(extra);
                return extra.Count;
            }
            catch (Exception ex)
            {
                _logger.Warning($"RaidKits: could not load extra_kits.json ({ex.Message}).");
                return 0;
            }
        }
    }
}
