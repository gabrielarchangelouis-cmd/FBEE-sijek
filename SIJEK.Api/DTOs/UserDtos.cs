public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? ClientCode { get; set; }
    public bool IsActive { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class CreateUserDto
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? ClientCode { get; set; }
    public string? Password { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class UpdateUserDto
{
    public string FullName { get; set; } = default!;
    public string? ClientCode { get; set; }
    public bool IsActive { get; set; }
}

public class SetUserRolesDto
{
    public List<string> Roles { get; set; } = new();
}

public class CreateUsersBulkDto
{
    public List<CreateUserDto> Users { get; set; } = new();
}

public class CreateUsersBulkResultDto
{
    public int Total { get; set; }
    public int CreatedCount { get; set; }
    public int FailedCount { get; set; }
    public List<BulkUserResultItemDto> Items { get; set; } = new();
}

public class BulkUserResultItemDto
{
    public string Email { get; set; } = default!;
    public bool Created { get; set; }
    public string? Error { get; set; }
}

public class ClientAccountCandidateDto
{
    public int ClientId { get; set; }
    public string FullName { get; set; } = default!;
    public string ClientCode { get; set; } = default!;
    public bool HasLoan { get; set; }
    public bool HasAccount { get; set; }
}

public class CreateClientAccountsDto
{
    public List<string> ClientCodes { get; set; } = new();
    public string Role { get; set; } = "Kliyan";
    public string? Password { get; set; }
    public string? EmailDomain { get; set; }
}

public class CreateClientAccountsResultDto
{
    public int Total { get; set; }
    public int CreatedCount { get; set; }
    public int SkippedCount { get; set; }
    public int FailedCount { get; set; }
    public List<BulkUserResultItemDto> Items { get; set; } = new();
}
