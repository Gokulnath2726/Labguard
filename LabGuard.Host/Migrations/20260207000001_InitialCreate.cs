using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabGuard.Host.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientDevices",
                columns: table => new
                {
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OSVersion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastHeartbeat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    CpuUsage = table.Column<double>(type: "float", nullable: false),
                    MemoryUsage = table.Column<double>(type: "float", nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientDevices", x => x.DeviceId);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringConfigs",
                columns: table => new
                {
                    ConfigId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BlacklistedApps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlacklistedWebsites = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnableMonitoring = table.Column<bool>(type: "bit", nullable: false),
                    MonitoringInterval = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringConfigs", x => x.ConfigId);
                });

            migrationBuilder.CreateTable(
                name: "CommandRequests",
                columns: table => new
                {
                    CommandId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CommandType = table.Column<int>(type: "int", nullable: false),
                    Parameter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommandRequests", x => x.CommandId);
                });

            migrationBuilder.CreateTable(
                name: "CommandResponses",
                columns: table => new
                {
                    ResponseId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CommandId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommandResponses", x => x.ResponseId);
                });

            migrationBuilder.CreateTable(
                name: "SystemMetrics",
                columns: table => new
                {
                    MetricId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CpuUsage = table.Column<double>(type: "float", nullable: false),
                    MemoryUsage = table.Column<double>(type: "float", nullable: false),
                    DiskUsage = table.Column<double>(type: "float", nullable: false),
                    ProcessCount = table.Column<int>(type: "int", nullable: false),
                    TopProcesses = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemMetrics", x => x.MetricId);
                });

            migrationBuilder.CreateTable(
                name: "UnauthorizedActivities",
                columns: table => new
                {
                    ActivityId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DetectedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActivityType = table.Column<int>(type: "int", nullable: false),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcessName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WindowTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotifiedAdmin = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnauthorizedActivities", x => x.ActivityId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientDevices_IpAddress",
                table: "ClientDevices",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_CommandRequests_DeviceId",
                table: "CommandRequests",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_CommandResponses_CommandId",
                table: "CommandResponses",
                column: "CommandId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringConfigs_DeviceId",
                table: "MonitoringConfigs",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_UnauthorizedActivities_DeviceId",
                table: "UnauthorizedActivities",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_UnauthorizedActivities_DetectedAt",
                table: "UnauthorizedActivities",
                column: "DetectedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ClientDevices");
            migrationBuilder.DropTable(name: "CommandRequests");
            migrationBuilder.DropTable(name: "CommandResponses");
            migrationBuilder.DropTable(name: "MonitoringConfigs");
            migrationBuilder.DropTable(name: "SystemMetrics");
            migrationBuilder.DropTable(name: "UnauthorizedActivities");
        }
    }
}
