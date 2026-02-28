public class Branch
{
    public int Id { get; set; }
    
    /// <summary>
    /// Kòd branch
    /// </summary>
    public string Code { get; set; } = default!;
    
    /// <summary>
    /// Non branch
    /// </summary>
    public string Name { get; set; } = default!;
    
    /// <summary>
    /// Adrès
    /// </summary>
    public string? Address { get; set; }
    
    /// <summary>
    /// Vil
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// Rejyon
    /// </summary>
    public string? Region { get; set; }
    
    /// <summary>
    /// Peyi
    /// </summary>
    public string? Country { get; set; }
    
    /// <summary>
    /// Telefòn
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// Imel
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// SWIFT kòd
    /// </summary>
    public string? SWIFTCode { get; set; }
    
    /// <summary>
    /// ID branch paran (si branch filial)
    /// </summary>
    public int? ParentBranchId { get; set; }
    public Branch? ParentBranch { get; set; }
    
    /// <summary>
    /// Chèche si aktif
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Chèche si ATM Center
    /// </summary>
    public bool HasATM { get; set; } = false;
    
    /// <summary>
    /// Lè ouvèti
    /// </summary>
    public string? OpeningHours { get; set; }
    
    /// <summary>
    /// Latitid GPS
    /// </summary>
    public decimal? Latitude { get; set; }
    
    /// <summary>
    /// Longitid GPS
    /// </summary>
    public decimal? Longitude { get; set; }
    
    /// <summary>
    /// Manager branch
    /// </summary>
    public string? ManagerName { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }

    public ICollection<BankAccount> Accounts { get; set; } = new List<BankAccount>();
    public ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
    public ICollection<Branch> SubBranches { get; set; } = new List<Branch>();
}
