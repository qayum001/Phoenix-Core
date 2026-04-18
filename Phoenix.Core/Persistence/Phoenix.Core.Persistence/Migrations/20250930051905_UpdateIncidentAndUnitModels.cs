using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIncidentAndUnitModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_incidents_units_UnitId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_unit_dependence_units_DependedUnitId",
                table: "unit_dependence");

            migrationBuilder.DropForeignKey(
                name: "FK_unit_dependence_units_DependsOnUnitId",
                table: "unit_dependence");

            migrationBuilder.DropIndex(
                name: "IX_unit_dependence_DependsOnUnitId",
                table: "unit_dependence");

            migrationBuilder.RenameColumn(
                name: "UnitId",
                table: "incidents",
                newName: "ErrorEmitterId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_UnitId",
                table: "incidents",
                newName: "IX_incidents_ErrorEmitterId");

            migrationBuilder.AddColumn<Guid>(
                name: "AffectedUnitId",
                table: "incidents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_incidents_AffectedUnitId",
                table: "incidents",
                column: "AffectedUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_units_AffectedUnitId",
                table: "incidents",
                column: "AffectedUnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_units_ErrorEmitterId",
                table: "incidents",
                column: "ErrorEmitterId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_unit_dependence_units_DependedUnitId",
                table: "unit_dependence",
                column: "DependedUnitId",
                principalTable: "units",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_incidents_units_AffectedUnitId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_units_ErrorEmitterId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_unit_dependence_units_DependedUnitId",
                table: "unit_dependence");

            migrationBuilder.DropIndex(
                name: "IX_incidents_AffectedUnitId",
                table: "incidents");

            migrationBuilder.DropColumn(
                name: "AffectedUnitId",
                table: "incidents");

            migrationBuilder.RenameColumn(
                name: "ErrorEmitterId",
                table: "incidents",
                newName: "UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_ErrorEmitterId",
                table: "incidents",
                newName: "IX_incidents_UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_unit_dependence_DependsOnUnitId",
                table: "unit_dependence",
                column: "DependsOnUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_units_UnitId",
                table: "incidents",
                column: "UnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_unit_dependence_units_DependedUnitId",
                table: "unit_dependence",
                column: "DependedUnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_unit_dependence_units_DependsOnUnitId",
                table: "unit_dependence",
                column: "DependsOnUnitId",
                principalTable: "units",
                principalColumn: "Id");
        }
    }
}
