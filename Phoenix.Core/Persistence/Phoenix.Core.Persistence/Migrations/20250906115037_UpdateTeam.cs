using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroup_Factor_MaxInfluenceFactorId",
                table: "IncidentGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroup_Factor_MaxSeverityFactorId",
                table: "IncidentGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroup_Incidents_RootIncidentId",
                table: "IncidentGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Factor_InfluenceLevelId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Factor_SeverityId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentGroup_IncidentGroupId",
                table: "Incidents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncidentGroup",
                table: "IncidentGroup");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Factor",
                table: "Factor");

            migrationBuilder.RenameTable(
                name: "IncidentGroup",
                newName: "IncidentGroups");

            migrationBuilder.RenameTable(
                name: "Factor",
                newName: "Factors");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroup_RootIncidentId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_RootIncidentId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroup_MaxSeverityFactorId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_MaxSeverityFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroup_MaxInfluenceFactorId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_MaxInfluenceFactorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncidentGroups",
                table: "IncidentGroups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Factors",
                table: "Factors",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroups_Factors_MaxInfluenceFactorId",
                table: "IncidentGroups",
                column: "MaxInfluenceFactorId",
                principalTable: "Factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroups_Factors_MaxSeverityFactorId",
                table: "IncidentGroups",
                column: "MaxSeverityFactorId",
                principalTable: "Factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroups_Incidents_RootIncidentId",
                table: "IncidentGroups",
                column: "RootIncidentId",
                principalTable: "Incidents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Factors_InfluenceLevelId",
                table: "Incidents",
                column: "InfluenceLevelId",
                principalTable: "Factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Factors_SeverityId",
                table: "Incidents",
                column: "SeverityId",
                principalTable: "Factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentGroups_IncidentGroupId",
                table: "Incidents",
                column: "IncidentGroupId",
                principalTable: "IncidentGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroups_Factors_MaxInfluenceFactorId",
                table: "IncidentGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroups_Factors_MaxSeverityFactorId",
                table: "IncidentGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_IncidentGroups_Incidents_RootIncidentId",
                table: "IncidentGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Factors_InfluenceLevelId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Factors_SeverityId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_IncidentGroups_IncidentGroupId",
                table: "Incidents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncidentGroups",
                table: "IncidentGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Factors",
                table: "Factors");

            migrationBuilder.RenameTable(
                name: "IncidentGroups",
                newName: "IncidentGroup");

            migrationBuilder.RenameTable(
                name: "Factors",
                newName: "Factor");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_RootIncidentId",
                table: "IncidentGroup",
                newName: "IX_IncidentGroup_RootIncidentId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_MaxSeverityFactorId",
                table: "IncidentGroup",
                newName: "IX_IncidentGroup_MaxSeverityFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_MaxInfluenceFactorId",
                table: "IncidentGroup",
                newName: "IX_IncidentGroup_MaxInfluenceFactorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncidentGroup",
                table: "IncidentGroup",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Factor",
                table: "Factor",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroup_Factor_MaxInfluenceFactorId",
                table: "IncidentGroup",
                column: "MaxInfluenceFactorId",
                principalTable: "Factor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroup_Factor_MaxSeverityFactorId",
                table: "IncidentGroup",
                column: "MaxSeverityFactorId",
                principalTable: "Factor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentGroup_Incidents_RootIncidentId",
                table: "IncidentGroup",
                column: "RootIncidentId",
                principalTable: "Incidents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Factor_InfluenceLevelId",
                table: "Incidents",
                column: "InfluenceLevelId",
                principalTable: "Factor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Factor_SeverityId",
                table: "Incidents",
                column: "SeverityId",
                principalTable: "Factor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_IncidentGroup_IncidentGroupId",
                table: "Incidents",
                column: "IncidentGroupId",
                principalTable: "IncidentGroup",
                principalColumn: "Id");
        }
    }
}
