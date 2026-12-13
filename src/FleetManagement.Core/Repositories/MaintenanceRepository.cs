using Microsoft.Data.SqlClient;
using System.Data;



using FleetManagement.Core.Models;

namespace FleetManagement.Core.Repositories;

public class MaintenanceRepository
{
    private readonly string _connectionString;

    public MaintenanceRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A kapcsolati sztring nem lehet üres.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public List<MaintenanceRecord> GetAllMaintenanceRecords()
    {
        var records = new List<MaintenanceRecord>();

        const string sql = """
            SELECT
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
            ORDER BY m.ServiceDate DESC, m.MaintenanceId DESC;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(MapMaintenanceRecord(reader));
        }

        return records;
    }

    public List<MaintenanceRecord> GetMaintenanceByVehicleId(int vehicleId)
    {
        var records = new List<MaintenanceRecord>();

        const string sql = """
            SELECT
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
            WHERE m.VehicleId = @VehicleId
            ORDER BY m.ServiceDate DESC, m.MaintenanceId DESC;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(MapMaintenanceRecord(reader));
        }

        return records;
    }

    public MaintenanceRecord? GetMaintenanceById(int maintenanceId)
    {
        const string sql = """
            SELECT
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
            WHERE m.MaintenanceId = @MaintenanceId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MaintenanceId", SqlDbType.Int).Value = maintenanceId;

        connection.Open();
        using var reader = command.ExecuteReader();

        return reader.Read() ? MapMaintenanceRecord(reader) : null;
    }

    public int AddMaintenanceRecord(MaintenanceRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        const string sql = """
            INSERT INTO dbo.Maintenance
                (VehicleId, ServiceDate, [Description], Cost, MileageAtService)
            VALUES
                (@VehicleId, @ServiceDate, @Description, @Cost, @MileageAtService);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        BindMaintenanceParameters(command, record);

        connection.Open();
        var newId = Convert.ToInt32(command.ExecuteScalar());
        record.MaintenanceId = newId;
        return newId;
    }

    public bool UpdateMaintenanceRecord(MaintenanceRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        const string sql = """
            UPDATE dbo.Maintenance
            SET
                VehicleId = @VehicleId,
                ServiceDate = @ServiceDate,
                [Description] = @Description,
                Cost = @Cost,
                MileageAtService = @MileageAtService
            WHERE MaintenanceId = @MaintenanceId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@MaintenanceId", SqlDbType.Int).Value = record.MaintenanceId;
        BindMaintenanceParameters(command, record);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteMaintenanceRecord(int maintenanceId)
    {
        const string sql = "DELETE FROM dbo.Maintenance WHERE MaintenanceId = @MaintenanceId;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MaintenanceId", SqlDbType.Int).Value = maintenanceId;

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static void BindMaintenanceParameters(SqlCommand command, MaintenanceRecord record)
    {
        command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = record.VehicleId;
        command.Parameters.Add("@ServiceDate", SqlDbType.Date).Value = record.ServiceDate.Date;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = record.Description.Trim();

        var costParam = command.Parameters.Add("@Cost", SqlDbType.Decimal);
        costParam.Precision = 10;
        costParam.Scale = 2;
        costParam.Value = record.Cost;

        command.Parameters.Add("@MileageAtService", SqlDbType.Int).Value = record.MileageAtService;
    }

    private static MaintenanceRecord MapMaintenanceRecord(SqlDataReader reader)
    {
        return new MaintenanceRecord
        {
            MaintenanceId = reader.GetInt32(reader.GetOrdinal("MaintenanceId")),
            VehicleId = reader.GetInt32(reader.GetOrdinal("VehicleId")),
            ServiceDate = reader.GetDateTime(reader.GetOrdinal("ServiceDate")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            Cost = reader.GetDecimal(reader.GetOrdinal("Cost")),
            MileageAtService = reader.GetInt32(reader.GetOrdinal("MileageAtService")),
            LicensePlate = reader.GetString(reader.GetOrdinal("LicensePlate")),
            VehicleSummary = reader.GetString(reader.GetOrdinal("VehicleSummary"))
        };
    }
}
