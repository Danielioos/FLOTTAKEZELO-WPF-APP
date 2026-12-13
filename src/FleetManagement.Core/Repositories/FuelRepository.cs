using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FleetManagement.Core.Models;

namespace FleetManagement.Core.Repositories;
   
public class FuelRepository
{
    private readonly string _connectionString;

    public FuelRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A kapcsolati sztring nem lehet üres.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public List<FuelRecord> GetAllFuelRecords()
    {
        var records = new List<FuelRecord>();

        const string sql = """
            SELECT
                f.FuelRecordId,
                f.VehicleId,
                f.FuelDate,
                f.Liters,
                f.PricePerLiter,
                f.TotalCost,
                f.MileageAtFueling,
                v.LicensePlate
            FROM dbo.FuelRecords AS f
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = f.VehicleId
            ORDER BY f.FuelDate DESC, f.FuelRecordId DESC;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(MapFuelRecord(reader));
        }

        return records;
    }

    public List<FuelRecord> GetFuelRecordsByVehicleId(int vehicleId)
    {
        var records = new List<FuelRecord>();

        const string sql = """
            SELECT
                f.FuelRecordId,
                f.VehicleId,
                f.FuelDate,
                f.Liters,
                f.PricePerLiter,
                f.TotalCost,
                f.MileageAtFueling,
                v.LicensePlate
            FROM dbo.FuelRecords AS f
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = f.VehicleId
            WHERE f.VehicleId = @VehicleId
            ORDER BY f.FuelDate DESC, f.FuelRecordId DESC;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            records.Add(MapFuelRecord(reader));
        }

        return records;
    }

    public FuelRecord? GetFuelRecordById(int fuelRecordId)
    {
        const string sql = """
            SELECT
                f.FuelRecordId,
                f.VehicleId,
                f.FuelDate,
                f.Liters,
                f.PricePerLiter,
                f.TotalCost,
                f.MileageAtFueling,
                v.LicensePlate
            FROM dbo.FuelRecords AS f
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = f.VehicleId
            WHERE f.FuelRecordId = @FuelRecordId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FuelRecordId", SqlDbType.Int).Value = fuelRecordId;

        connection.Open();
        using var reader = command.ExecuteReader();

        return reader.Read() ? MapFuelRecord(reader) : null;
    }

    public int AddFuelRecord(FuelRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        record.TotalCost = FuelRecord.CalculateTotalCost(record.Liters, record.PricePerLiter);

        const string sql = """
            INSERT INTO dbo.FuelRecords
                (VehicleId, FuelDate, Liters, PricePerLiter, TotalCost, MileageAtFueling)
            VALUES
                (@VehicleId, @FuelDate, @Liters, @PricePerLiter, @TotalCost, @MileageAtFueling);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        BindFuelParameters(command, record);

        connection.Open();
        var newId = Convert.ToInt32(command.ExecuteScalar());
        record.FuelRecordId = newId;
        return newId;
    }

    public bool UpdateFuelRecord(FuelRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        record.TotalCost = FuelRecord.CalculateTotalCost(record.Liters, record.PricePerLiter);

        const string sql = """
            UPDATE dbo.FuelRecords
            SET
                VehicleId = @VehicleId,
                FuelDate = @FuelDate,
                Liters = @Liters,
                PricePerLiter = @PricePerLiter,
                TotalCost = @TotalCost,
                MileageAtFueling = @MileageAtFueling
            WHERE FuelRecordId = @FuelRecordId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@FuelRecordId", SqlDbType.Int).Value = record.FuelRecordId;
        BindFuelParameters(command, record);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteFuelRecord(int fuelRecordId)
    {
        const string sql = "DELETE FROM dbo.FuelRecords WHERE FuelRecordId = @FuelRecordId;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FuelRecordId", SqlDbType.Int).Value = fuelRecordId;

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static void BindFuelParameters(SqlCommand command, FuelRecord record)
    {
        command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = record.VehicleId;
        command.Parameters.Add("@FuelDate", SqlDbType.Date).Value = record.FuelDate.Date;

        var litersParam = command.Parameters.Add("@Liters", SqlDbType.Decimal);
        litersParam.Precision = 10;
        litersParam.Scale = 2;
        litersParam.Value = record.Liters;

        var priceParam = command.Parameters.Add("@PricePerLiter", SqlDbType.Decimal);
        priceParam.Precision = 10;
        priceParam.Scale = 2;
        priceParam.Value = record.PricePerLiter;

        var totalParam = command.Parameters.Add("@TotalCost", SqlDbType.Decimal);
        totalParam.Precision = 10;
        totalParam.Scale = 2;
        totalParam.Value = record.TotalCost;

        command.Parameters.Add("@MileageAtFueling", SqlDbType.Int).Value = record.MileageAtFueling;
    }

    private static FuelRecord MapFuelRecord(SqlDataReader reader)
    {
        return new FuelRecord
        {
            FuelRecordId = reader.GetInt32(reader.GetOrdinal("FuelRecordId")),
            VehicleId = reader.GetInt32(reader.GetOrdinal("VehicleId")),
            FuelDate = reader.GetDateTime(reader.GetOrdinal("FuelDate")),
            Liters = reader.GetDecimal(reader.GetOrdinal("Liters")),
            PricePerLiter = reader.GetDecimal(reader.GetOrdinal("PricePerLiter")),
            TotalCost = reader.GetDecimal(reader.GetOrdinal("TotalCost")),
            MileageAtFueling = reader.GetInt32(reader.GetOrdinal("MileageAtFueling")),
            LicensePlate = reader.GetString(reader.GetOrdinal("LicensePlate"))
        };
    }
}
