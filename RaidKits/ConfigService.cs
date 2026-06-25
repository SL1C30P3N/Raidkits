using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Utils;

namespace RaidKits
{
    [Injectable(InjectionType.Singleton)]
    public class ConfigService
    {
        public RaidKitsConfig Config { get; }

        public ConfigService(ModHelper modHelper, ISptLogger<ConfigService> logger)
        {
            var folder = modHelper.GetAbsolutePathToModFolder(typeof(ConfigService).Assembly);
            try
            {
                Config = modHelper.GetJsonDataFromFile<RaidKitsConfig>(folder, "config.json") ?? new RaidKitsConfig();
            }
            catch (Exception ex)
            {
                logger.Warning($"RaidKits: could not read config.json, using defaults ({ex.Message}).");
                Config = new RaidKitsConfig();
            }
        }
    }
}
