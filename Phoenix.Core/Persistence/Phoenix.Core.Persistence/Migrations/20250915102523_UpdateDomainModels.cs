using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phoenix.Core.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDomainModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Units_UnitId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Users_AssigneeId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_Users_ReporterId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Shifts_Teams_TeamId",
                table: "Shifts");

            migrationBuilder.DropForeignKey(
                name: "FK_Shifts_Users_UserId",
                table: "Shifts");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUnit_Teams_TeamsId",
                table: "TeamUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUnit_Units_UnitId",
                table: "TeamUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_UnitMetrics_Units_UnitId",
                table: "UnitMetrics");

            migrationBuilder.DropForeignKey(
                name: "FK_Units_Units_ParentUnitId",
                table: "Units");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Teams_TeamId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TeamId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Units",
                table: "Units");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shifts",
                table: "Shifts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Incidents",
                table: "Incidents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Factors",
                table: "Factors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UnitMetrics",
                table: "UnitMetrics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncidentGroups",
                table: "IncidentGroups");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Units");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Units",
                newName: "units");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "teams");

            migrationBuilder.RenameTable(
                name: "Shifts",
                newName: "shifts");

            migrationBuilder.RenameTable(
                name: "Incidents",
                newName: "incidents");

            migrationBuilder.RenameTable(
                name: "Factors",
                newName: "factors");

            migrationBuilder.RenameTable(
                name: "UnitMetrics",
                newName: "unit_metrics");

            migrationBuilder.RenameTable(
                name: "IncidentGroups",
                newName: "incident_groups");

            migrationBuilder.RenameColumn(
                name: "IsOnDuty",
                table: "users",
                newName: "IsDutyCertified");

            migrationBuilder.RenameIndex(
                name: "IX_Units_ParentUnitId",
                table: "units",
                newName: "IX_units_ParentUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Shifts_UserId",
                table: "shifts",
                newName: "IX_shifts_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Shifts_TeamId",
                table: "shifts",
                newName: "IX_shifts_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_UnitId",
                table: "incidents",
                newName: "IX_incidents_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_SeverityId",
                table: "incidents",
                newName: "IX_incidents_SeverityId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_ReporterId",
                table: "incidents",
                newName: "IX_incidents_ReporterId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_InfluenceLevelId",
                table: "incidents",
                newName: "IX_incidents_InfluenceLevelId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_IncidentGroupId",
                table: "incidents",
                newName: "IX_incidents_IncidentGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Incidents_AssigneeId",
                table: "incidents",
                newName: "IX_incidents_AssigneeId");

            migrationBuilder.RenameIndex(
                name: "IX_UnitMetrics_UnitId",
                table: "unit_metrics",
                newName: "IX_unit_metrics_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_RootIncidentId",
                table: "incident_groups",
                newName: "IX_incident_groups_RootIncidentId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_MaxSeverityFactorId",
                table: "incident_groups",
                newName: "IX_incident_groups_MaxSeverityFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_IncidentGroups_MaxInfluenceFactorId",
                table: "incident_groups",
                newName: "IX_incident_groups_MaxInfluenceFactorId");

            migrationBuilder.AddColumn<Guid>(
                name: "SeverityId",
                table: "units",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "UnitConsumerType",
                table: "units",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnitType",
                table: "units",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<double>(
                name: "NumericRepresentation",
                table: "factors",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "incident_groups",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_units",
                table: "units",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_teams",
                table: "teams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_shifts",
                table: "shifts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_incidents",
                table: "incidents",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_factors",
                table: "factors",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_unit_metrics",
                table: "unit_metrics",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_incident_groups",
                table: "incident_groups",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "incident_impacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ImpactFactorId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_impacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incident_impacts_factors_ImpactFactorId",
                        column: x => x.ImpactFactorId,
                        principalTable: "factors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_incident_impacts_incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "releases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Steps = table.Column<string>(type: "text", nullable: false),
                    Downtime = table.Column<long>(type: "bigint", nullable: false),
                    IsRevertable = table.Column<bool>(type: "boolean", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PlannedStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PlannedEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    RequestedById = table.Column<Guid>(type: "uuid", nullable: false),
                    MaintainerId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsReleaseApproved = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_releases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_releases_users_MaintainerId",
                        column: x => x.MaintainerId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_releases_users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "team_user",
                columns: table => new
                {
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDutyAllowed = table.Column<bool>(type: "boolean", nullable: false),
                    IsOnDuty = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team_user", x => new { x.TeamId, x.UserId });
                    table.ForeignKey(
                        name: "FK_team_user_teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_team_user_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "team_user_role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team_user_role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "unit_dependence",
                columns: table => new
                {
                    DependedUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    DependsOnUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitDependencyType = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_dependence", x => new { x.DependedUnitId, x.DependsOnUnitId });
                    table.ForeignKey(
                        name: "FK_unit_dependence_units_DependedUnitId",
                        column: x => x.DependedUnitId,
                        principalTable: "units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_unit_dependence_units_DependsOnUnitId",
                        column: x => x.DependsOnUnitId,
                        principalTable: "units",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "release_approvers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReleaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    DecisionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsApproved = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_release_approvers", x => new { x.ReleaseId, x.UserId });
                    table.ForeignKey(
                        name: "FK_release_approvers_releases_ReleaseId",
                        column: x => x.ReleaseId,
                        principalTable: "releases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_release_approvers_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeamUserTeamUserRole",
                columns: table => new
                {
                    RolesId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamUserTeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamUserUserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamUserTeamUserRole", x => new { x.RolesId, x.TeamUserTeamId, x.TeamUserUserId });
                    table.ForeignKey(
                        name: "FK_TeamUserTeamUserRole_team_user_TeamUserTeamId_TeamUserUserId",
                        columns: x => new { x.TeamUserTeamId, x.TeamUserUserId },
                        principalTable: "team_user",
                        principalColumns: new[] { "TeamId", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeamUserTeamUserRole_team_user_role_RolesId",
                        column: x => x.RolesId,
                        principalTable: "team_user_role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_units_SeverityId",
                table: "units",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_impacts_ImpactFactorId",
                table: "incident_impacts",
                column: "ImpactFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_impacts_IncidentId",
                table: "incident_impacts",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_release_approvers_UserId",
                table: "release_approvers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_releases_MaintainerId",
                table: "releases",
                column: "MaintainerId");

            migrationBuilder.CreateIndex(
                name: "IX_releases_RequestedById",
                table: "releases",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_team_user_UserId",
                table: "team_user",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamUserTeamUserRole_TeamUserTeamId_TeamUserUserId",
                table: "TeamUserTeamUserRole",
                columns: new[] { "TeamUserTeamId", "TeamUserUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_unit_dependence_DependsOnUnitId",
                table: "unit_dependence",
                column: "DependsOnUnitId");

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
                name: "FK_incident_groups_incidents_RootIncidentId",
                table: "incident_groups",
                column: "RootIncidentId",
                principalTable: "incidents",
                principalColumn: "Id");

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
                name: "FK_incidents_incident_groups_IncidentGroupId",
                table: "incidents",
                column: "IncidentGroupId",
                principalTable: "incident_groups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_units_UnitId",
                table: "incidents",
                column: "UnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_users_AssigneeId",
                table: "incidents",
                column: "AssigneeId",
                principalTable: "users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_incidents_users_ReporterId",
                table: "incidents",
                column: "ReporterId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_shifts_teams_TeamId",
                table: "shifts",
                column: "TeamId",
                principalTable: "teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_shifts_users_UserId",
                table: "shifts",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUnit_teams_TeamsId",
                table: "TeamUnit",
                column: "TeamsId",
                principalTable: "teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUnit_units_UnitId",
                table: "TeamUnit",
                column: "UnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_unit_metrics_units_UnitId",
                table: "unit_metrics",
                column: "UnitId",
                principalTable: "units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_units_factors_SeverityId",
                table: "units",
                column: "SeverityId",
                principalTable: "factors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_units_units_ParentUnitId",
                table: "units",
                column: "ParentUnitId",
                principalTable: "units",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_factors_MaxInfluenceFactorId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_factors_MaxSeverityFactorId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incident_groups_incidents_RootIncidentId",
                table: "incident_groups");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_factors_InfluenceLevelId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_factors_SeverityId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_incident_groups_IncidentGroupId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_units_UnitId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_users_AssigneeId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_incidents_users_ReporterId",
                table: "incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_shifts_teams_TeamId",
                table: "shifts");

            migrationBuilder.DropForeignKey(
                name: "FK_shifts_users_UserId",
                table: "shifts");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUnit_teams_TeamsId",
                table: "TeamUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUnit_units_UnitId",
                table: "TeamUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_unit_metrics_units_UnitId",
                table: "unit_metrics");

            migrationBuilder.DropForeignKey(
                name: "FK_units_factors_SeverityId",
                table: "units");

            migrationBuilder.DropForeignKey(
                name: "FK_units_units_ParentUnitId",
                table: "units");

            migrationBuilder.DropTable(
                name: "incident_impacts");

            migrationBuilder.DropTable(
                name: "release_approvers");

            migrationBuilder.DropTable(
                name: "TeamUserTeamUserRole");

            migrationBuilder.DropTable(
                name: "unit_dependence");

            migrationBuilder.DropTable(
                name: "releases");

            migrationBuilder.DropTable(
                name: "team_user");

            migrationBuilder.DropTable(
                name: "team_user_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_units",
                table: "units");

            migrationBuilder.DropIndex(
                name: "IX_units_SeverityId",
                table: "units");

            migrationBuilder.DropPrimaryKey(
                name: "PK_teams",
                table: "teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_shifts",
                table: "shifts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_incidents",
                table: "incidents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_factors",
                table: "factors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_unit_metrics",
                table: "unit_metrics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_incident_groups",
                table: "incident_groups");

            migrationBuilder.DropColumn(
                name: "SeverityId",
                table: "units");

            migrationBuilder.DropColumn(
                name: "UnitConsumerType",
                table: "units");

            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "units");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "incident_groups");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "units",
                newName: "Units");

            migrationBuilder.RenameTable(
                name: "teams",
                newName: "Teams");

            migrationBuilder.RenameTable(
                name: "shifts",
                newName: "Shifts");

            migrationBuilder.RenameTable(
                name: "incidents",
                newName: "Incidents");

            migrationBuilder.RenameTable(
                name: "factors",
                newName: "Factors");

            migrationBuilder.RenameTable(
                name: "unit_metrics",
                newName: "UnitMetrics");

            migrationBuilder.RenameTable(
                name: "incident_groups",
                newName: "IncidentGroups");

            migrationBuilder.RenameColumn(
                name: "IsDutyCertified",
                table: "Users",
                newName: "IsOnDuty");

            migrationBuilder.RenameIndex(
                name: "IX_units_ParentUnitId",
                table: "Units",
                newName: "IX_Units_ParentUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_shifts_UserId",
                table: "Shifts",
                newName: "IX_Shifts_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_shifts_TeamId",
                table: "Shifts",
                newName: "IX_Shifts_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_UnitId",
                table: "Incidents",
                newName: "IX_Incidents_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_SeverityId",
                table: "Incidents",
                newName: "IX_Incidents_SeverityId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_ReporterId",
                table: "Incidents",
                newName: "IX_Incidents_ReporterId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_InfluenceLevelId",
                table: "Incidents",
                newName: "IX_Incidents_InfluenceLevelId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_IncidentGroupId",
                table: "Incidents",
                newName: "IX_Incidents_IncidentGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_incidents_AssigneeId",
                table: "Incidents",
                newName: "IX_Incidents_AssigneeId");

            migrationBuilder.RenameIndex(
                name: "IX_unit_metrics_UnitId",
                table: "UnitMetrics",
                newName: "IX_UnitMetrics_UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_incident_groups_RootIncidentId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_RootIncidentId");

            migrationBuilder.RenameIndex(
                name: "IX_incident_groups_MaxSeverityFactorId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_MaxSeverityFactorId");

            migrationBuilder.RenameIndex(
                name: "IX_incident_groups_MaxInfluenceFactorId",
                table: "IncidentGroups",
                newName: "IX_IncidentGroups_MaxInfluenceFactorId");

            migrationBuilder.AddColumn<Guid>(
                name: "TeamId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "Units",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Units",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "NumericRepresentation",
                table: "Factors",
                type: "integer",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Units",
                table: "Units",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shifts",
                table: "Shifts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Incidents",
                table: "Incidents",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Factors",
                table: "Factors",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UnitMetrics",
                table: "UnitMetrics",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncidentGroups",
                table: "IncidentGroups",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TeamId",
                table: "Users",
                column: "TeamId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Units_UnitId",
                table: "Incidents",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Users_AssigneeId",
                table: "Incidents",
                column: "AssigneeId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_Users_ReporterId",
                table: "Incidents",
                column: "ReporterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shifts_Teams_TeamId",
                table: "Shifts",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shifts_Users_UserId",
                table: "Shifts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUnit_Teams_TeamsId",
                table: "TeamUnit",
                column: "TeamsId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUnit_Units_UnitId",
                table: "TeamUnit",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UnitMetrics_Units_UnitId",
                table: "UnitMetrics",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Units_ParentUnitId",
                table: "Units",
                column: "ParentUnitId",
                principalTable: "Units",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Teams_TeamId",
                table: "Users",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
