namespace Content.JustDecor.Shared.MartialArts.Core;

/// <summary>
/// Martial art forms known to the JustDecor combo helper.
/// </summary>
public enum MartialArtsForms
{
    CorporateJudo,
    CloseQuartersCombat,
    SleepingCarp,
    Capoeira,
    KungFuDragon,
    Ninjutsu,
    HellRip,
    LegendaryCloseQuartersCombat,
}

/// <summary>
/// Types of attacks that can make up a martial arts combo.
/// </summary>
public enum ComboAttackType : byte
{
    Harm,
    HarmLight,
    Disarm,
    Grab,
    Hug,
}
