namespace SIJEK.Api.Enums;

/// <summary>
/// Estati transaksyon
/// </summary>
public enum TransactionStatus
{
    /// <summary>
    /// Transaksyon an pWENT
    /// </summary>
    Pandan = 0,

    /// <summary>
    /// Transaksyon fèli
    /// </summary>
    Feli = 1,

    /// <summary>
    /// Transaksyon fèmen/konfime
    /// </summary>
    Fekonfime = 2,

    /// <summary>
    /// Transaksyon re失败te
    /// </summary>
    R失败te = 3,

    /// <summary>
    /// Transaksyon retounen (rimboursman)
    /// </summary>
    Retounen = 4,

    /// <summary>
    /// Transaksyon-anrete
    /// </summary>
    Anrete = 5
}
