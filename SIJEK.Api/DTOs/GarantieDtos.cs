public class GarantieDetailDto
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public string Description { get; set; } = default!;
    public decimal? EstimatedValue { get; set; }
}

public class CreateGarantieDto
{
    public int CreditRequestId { get; set; }
    public string Description { get; set; } = default!;
    public decimal? EstimatedValue { get; set; }
}

public class UpdateGarantieDto
{
    public string Description { get; set; } = default!;
    public decimal? EstimatedValue { get; set; }
}
