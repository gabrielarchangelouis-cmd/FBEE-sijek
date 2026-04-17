using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('AspNetUsers', 'ClientCode') IS NULL
            BEGIN
                ALTER TABLE [AspNetUsers] ADD [ClientCode] nvarchar(64) NULL;
            END
            """);
        await db.Database.ExecuteSqlRawAsync("""
            IF COL_LENGTH('AspNetUsers', 'MustChangePassword') IS NULL
            BEGIN
                ALTER TABLE [AspNetUsers] ADD [MustChangePassword] bit NOT NULL CONSTRAINT [DF_AspNetUsers_MustChangePassword] DEFAULT(1);
            END
            """);
        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.Investors', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Investors](
                    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [Code] NVARCHAR(64) NOT NULL,
                    [FullName] NVARCHAR(180) NOT NULL,
                    [InitialCapital] DECIMAL(18,2) NOT NULL CONSTRAINT [DF_Investors_InitialCapital] DEFAULT(0),
                    [InitialInvestmentDate] DATETIME2 NULL,
                    [ShareCount] INT NOT NULL CONSTRAINT [DF_Investors_ShareCount] DEFAULT(1),
                    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_Investors_CreatedAt] DEFAULT(SYSUTCDATETIME())
                );
                CREATE UNIQUE INDEX [IX_Investors_Code] ON [dbo].[Investors]([Code]);
            END
            """);
        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID('dbo.InvestorMovements', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[InvestorMovements](
                    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [InvestorId] INT NOT NULL,
                    [MovementType] NVARCHAR(32) NOT NULL,
                    [Amount] DECIMAL(18,2) NOT NULL,
                    [MovementDate] DATETIME2 NOT NULL,
                    [Notes] NVARCHAR(256) NULL,
                    [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_InvestorMovements_CreatedAt] DEFAULT(SYSUTCDATETIME()),
                    CONSTRAINT [FK_InvestorMovements_Investors_InvestorId]
                        FOREIGN KEY([InvestorId]) REFERENCES [dbo].[Investors]([Id]) ON DELETE CASCADE
                );
                CREATE INDEX [IX_InvestorMovements_InvestorId] ON [dbo].[InvestorMovements]([InvestorId]);
            END
            """);

        foreach (var permission in Permissions.All)
        {
            if (!await db.Permissions.AnyAsync(p => p.Name == permission))
            {
                db.Permissions.Add(new Permission { Name = permission });
            }
        }

        await db.SaveChangesAsync();

        var roles = new[]
        {
            "Admin",
            "Ajan Kredi",
            "Sekrete Kredi",
            "Envestise",
            "Kliyan",
            "Kontab",
            "Direkte Jeneral",
            "Direkte Kredi",
            "Rekouvreman"
        };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
            }
        }

        var permissionsByRole = new Dictionary<string, List<string>>
        {
            ["Ajan Kredi"] = new List<string>
            {
                Permissions.DekreEvaluation,
                Permissions.DekreGarantie,
                Permissions.DekreAvalise,
                Permissions.DekreProofResidence,
                Permissions.DekreProjetFinancement,
                Permissions.OpefRapokliyanDekese,
                Permissions.PfKrediKalandriye,
                Permissions.PfKrediKontraDekesman,
                Permissions.PfKrediSimilasyonAmortisman,
                Permissions.KourantRapoRekiperasyon,
                Permissions.SwiviAktif,
                Permissions.SwiviAnReta,
                Permissions.SwiviDekese,
                Permissions.SwiviPeye,
                Permissions.SwiviApwouve
            },
            ["Sekrete Kredi"] = new List<string>
            {
                Permissions.DekreEvaluation,
                Permissions.DekreGarantie,
                Permissions.DekreAvalise,
                Permissions.DekreProofResidence,
                Permissions.DekreProjetFinancement,
                Permissions.OpefBazDone2,
                Permissions.OpefRapokliyanDekese,
                Permissions.PfKrediKalandriye,
                Permissions.PfKrediKontraDekesman,
                Permissions.PfKrediSimilasyonAmortisman,
                Permissions.KourantRapoTikes,
                Permissions.KourantRapoRekiperasyon,
                Permissions.KourantFomRanflou,
                Permissions.InvestiseImaj,
                Permissions.InvestiseKontra,
                Permissions.InvestiseSetifika,
                Permissions.InvestiseBenefisye,
                Permissions.AnplwaCv,
                Permissions.AnplwaPrevDomisil,
                Permissions.AnplwaKontraTravay,
                Permissions.AnplwaVerifReferans
            },
            ["Kontab"] = new List<string>
            {
                Permissions.OpefRaporezimePeriyod,
                Permissions.OpefEtaRezilta,
                Permissions.OpefBilan,
                Permissions.KourantRapoKontKouran,
                Permissions.KourantRapoTikes,
                Permissions.KourantRapoRekiperasyon,
                Permissions.KourantFomRanflou
            },
            ["Direkte Jeneral"] = new List<string>
            {
                Permissions.OpefRaporezimePeriyod,
                Permissions.OpefEtaRezilta,
                Permissions.OpefRapoPaSosyal,
                Permissions.OpefBnr,
                Permissions.OpefBilan,
                Permissions.OpefRaporepartisyonBenefis,
                Permissions.PfKrediSimilasyonAmortisman,
                Permissions.KourantRapoRekiperasyon,
                Permissions.InvestiseImaj,
                Permissions.InvestiseKontra,
                Permissions.InvestiseSetifika,
                Permissions.InvestiseBenefisye
            },
            ["Envestise"] = new List<string>
            {
                Permissions.OpefRapoPaSosyal,
                Permissions.OpefBnr,
                Permissions.OpefRaporepartisyonBenefis,
                Permissions.InvestiseImaj,
                Permissions.InvestiseKontra,
                Permissions.InvestiseSetifika,
                Permissions.InvestiseBenefisye
            },
            ["Direkte Kredi"] = new List<string>
            {
                Permissions.SwiviAktif,
                Permissions.SwiviAnReta,
                Permissions.SwiviDekese,
                Permissions.SwiviPeye,
                Permissions.SwiviApwouve,
                Permissions.SwiviVizit,
                Permissions.AnplwaCv,
                Permissions.AnplwaPrevDomisil,
                Permissions.AnplwaKontraTravay,
                Permissions.AnplwaVerifReferans
            },
            ["Rekouvreman"] = new List<string>
            {
                Permissions.SwiviAktif,
                Permissions.SwiviAnReta,
                Permissions.SwiviDekese,
                Permissions.SwiviPeye,
                Permissions.SwiviVizit
            }
        };

        var adminRole = await roleManager.FindByNameAsync("Admin");
        var allPermissions = await db.Permissions.ToListAsync();
        if (adminRole != null)
        {
            foreach (var permission in allPermissions)
            {
                if (!await db.RolePermissions.AnyAsync(rp => rp.RoleId == adminRole.Id && rp.PermissionId == permission.Id))
                {
                    db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = permission.Id });
                }
            }
        }

        foreach (var kvp in permissionsByRole)
        {
            var role = await roleManager.FindByNameAsync(kvp.Key);
            if (role == null) continue;

            foreach (var permissionName in kvp.Value)
            {
                var permission = await db.Permissions.FirstAsync(p => p.Name == permissionName);
                if (!await db.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id && rp.PermissionId == permission.Id))
                {
                    db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
                }
            }
        }

        await db.SaveChangesAsync();

        var adminConfig = config.GetSection("SeedAdmin");
        var adminEmail = adminConfig.GetValue<string>("Email");
        var adminPassword = adminConfig.GetValue<string>("Password");
        var adminFullName = adminConfig.GetValue<string>("FullName");

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    Email = adminEmail,
                    UserName = adminEmail,
                    FullName = adminFullName ?? "Admin",
                    EmailConfirmed = true,
                    IsActive = true,
                    MustChangePassword = false
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else if (adminUser.MustChangePassword)
            {
                adminUser.MustChangePassword = false;
                await userManager.UpdateAsync(adminUser);
            }
        }

        var agentConfig = config.GetSection("SeedAgent");
        var agentEmail = agentConfig.GetValue<string>("Email");
        var agentPassword = agentConfig.GetValue<string>("Password");
        var agentFullName = agentConfig.GetValue<string>("FullName");

        if (!string.IsNullOrWhiteSpace(agentEmail) && !string.IsNullOrWhiteSpace(agentPassword))
        {
            var agentUser = await userManager.FindByEmailAsync(agentEmail);
            if (agentUser == null)
            {
                agentUser = new ApplicationUser
                {
                    Email = agentEmail,
                    UserName = agentEmail,
                    FullName = agentFullName ?? "Ajan Kredi",
                    EmailConfirmed = true,
                    IsActive = true,
                    MustChangePassword = false
                };

                var createResult = await userManager.CreateAsync(agentUser, agentPassword);
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(agentUser, "Ajan Kredi");
                }
            }
            else if (agentUser.MustChangePassword)
            {
                agentUser.MustChangePassword = false;
                await userManager.UpdateAsync(agentUser);
            }
        }

        if (!await db.Investors.AnyAsync())
        {
            db.Investors.AddRange(
                new Investor { Code = "FBEE-001", FullName = "Daverne JOSEPH", InitialCapital = 250000m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 },
                new Investor { Code = "FBEE-002", FullName = "Leslie Murat DORMEUS", InitialCapital = 0m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 },
                new Investor { Code = "FBEE-003", FullName = "Enic JOSEPH", InitialCapital = 0m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 },
                new Investor { Code = "FBEE-004", FullName = "Charles-Andre CHOUTE", InitialCapital = 0m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 },
                new Investor { Code = "FBEE-005", FullName = "Dieudonne NERIIL", InitialCapital = 0m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 },
                new Investor { Code = "FBEE-006", FullName = "Genese NICOLAS", InitialCapital = 0m, InitialInvestmentDate = DateTime.UtcNow.Date, ShareCount = 1 }
            );
            await db.SaveChangesAsync();
        }
    }
}
