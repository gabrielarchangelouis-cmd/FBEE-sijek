using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.Entities;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<CreditRequest> CreditRequests => Set<CreditRequest>();
    public DbSet<CreditEvaluation> CreditEvaluations => Set<CreditEvaluation>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<SalesCycleEntry> SalesCycleEntries => Set<SalesCycleEntry>();
    public DbSet<Garantie> Garanties => Set<Garantie>();
    public DbSet<Avaliseur> Avaliseurs => Set<Avaliseur>();
    public DbSet<ProofResidence> ProofResidences => Set<ProofResidence>();
    public DbSet<Disbursement> Disbursements => Set<Disbursement>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Investor> Investors => Set<Investor>();
    public DbSet<InvestorMovement> InvestorMovements => Set<InvestorMovement>();

    // Banking Entities
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<BankCard> BankCards => Set<BankCard>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<KYCRecord> KYCRecords => Set<KYCRecord>();
    public DbSet<AMLRecord> AMLRecords => Set<AMLRecord>();
    
    // External Payment Entities
    public DbSet<ExternalPayment> ExternalPayments => Set<ExternalPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany()
            .HasForeignKey(rp => rp.RoleId);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);

        modelBuilder.Entity<CreditRequest>()
            .HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CreditRequest>()
            .HasOne(c => c.Evaluation)
            .WithOne(e => e.CreditRequest)
            .HasForeignKey<CreditEvaluation>(e => e.CreditRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.LoanAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.InterestRate)
            .HasPrecision(8, 4);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.RequestedAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.RequestedInstallment)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.RecommendedAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditRequest>()
            .Property(c => c.RecommendedInstallment)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.DailySales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.WeeklySales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.MonthlySales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.TotalInventory)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.OtherIncome)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.CashOnHand)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.FamilyExpenses)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.AccountsReceivable)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.OtherDebts)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.MaxSales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.AvgSales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CreditEvaluation>()
            .Property(e => e.MinSales)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Disbursement>()
            .Property(d => d.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Garantie>()
            .Property(g => g.EstimatedValue)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.SellPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.BuyPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.TotalSell)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.TotalBuy)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SalesCycleEntry>()
            .Property(s => s.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Client>()
            .HasIndex(c => c.ClientCode)
            .IsUnique();

        modelBuilder.Entity<Client>()
            .Property(c => c.GpsLatitude)
            .HasPrecision(10, 7);

        modelBuilder.Entity<Client>()
            .Property(c => c.GpsLongitude)
            .HasPrecision(10, 7);

        modelBuilder.Entity<Investor>()
            .HasIndex(i => i.Code)
            .IsUnique();

        modelBuilder.Entity<Investor>()
            .Property(i => i.InitialCapital)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InvestorMovement>()
            .Property(i => i.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InvestorMovement>()
            .HasOne(m => m.Investor)
            .WithMany(i => i.Movements)
            .HasForeignKey(m => m.InvestorId)
            .OnDelete(DeleteBehavior.Cascade);

        // BankAccount Configuration
        modelBuilder.Entity<BankAccount>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

        modelBuilder.Entity<BankAccount>()
            .Property(a => a.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankAccount>()
            .Property(a => a.AvailableBalance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankAccount>()
            .Property(a => a.ReservedBalance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankAccount>()
            .Property(a => a.OverdraftLimit)
            .HasPrecision(18, 2);

        // Transaction Configuration
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => t.Reference)
            .IsUnique();

        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.BalanceBefore)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.BalanceAfter)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.BankAccount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.BankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.RelatedAccount)
            .WithMany()
            .HasForeignKey(t => t.RelatedAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // BankCard Configuration
        modelBuilder.Entity<BankCard>()
            .HasIndex(c => c.CardNumber)
            .IsUnique();

        modelBuilder.Entity<BankCard>()
            .Property(c => c.SpendingLimit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankCard>()
            .Property(c => c.WithdrawalLimit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankCard>()
            .Property(c => c.DailyLimit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BankCard>()
            .HasOne(c => c.BankAccount)
            .WithMany(a => a.Cards)
            .HasForeignKey(c => c.BankAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        // Transfer Configuration
        modelBuilder.Entity<Transfer>()
            .HasIndex(t => t.Reference)
            .IsUnique();

        modelBuilder.Entity<Transfer>()
            .Property(t => t.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transfer>()
            .Property(t => t.Fee)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transfer>()
            .Property(t => t.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transfer>()
            .HasOne(t => t.FromAccount)
            .WithMany()
            .HasForeignKey(t => t.FromAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transfer>()
            .HasOne(t => t.ToAccount)
            .WithMany()
            .HasForeignKey(t => t.ToAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Branch Configuration
        modelBuilder.Entity<Branch>()
            .HasIndex(b => b.Code)
            .IsUnique();

        modelBuilder.Entity<Branch>()
            .HasOne(b => b.ParentBranch)
            .WithMany(b => b.SubBranches)
            .HasForeignKey(b => b.ParentBranchId)
            .OnDelete(DeleteBehavior.Restrict);

        // KYCRecord Configuration
        modelBuilder.Entity<KYCRecord>()
            .HasOne(k => k.Client)
            .WithMany()
            .HasForeignKey(k => k.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<KYCRecord>()
            .Property(k => k.DailyTransactionLimit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<KYCRecord>()
            .Property(k => k.MonthlyTransactionLimit)
            .HasPrecision(18, 2);

        // AMLRecord Configuration
        modelBuilder.Entity<AMLRecord>()
            .HasOne(a => a.Client)
            .WithMany()
            .HasForeignKey(a => a.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AMLRecord>()
            .Property(a => a.SuspectAmount)
            .HasPrecision(18, 2);
    }
}
