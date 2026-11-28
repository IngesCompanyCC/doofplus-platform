using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace IngesCompanyCCPlatform.API.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentCalibrationsAndMaintenances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "equipment_calibrations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    equipment_id = table.Column<int>(type: "int", nullable: false),
                    calibration_date = table.Column<DateTime>(type: "date", nullable: false),
                    certificate = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    performed_by = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    calibration_due = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_equipment_calibrations", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "equipment_maintenances",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    equipment_id = table.Column<int>(type: "int", nullable: false),
                    maintenance_date = table.Column<DateTime>(type: "date", nullable: false),
                    performed_by = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    work_order = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    next_maintenance = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_equipment_maintenances", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_equipment_calibrations_equipment_id",
                table: "equipment_calibrations",
                column: "equipment_id");

            migrationBuilder.CreateIndex(
                name: "i_x_equipment_maintenances_equipment_id",
                table: "equipment_maintenances",
                column: "equipment_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "equipment_calibrations");

            migrationBuilder.DropTable(
                name: "equipment_maintenances");
        }
    }
}
