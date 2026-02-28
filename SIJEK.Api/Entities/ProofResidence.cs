// Entities/ProofResidence.cs
public class ProofResidence
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;
    public string? DocumentPath { get; set; }
}
