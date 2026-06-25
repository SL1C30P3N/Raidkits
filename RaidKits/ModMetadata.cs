using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace RaidKits
{
    public sealed record ModMetadata : AbstractModMetadata
    {
        public override string ModGuid { get; init; } = "com.thablackunicorn.raidkits";
        public override string Name { get; init; } = "RaidKits";
        public override string Author { get; init; } = "thablackunicorn";
        public override List<string>? Contributors { get; init; }
        public override Version Version { get; init; } = new(1, 0, 0);
        public override Range SptVersion { get; init; } = new("~4.0");
        public override List<string>? Incompatibilities { get; init; }
        public override Dictionary<string, Range>? ModDependencies { get; init; }
        public override string? Url { get; init; } = "https://github.com/thablackunicorn/RaidKits";
        public override bool? IsBundleMod { get; init; } = false;
        public override string License { get; init; } = "MIT";
    }
}
