using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_factors_MaxInfluenceFactorId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_factors_MaxSeverityFactorId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incident_impacts_factors_ImpactFactorId",
                table: "incident_impacts");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_factors_InfluenceLevelId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_factors_SeverityId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_units_factors_SeverityId",
                table: "units");

            migrationBuilder.DropTable(
                name: "factors");

            migrationBuilder.DropIndex(
                name: "IX_units_SeverityId",
                table: "units");

            migrationBuilder.DropIndex(
                name: "IX_incidents_InfluenceLevelId",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "IX_incidents_SeverityId",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "IX_incident_impacts_ImpactFactorId",
                table: "incident_impacts");

            migrationBuilder.DropIndex(
                name: "IX_incident_groups_MaxInfluenceFactorId",
                table: "incident_groups");

            migrationBuilder.DropIndex(
                name: "IX_incident_groups_MaxSeverityFactorId",
                table: "incident_groups");

            migrationBuilder.DropColumn(
                name: "SeverityId",
                table: "units");

            migrationBuilder.DropColumn(
                name: "InfluenceLevelId",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "SeverityId",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "ImpactFactorId",
                table: "incident_impacts");

            migrationBuilder.DropColumn(
                name: "MaxInfluenceFactorId",
                table: "incident_groups");

            migrationBuilder.DropColumn(
                name: "MaxSeverityFactorId",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "InfluenceLevelId",
                table: "incidents",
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
                name: "ImpactFactorId",
                table: "incident_impacts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MaxInfluenceFactorId",
                table: "incident_groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MaxSeverityFactorId",
                table: "incident_groups",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "factors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    NumericRepresentation = table.Column<double>(type: "double precision", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_factors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_units_SeverityId",
                table: "units",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_incidents_InfluenceLevelId",
                table: "incidents",
                column: "InfluenceLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_incidents_SeverityId",
                table: "incidents",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_impacts_ImpactFactorId",
                table: "incident_impacts",
                column: "ImpactFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_groups_MaxInfluenceFactorId",
                table: "incident_groups",
                column: "MaxInfluenceFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_groups_MaxSeverityFactorId",
                table: "incident_groups",
                column: "MaxSeverityFactorId");

            migrationBuilder.AddForeignKey(
                name: "FK_incident_groups_factors_MaxInfluenceFactorId",
                table: "incident_groups",
                column: "MaxInfluenceFactorId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incident_groups_factors_MaxSeverityFactorId",
                table: "incident_groups",
                column: "MaxSeverityFactorId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incident_impacts_factors_ImpactFactorId",
                table: "incident_impacts",
                column: "ImpactFactorId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_factors_InfluenceLevelId",
                table: "incidents",
                column: "InfluenceLevelId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_factors_SeverityId",
                table: "incidents",
                column: "SeverityId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_units_factors_SeverityId",
                table: "units",
                column: "SeverityId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
