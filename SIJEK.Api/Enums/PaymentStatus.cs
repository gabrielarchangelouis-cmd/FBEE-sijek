namespace SIJEK.Api.Enums;

/// <summary>
/// Estati peman nan sistèm nan lang Kreyòl Ayisyen
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// Peman aktif - gen peman ki fet epi ap kontinye
    /// </summary>
    Aktif = 0,

    /// <summary>
    /// Tele peye - tout peman fèl
    /// </summary>
    FinPeye = 1,

    /// <summary>
    /// Pa fin peye - pa fè tout peman yo, men anba 90 jou
    /// </summary>
    PaFinPeye = 2,

    /// <summary>
    /// An reta - plis pase 90 jou soti nan dat pwomèd peman
    /// </summary>
    AnReta = 3,

    /// <summary>
    /// Rade/Pwolonje - peman te pwolonge
    /// </summary>
    Radye = 4
}
