namespace SIJEK.Api.Enums;

/// <summary>
/// Estati vireman
/// </summary>
public enum TransferStatus
{
    /// <summary>
    /// Vireman an pWENT
    /// </summary>
    Pandan = 0,

    /// <summary>
    /// Vireman fèli
    /// </summary>
    Feli = 1,

    /// <summary>
    /// Vireman fèmen/success
    /// </summary>
    Fekonfime = 2,

    /// <summary>
    /// Vireman re失败te
    /// </summary>
    R失败te = 3,

    /// <summary>
    /// Vireman retounen (rimboursman)
    /// </summary>
    Retounen = 4,

    /// <summary>
    /// Vireman-anrete pou verifikasyon
    /// </summary>
    Anrete = 5
}
