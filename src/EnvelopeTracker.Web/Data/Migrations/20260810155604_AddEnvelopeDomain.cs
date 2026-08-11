using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnvelopeTracker.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEnvelopeDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    EntityId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ActorType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    ActorUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SafeDescription = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CorrelationId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BadgeNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CashEnvelopes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PublicReference = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    DriverId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BusinessDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    GeneratedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PrintedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReceivedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CancelledAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReceivedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    CancelledByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    CancellationReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    PrintCount = table.Column<int>(type: "INTEGER", nullable: false),
                    ConcurrencyToken = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashEnvelopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashEnvelopes_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrintEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CashEnvelopeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PrintedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PrintedByType = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    PrintedByUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    IsReprint = table.Column<bool>(type: "INTEGER", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrintEvents_CashEnvelopes_CashEnvelopeId",
                        column: x => x.CashEnvelopeId,
                        principalTable: "CashEnvelopes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditEvents_EntityId_OccurredAtUtc",
                table: "AuditEvents",
                columns: new[] { "EntityId", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CashEnvelopes_DriverId_BusinessDate",
                table: "CashEnvelopes",
                columns: new[] { "DriverId", "BusinessDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashEnvelopes_PublicReference",
                table: "CashEnvelopes",
                column: "PublicReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashEnvelopes_Status_BusinessDate",
                table: "CashEnvelopes",
                columns: new[] { "Status", "BusinessDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_BadgeNumber",
                table: "Drivers",
                column: "BadgeNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrintEvents_CashEnvelopeId",
                table: "PrintEvents",
                column: "CashEnvelopeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditEvents");

            migrationBuilder.DropTable(
                name: "PrintEvents");

            migrationBuilder.DropTable(
                name: "CashEnvelopes");

            migrationBuilder.DropTable(
                name: "Drivers");
        }
    }
}
