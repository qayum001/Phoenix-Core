using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Severity",
                table: "units");

            migrationBuilder.DropColumn(
                name: "InfluenceLevel",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "ImpactFactor",
                table: "incident_impacts");

            migrationBuilder.DropColumn(
                name: "MaxInfluenceFactor",
                table: "incident_groups");

            migrationBuilder.DropColumn(
                name: "MaxSeverityFactor",
                table: "incident_groups");

            migrationBuilder.AddColumn<Guid>(
                name: "SeverityId",
                table: "units",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SeverityId",
                table: "incidents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TypeId",
                table: "incident_impacts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MaxSeverityId",
                table: "incident_groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "incident_impact_type",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Ratio = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_impact_type", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "incident_severity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Coefficient = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_severity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "unit_severity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Coefficient = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_severity", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_units_SeverityId",
                table: "units",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_incidents_SeverityId",
                table: "incidents",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_impacts_TypeId",
                table: "incident_impacts",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_groups_MaxSeverityId",
                table: "incident_groups",
                column: "MaxSeverityId");

            migrationBuilder.AddForeignKey(
                name: "FK_incident_groups_incident_severity_MaxSeverityId",
                table: "incident_groups",
                column: "MaxSeverityId",
                principalTable: "incident_severity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incident_impacts_incident_impact_type_TypeId",
                table: "incident_impacts",
                column: "TypeId",
                principalTable: "incident_impact_type",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_incident_severity_SeverityId",
                table: "incidents",
                column: "SeverityId",
                principalTable: "incident_severity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_units_unit_severity_SeverityId",
                table: "units",
                column: "SeverityId",
                principalTable: "unit_severity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_incident_severity_MaxSeverityId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incident_impacts_incident_impact_type_TypeId",
                table: "incident_impacts");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_incident_severity_SeverityId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_units_unit_severity_SeverityId",
                table: "units");

            migrationBuilder.DropTable(
                name: "incident_impact_type");

            migrationBuilder.DropTable(
                name: "incident_severity");

            migrationBuilder.DropTable(
                name: "unit_severity");

            migrationBuilder.DropIndex(
                name: "IX_units_SeverityId",
                table: "units");

            migrationBuilder.DropIndex(
                name: "IX_incidents_SeverityId",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "IX_incident_impacts_TypeId",
                table: "incident_impacts");

            migrationBuilder.DropIndex(
                name: "IX_incident_groups_MaxSeverityId",
                table: "incident_groups");

            migrationBuilder.DropColumn(
                name: "SeverityId",
                table: "units");

            migrationBuilder.DropColumn(
                name: "SeverityId",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "incident_impacts");

            migrationBuilder.DropColumn(
                name: "MaxSeverityId",
                table: "incident_groups");

            migrationBuilder.AddColumn<double>(
                name: "Severity",
                table: "units",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "InfluenceLevel",
                table: "incidents",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Severity",
                table: "incidents",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ImpactFactor",
                table: "incident_impacts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MaxInfluenceFactor",
                table: "incident_groups",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MaxSeverityFactor",
                table: "incident_groups",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
