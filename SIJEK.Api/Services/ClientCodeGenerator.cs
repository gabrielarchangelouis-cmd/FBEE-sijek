using System.Text;
using Microsoft.EntityFrameworkCore;

public static class ClientCodeGenerator
{
    public static async Task<string> GenerateAsync(ApplicationDbContext db, string fullName, DateTime? birthDate)
    {
        var normalizedName = NormalizeName(fullName);
        var datePart = birthDate.HasValue ? birthDate.Value.ToString("yyyyMMdd") : "00000000";
        var baseCode = $"FBEE-{normalizedName}-{datePart}";

        var existingCount = await db.Clients.CountAsync(c => c.ClientCode.StartsWith(baseCode));
        return existingCount == 0 ? baseCode : $"{baseCode}-{existingCount + 1}";
    }

    private static string NormalizeName(string fullName)
    {
        var sb = new StringBuilder();
        foreach (var ch in fullName.ToUpperInvariant())
        {
            if (char.IsLetterOrDigit(ch))
                sb.Append(ch);
        }

        var normalized = sb.ToString();
        if (normalized.Length > 16)
            normalized = normalized.Substring(0, 16);

        return string.IsNullOrWhiteSpace(normalized) ? "UNKNOWN" : normalized;
    }
}
