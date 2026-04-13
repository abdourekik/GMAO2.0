using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Analytics.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DashboardSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SnapshotDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalEquipment = table.Column<int>(type: "int", nullable: false),
                    ActiveEquipment = table.Column<int>(type: "int", nullable: false),
                    InactiveEquipment = table.Column<int>(type: "int", nullable: false),
                    MaintenanceEquipment = table.Column<int>(type: "int", nullable: false),
                    TotalWorkOrders = table.Column<int>(type: "int", nullable: false),
                    OpenWorkOrders = table.Column<int>(type: "int", nullable: false),
                    InProgressWorkOrders = table.Column<int>(type: "int", nullable: false),
                    CompletedWorkOrders = table.Column<int>(type: "int", nullable: false),
                    OverdueWorkOrders = table.Column<int>(type: "int", nullable: false),
                    CompletionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AverageCompletionTimeHours = table.Column<double>(type: "float", nullable: false),
                    TotalSpareParts = table.Column<int>(type: "int", nullable: false),
                    LowStockParts = table.Column<int>(type: "int", nullable: false),
                    OutOfStockParts = table.Column<int>(type: "int", nullable: false),
                    TotalInventoryValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MTBF = table.Column<double>(type: "float", nullable: false),
                    MTTR = table.Column<double>(type: "float", nullable: false),
                    TotalMaintenanceCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PreventiveVsCorrectiveRatio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DashboardSnapshots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSnapshots_SnapshotDate",
                table: "DashboardSnapshots",
                column: "SnapshotDate");

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSnapshots_TenantId",
                table: "DashboardSnapshots",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DashboardSnapshots");
        }
    }
}
