using FleetManagement.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FleetManagement.Core.Services;

public class DashboardSummary
{
    public int TotalVehicles { get; set; }

    public int ActiveVehicles { get; set; }

    public int VehiclesInMaintenance { get; set; }

    public decimal TotalMaintenanceCost { get; set; }

    public decimal TotalFuelCost { get; set; }

    public decimal TotalFleetCost => TotalMaintenanceCost + TotalFuelCost;

    public decimal TotalFuelLiters { get; set; }

    public List<MaintenanceRecord> UpcomingMaintenance { get; set; } = new();
}

public class DashboardService
{
    private readonly string _connectionString;

    public DashboardService(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A kapcsolati sztring nem lehet üres.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public DashboardSummary GetDashboardSummary(int recentMaintenanceLimit = 5)
    {
        var summary = new DashboardSummary();

        const string vehicleCountsSql = """
            SELECT
                COUNT(*) AS TotalVehicles,
                SUM(CASE WHEN [Status] = N'Aktív' THEN 1 ELSE 0 END) AS ActiveVehicles,
                SUM(CASE WHEN [Status] = N'Szervizben' THEN 1 ELSE 0 END) AS VehiclesInMaintenance
            FROM dbo.Vehicles;
            """;

        const string maintenanceCostSql = "SELECT COALESCE(SUM(Cost), 0) FROM dbo.Maintenance;";

        const string fuelSummarySql = """
            SELECT
                COALESCE(SUM(TotalCost), 0) AS TotalFuelCost,
                COALESCE(SUM(Liters), 0) AS TotalFuelLiters
            FROM dbo.FuelRecords;
            """;

        const string upcomingMaintenanceSql = """
            SELECT TOP (@Limit)
                m.MaintenanceId,
                m.VehicleId,
                m.ServiceDate,
                m.[Description],
                m.Cost,
                m.MileageAtService,
                v.LicensePlate,
                (v.Brand + N' ' + v.Model) AS VehicleSummary
            FROM dbo.Maintenance AS m
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = m.VehicleId
            WHERE m.ServiceDate >= CAST(GETDATE() AS DATE)
            ORDER BY m.ServiceDate, m.MaintenanceId;
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using (var cmd = new SqlCommand(vehicleCountsSql, connection))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                summary.TotalVehicles = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                summary.ActiveVehicles = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                summary.VehiclesInMaintenance = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
            }
        }

        using (var cmd = new SqlCommand(maintenanceCostSql, connection))
        {
            var result = cmd.ExecuteScalar();
            summary.TotalMaintenanceCost = result is null or DBNull ? 0m : Convert.ToDecimal(result);
        }

        using (var cmd = new SqlCommand(fuelSummarySql, connection))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                summary.TotalFuelCost = reader.IsDBNull(0) ? 0m : reader.GetDecimal(0);
                summary.TotalFuelLiters = reader.IsDBNull(1) ? 0m : reader.GetDecimal(1);
            }
        }

        using (var cmd = new SqlCommand(upcomingMaintenanceSql, connection))
        {
            cmd.Parameters.Add("@Limit", System.Data.SqlDbType.Int).Value = Math.Max(1, recentMaintenanceLimit);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                summary.UpcomingMaintenance.Add(new MaintenanceRecord
                {
                    MaintenanceId = reader.GetInt32(reader.GetOrdinal("MaintenanceId")),
                    VehicleId = reader.GetInt32(reader.GetOrdinal("VehicleId")),
                    ServiceDate = reader.GetDateTime(reader.GetOrdinal("ServiceDate")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    Cost = reader.GetDecimal(reader.GetOrdinal("Cost")),
                    MileageAtService = reader.GetInt32(reader.GetOrdinal("MileageAtService")),
                    LicensePlate = reader.GetString(reader.GetOrdinal("LicensePlate")),
                    VehicleSummary = reader.GetString(reader.GetOrdinal("VehicleSummary"))
                });
            }
        }

        return summary;
    }
}
