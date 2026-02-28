using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = default!;
    public string? ClientCode { get; set; }
    public bool IsActive { get; set; } = true;
    public bool MustChangePassword { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
