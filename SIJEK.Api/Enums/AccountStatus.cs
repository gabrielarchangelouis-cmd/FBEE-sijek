namespace SIJEK.Api.Enums;

/// <summary>
/// Estati kont bankè
/// </summary>
public enum AccountStatus
{
    /// <summary>
    /// Kont aktif epi itilizab
    /// </summary>
    Aktif = 0,

    /// <summary>
    /// Kont fèmen - pa ka itilize
    /// </summary>
    Fèmen = 1,

    /// <summary>
    /// Kont bloke - pa ka fè transaksyon
    /// </summary>
    Bloke = 2,

    /// <summary>
    /// Kont sispann - an'attente de verification
    /// </summary>
    Sispann = 3,

    /// <summary>
    /// Kont fèmen akòz dènon
    /// </summary>
    FèmenDeklare = 4
}
