namespace SIJEK.Api.Enums;

/// <summary>
/// Tip kont bankè
/// </summary>
public enum AccountType
{
    /// <summary>
    /// Kont epay - akses rapid ak fleksib
    /// </summary>
    Epay = 0,

    /// <summary>
    /// Kont chèk - peman ak chèk
    /// </summary>
    Chek = 1,

    /// <summary>
    /// Kont depo - entérés ak withdraw
    /// </summary>
    Depo = 2,

    /// <summary>
    /// Kont salè - pou konpayi
    /// </summary>
    Salary = 3,

    /// <summary>
    /// Kont biznis
    /// </summary>
    Biznis = 4
}
