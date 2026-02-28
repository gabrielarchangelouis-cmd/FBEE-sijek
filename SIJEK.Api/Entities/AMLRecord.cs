public class AMLRecord
{
    public int Id { get; set; }
    
    /// <summary>
    /// ID kliyan
    /// </summary>
    public int ClientId { get; set; }
    public Client Client { get; set; } = default!;
    
    /// <summary>
    /// Tip alèt (Sosyete, Endividi, Politikman Ekspoze)
    /// </summary>
    public string AlertType { get; set; } = default!;
    
    /// <summary>
    /// Kategori risk (Lavaj Lajan, Twa Lajan, Koripsyon, elatriye)
    /// </summary>
    public string RiskCategory { get; set; } = default!;
    
    /// <summary>
    /// Nivo risk (Ba, Mwayen, Eleve, Kritik)
    /// </summary>
    public string RiskLevel { get; set; } = "Mwayen";
    
    /// <summary>
    /// Deskripsyon alèt
    /// </summary>
    public string Description { get; set; } = default!;
    
    /// <summary>
    /// Montan suspect
    /// </summary>
    public decimal? SuspectAmount { get; set; }
    
    /// <summary>
    /// Deviz
    /// </summary>
    public string? Currency { get; set; }
    
    /// <summary>
    /// Dat ensidan
    /// </summary>
    public DateTime? IncidentDate { get; set; }
    
    /// <summary>
    /// Estati (Nouvo, An Etid, Fèmen, Eskalasyon)
    /// </summary>
    public string Status { get; set; } = "Nouvo";
    
    /// <summary>
    /// Rezònman desizyon
    /// </summary>
    public string? Resolution { get; set; }
    
    /// <summary>
    /// Chèche si rapòte FIU
    /// </summary>
    public bool ReportedToFIU { get; set; }
    
    /// <summary>
    /// Dat rapò FIU
    /// </summary>
    public DateTime? FIUReportDate { get; set; }
    
    /// <summary>
    /// Referans rapò FIU
    /// </summary>
    public string? FIUReference { get; set; }
    
    /// <summary>
    /// Chèche si akèy la fèmen
    /// </summary>
    public bool CaseClosed { get; set; }
    
    /// <summary>
    /// Dat fèmtur
    /// </summary>
    public DateTime? ClosedAt { get; set; }
    
    /// <summary>
    /// ID itilizatè ki responsab
    /// </summary>
    public string? AssignedToUserId { get; set; }
    public ApplicationUser? AssignedToUser { get; set; }
    
    /// <summary>
    /// Not
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Dat aktyalizasyon
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
