namespace SIJEK.Api.DTOs;

public class BranchDto
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SWIFTCode { get; set; }
    public int? ParentBranchId { get; set; }
    public string? ParentBranchName { get; set; }
    public bool IsActive { get; set; }
    public bool HasATM { get; set; }
    public string? OpeningHours { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? ManagerName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBranchDto
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? SWIFTCode { get; set; }
    public int? ParentBranchId { get; set; }
    public bool HasATM { get; set; }
    public string? OpeningHours { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? ManagerName { get; set; }
}

public class UpdateBranchDto
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public bool HasATM { get; set; }
    public string? OpeningHours { get; set; }
    public string? ManagerName { get; set; }
}

public class BranchSummaryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? City { get; set; }
    public bool IsActive { get; set; }
    public bool HasATM { get; set; }
}
