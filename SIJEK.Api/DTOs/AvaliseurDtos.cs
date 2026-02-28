public class AvaliseurDetailDto
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
}

public class CreateAvaliseurDto
{
    public int CreditRequestId { get; set; }
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
}

public class UpdateAvaliseurDto
{
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
}
