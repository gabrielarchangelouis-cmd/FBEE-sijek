// Entities/Avaliseur.cs
public class Avaliseur
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
}
