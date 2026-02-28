public class ProofResidenceDetailDto
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public string? DocumentPath { get; set; }
}

public class CreateProofResidenceDetailDto
{
    public int CreditRequestId { get; set; }
    public string? DocumentPath { get; set; }
}

public class UpdateProofResidenceDetailDto
{
    public string? DocumentPath { get; set; }
}
