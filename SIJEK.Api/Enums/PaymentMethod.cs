namespace SIJEK.Api.Enums;

/// <summary>
/// Metòd peman pou kredi
/// </summary>
public enum PaymentMethod
{
    /// <summary>
    /// Vireman dirèk nan bank Sogebank
    /// </summary>
    Sogebank = 1,
    
    /// <summary>
    /// Peman atravè Moncash (mobile money)
    /// </summary>
    Moncash = 2,
    
    /// <summary>
    /// Peman atravè NatCash (mobile money)
    /// </summary>
    NatCash = 3,
    
    /// <summary>
    /// Peman atravè kont bankè entèn
    /// </summary>
    KontBankè = 4,
    
    /// <summary>
    /// Peman ak chen
    /// </summary>
    Chèk = 5,
    
    /// <summary>
    /// Peman espès
    /// </summary>
    Espès = 6
}
