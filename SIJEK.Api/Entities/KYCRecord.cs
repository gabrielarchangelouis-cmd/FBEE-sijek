public class KYCRecord
{
    public int Id { get; set; }
    
    /// <summary>
    /// ID kliyan
    /// </summary>
    public int ClientId { get; set; }
    public Client Client { get; set; } = default!;
    
    /// <summary>
    /// Nivo verifikasyon (Bas, Mwayen, Eleve)
    /// </summary>
    public string VerificationLevel { get; set; } = "Bas";
    
    /// <summary>
    /// Chèche si idantite verifye
    /// </summary>
    public bool IdentityVerified { get; set; }
    
    /// <summary>
    /// Chèche si adres verifye
    /// </summary>
    public bool AddressVerified { get; set; }
    
    /// <summary>
    /// Chèche si telefòn verifye
    /// </summary>
    public bool PhoneVerified { get; set; }
    
    /// <summary>
    /// Chèche si imel verifye
    /// </summary>
    public bool EmailVerified { get; set; }
    
    /// <summary>
    /// Tip idantite (PASPO, CHÈK, elatriye)
    /// </summary>
    public string? IdentityType { get; set; }
    
    /// <summary>
    /// Nimewo idantite
    /// </summary>
    public string? IdentityNumber { get; set; }
    
    /// <summary>
    /// Dat ekspirasyon idantite
    /// </summary>
    public DateTime? IdentityExpiryDate { get; set; }
    
    /// <summary>
    /// Foto idantite (base64 oswa URL)
    /// </summary>
    public string? IdentityPhotoUrl { get; set; }
    
    /// <summary>
    /// Dokiman adres (base64 oswa URL)
    /// </summary>
    public string? AddressProofUrl { get; set; }
    
    /// <summary>
    /// Risk score (0-100)
    /// </summary>
    public int? RiskScore { get; set; }
    
    /// <summary>
    /// Risk rating (Ba, Mwayen, Eleve, TresEleve)
    /// </summary>
    public string? RiskRating { get; set; }
    
    /// <summary>
    /// Sòti lajan maksimòm Chak Jou (Daily)
    /// </summary>
    public decimal? DailyTransactionLimit { get; set; }
    
    /// <summary>
    /// Sòti lajan maksimòm Chak Mwa (Monthly)
    /// </summary>
    public decimal? MonthlyTransactionLimit { get; set; }
    
    /// <summary>
    /// Dat dènye verifikasyon
    /// </summary>
    public DateTime? LastVerificationDate { get; set; }
    
    /// <summary>
    /// Dat pwomèd renouvèlman
    /// </summary>
    public DateTime? NextReviewDate { get; set; }
    
    /// <summary>
    /// Not
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// ID itilizatè ki verifye
    /// </summary>
    public string? VerifiedByUserId { get; set; }
    public ApplicationUser? VerifiedByUser { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Dat aktyalizasyon
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
