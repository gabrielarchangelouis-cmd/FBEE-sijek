using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIJEK.Api.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchemaForWorkbook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ClientDeclarationAccepted",
                table: "CreditRequests",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClientDeclarationDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientFileNumber",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractNotes",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ContractSigned",
                table: "CreditRequests",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionLocation",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionNotes",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecisionSignatureDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionSignatureName",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionStatus",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DisbursementDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationFortnights",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationMonths",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnteredByInitials",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPaymentDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestRate",
                table: "CreditRequests",
                type: "decimal(8,4)",
                precision: 8,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterestRateType",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGoodClient",
                table: "CreditRequests",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LateCount",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LoanAmount",
                table: "CreditRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LoanEndDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoanNumber",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LoanStartDate",
                table: "CreditRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentSchedule",
                table: "CreditRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreviousLoanCount",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RecommendedAmount",
                table: "CreditRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RecommendedInstallment",
                table: "CreditRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecommendedMonths",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RequestedAmount",
                table: "CreditRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestedFortnights",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RequestedInstallment",
                table: "CreditRequests",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestedMonths",
                table: "CreditRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BirthDate",
                table: "Clients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BirthPlace",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessActivity",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessAddress",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessSector",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChildrenCount",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientCode",
                table: "Clients",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DependentsCount",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GpsLatitude",
                table: "Clients",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GpsLongitude",
                table: "Clients",
                type: "decimal(10,7)",
                precision: 10,
                scale: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeOwnership",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdPhotoDataUrl",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locality",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MotherAlive",
                table: "Clients",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nickname",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Profession",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePhotoDataUrl",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceAddress",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceName",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferencePhone",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Section",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sex",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseActivity",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseAddress",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SpouseBirthDate",
                table: "Clients",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseBirthPlace",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseFullName",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseIdNumber",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpousePhone",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseProfession",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseSex",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseSince",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Zone",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientCode",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CreditEvaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreditRequestId = table.Column<int>(type: "int", nullable: false),
                    DailySales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    WeeklySales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MonthlySales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TotalInventory = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OtherIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    CashOnHand = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FamilyExpenses = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    AccountsReceivable = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OtherDebts = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MaxSales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    AvgSales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MinSales = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditEvaluations_CreditRequests_CreditRequestId",
                        column: x => x.CreditRequestId,
                        principalTable: "CreditRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Investors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InitialCapital = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    InitialInvestmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShareCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Investors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreditEvaluationId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    BuyPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    TotalSell = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TotalBuy = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_CreditEvaluations_CreditEvaluationId",
                        column: x => x.CreditEvaluationId,
                        principalTable: "CreditEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SalesCycleEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreditEvaluationId = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesCycleEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesCycleEntries_CreditEvaluations_CreditEvaluationId",
                        column: x => x.CreditEvaluationId,
                        principalTable: "CreditEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvestorMovements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MovementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestorMovements_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientCode",
                table: "Clients",
                column: "ClientCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreditEvaluations_CreditRequestId",
                table: "CreditEvaluations",
                column: "CreditRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_CreditEvaluationId",
                table: "InventoryItems",
                column: "CreditEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorMovements_InvestorId",
                table: "InvestorMovements",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_Code",
                table: "Investors",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesCycleEntries_CreditEvaluationId",
                table: "SalesCycleEntries",
                column: "CreditEvaluationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryItems");

            migrationBuilder.DropTable(
                name: "InvestorMovements");

            migrationBuilder.DropTable(
                name: "SalesCycleEntries");

            migrationBuilder.DropTable(
                name: "Investors");

            migrationBuilder.DropTable(
                name: "CreditEvaluations");

            migrationBuilder.DropIndex(
                name: "IX_Clients_ClientCode",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ClientDeclarationAccepted",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "ClientDeclarationDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "ClientFileNumber",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "ContractDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "ContractNotes",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "ContractSigned",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DecisionLocation",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DecisionNotes",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DecisionSignatureDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DecisionSignatureName",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DecisionStatus",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DisbursementDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DurationFortnights",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "DurationMonths",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "EnteredByInitials",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "FirstPaymentDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "InterestRate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "InterestRateType",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "IsGoodClient",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "LateCount",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "LoanAmount",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "LoanEndDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "LoanNumber",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "LoanStartDate",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "PaymentSchedule",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "PreviousLoanCount",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RecommendedAmount",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RecommendedInstallment",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RecommendedMonths",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RequestedAmount",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RequestedFortnights",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RequestedInstallment",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "RequestedMonths",
                table: "CreditRequests");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "BirthPlace",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "BusinessActivity",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "BusinessAddress",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "BusinessSector",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ChildrenCount",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ClientCode",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "DependentsCount",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "GpsLatitude",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "GpsLongitude",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "HomeOwnership",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "IdPhotoDataUrl",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Locality",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "MotherAlive",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Nickname",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Profession",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ProfilePhotoDataUrl",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ReferenceAddress",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ReferenceName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ReferencePhone",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseActivity",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseAddress",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseBirthDate",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseBirthPlace",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseFullName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseIdNumber",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpousePhone",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseProfession",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseSex",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "SpouseSince",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "Zone",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ClientCode",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "AspNetUsers");
        }
    }
}
