using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auto_Scaling_Policy_Tester.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScalingRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CpuThreshold = table.Column<int>(type: "int", nullable: false),
                    MinInstances = table.Column<int>(type: "int", nullable: false),
                    MaxInstances = table.Column<int>(type: "int", nullable: false),
                    TestType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScaleOutCooldown = table.Column<int>(type: "int", nullable: false),
                    ScaleInCooldown = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScalingRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoadTestResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CpuUsage = table.Column<int>(type: "int", nullable: false),
                    InstancesRunning = table.Column<int>(type: "int", nullable: false),
                    ActionTaken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScalingRuleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoadTestResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoadTestResults_ScalingRules_ScalingRuleId",
                        column: x => x.ScalingRuleId,
                        principalTable: "ScalingRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoadTestResults_ScalingRuleId",
                table: "LoadTestResults",
                column: "ScalingRuleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoadTestResults");

            migrationBuilder.DropTable(
                name: "ScalingRules");
        }
    }
}
