namespace RaidKits
{
    public readonly record struct Kit(string PresetId, string Name, string OldAmmo, string NewAmmo);

    public static class KitCatalog
    {
        // The 12 Standard-tab presets, renamed and re-loaded with a trader-grade round in the same calibre.
        public static readonly IReadOnlyList<Kit> Kits = new[]
        {
            // MP-43 double barrel, 12ga buckshot -> flechette
            new Kit("6581c1c7d7b74c66dc56234c", "RaidKit: Poacher",  "560d5e524bdc2d25448b4571", "5d6e6911a4b9361bd5780d52"),
            // PP-91 Kedr, 9x18 P gzh -> PBM
            new Kit("6581c1c7d7b74c66dc56234f", "RaidKit: Sentry",   "573719762459775a626ccbc1", "573719df2459775a626ccbc2"),
            // Makarov PM, 9x18 P gzh -> PBM
            new Kit("6581c1c7d7b74c66dc562352", "RaidKit: Hustler",  "573719762459775a626ccbc1", "573719df2459775a626ccbc2"),
            // Mossberg 590A1, 12ga buckshot -> flechette
            new Kit("6581c1c7d7b74c66dc562355", "RaidKit: Breacher", "560d5e524bdc2d25448b4571", "5d6e6911a4b9361bd5780d52"),
            // PPSh-41, 7.62x25 FMJ43 -> Pst gzh
            new Kit("6581c1c7d7b74c66dc562358", "RaidKit: Partizan", "5735ff5c245977640e39ba7e", "573603562459776430731618"),
            // Mosin, 7.62x54R HP -> LPS gzh
            new Kit("6581c1c7d7b74c66dc56235b", "RaidKit: Deadeye",  "64b8f7c241772715af0f9c3d", "5887431f2459777e1612938f"),
            // SIG P226R, 9x19 green tracer -> Pst gzh
            new Kit("6581c1c7d7b74c66dc56235c", "RaidKit: Maverick", "5c3df7d588a4501f290594e5", "56d59d3ad2720bdb418b4577"),
            // AKS-74U, 5.45x39 SP -> BP gs
            new Kit("6581c1c7d7b74c66dc56235f", "RaidKit: Stalker",  "56dff421d2720b5f5a8b4567", "56dfef82d2720bbd668b4567"),
            // PP-19-01 Vityaz, 9x19 PSO gzh -> Pst gzh
            new Kit("6581c1c7d7b74c66dc562362", "RaidKit: Recon",    "58864a4f2459770fcc257101", "56d59d3ad2720bdb418b4577"),
            // HK MP5, 9x19 PSO gzh -> AP 6.3
            new Kit("6581c1c7d7b74c66dc562365", "RaidKit: Operator", "58864a4f2459770fcc257101", "5c925fa22e221601da359b7b"),
            // OP-SKS, 7.62x39 HP -> BP gzh
            new Kit("6581c1c7d7b74c66dc562368", "RaidKit: Ranger",   "59e4d3d286f774176a36250a", "59e0d99486f7744a32234762"),
            // VPO-136 Vepr-KM, 7.62x39 HP -> BP gzh
            new Kit("6581c1c7d7b74c66dc56236b", "RaidKit: Bruiser",  "59e4d3d286f774176a36250a", "59e0d99486f7744a32234762"),
        };
    }
}
