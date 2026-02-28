namespace SIJEK.Api.Enums;

/// <summary>
/// Tip transaksyon bankè
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// Depo - lajan antre nan kont
    /// </summary>
    Depo = 0,

    /// <summary>
    /// Retisman - lajan soti nan kont
    /// </summary>
    Retisman = 1,

    /// <summary>
    /// Vireman bay - lajan voye bay lòt kont
    /// </summary>
    ViremanBay = 2,

    /// <summary>
    /// Vireman resi - lajan resi nan kont
    /// </summary>
    ViremanResi = 3,

    /// <summary>
    /// Peman fakti
    /// </summary>
    PemanFakti = 4,

    /// <summary>
    /// Peman kredi/prè
    /// </summary>
    PemanKredi = 5,

    /// <summary>
    /// Transfè kat
    /// </summary>
    TransfeKat = 6,

    /// <plain>
    /// Penalties ak frè
    /// </plain>
    Penalties = 7,

    /// <summary>
    /// Enterè
    /// </summary>
    Entere = 8
}
