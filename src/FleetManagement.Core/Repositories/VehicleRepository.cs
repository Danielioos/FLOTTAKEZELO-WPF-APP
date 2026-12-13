using FleetManagement.Core.Data;
using FleetManagement.Core.Models;
using FleetManagement.Core.Services;
using Microsoft.Data.SqlClient;

namespace FleetManagement.Core.Repositories;

public class VehicleRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public VehicleRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Vehicle> GetAll()
    {
        var vehicles = new List<Vehicle>();
        const string sql = @"
            SELECT VehicleId, LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status]
            FROM dbo.Vehicles
            ORDER BY LicensePlate;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehicles.Add(MapVehicle(reader));
        }

        return vehicles;
    }

    public Vehicle? GetById(int vehicleId)
    {
        const string sql = @"
            SELECT VehicleId, LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status]
            FROM dbo.Vehicles
            WHERE VehicleId = @VehicleId;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@VehicleId", vehicleId);
        connection.Open();
        using var reader = command.ExecuteReader();

        return reader.Read() ? MapVehicle(reader) : null;
    }

    public List<Vehicle> Search(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return GetAll();
        }

        var vehicles = new List<Vehicle>();
        const string sql = @"
            SELECT VehicleId, LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status]
            FROM dbo.Vehicles
            WHERE LicensePlate LIKE @Search
               OR Brand LIKE @Search
               OR Model LIKE @Search
               OR FuelType LIKE @Search
               OR [Status] LIKE @Search
            ORDER BY LicensePlate;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Search", $"%{searchText.Trim()}%");
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehicles.Add(MapVehicle(reader));
        }

        return vehicles;
    }

    public void Add(Vehicle vehicle)
    {
        ValidateVehicle(vehicle);

        const string sql = @"
            INSERT INTO dbo.Vehicles (LicensePlate, Brand, Model, [Year], FuelType, CurrentMileage, [Status])
            VALUES (@LicensePlate, @Brand, @Model, @Year, @FuelType, @CurrentMileage, @Status);";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddVehicleParameters(command, vehicle);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(Vehicle vehicle)
    {
        ValidateVehicle(vehicle);

        const string sql = @"
            UPDATE dbo.Vehicles
            SET LicensePlate = @LicensePlate,
                Brand = @Brand,
                Model = @Model,
                [Year] = @Year,
                FuelType = @FuelType,
                CurrentMileage = @CurrentMileage,
                [Status] = @Status
            WHERE VehicleId = @VehicleId;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddVehicleParameters(command, vehicle);
        command.Parameters.AddWithValue("@VehicleId", vehicle.VehicleId);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(int vehicleId)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "DELETE FROM dbo.Vehicles WHERE VehicleId = @VehicleId;", connection);
        command.Parameters.AddWithValue("@VehicleId", vehicleId);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static Vehicle MapVehicle(SqlDataReader reader)
    {
        return new Vehicle
        {
            VehicleId = reader.GetInt32(0),
            LicensePlate = reader.GetString(1),
            Brand = reader.GetString(2),
            Model = reader.GetString(3),
            Year = reader.GetInt32(4),
            FuelType = reader.GetString(5),
            CurrentMileage = reader.GetInt32(6),
            Status = reader.GetString(7)
        };
    }

    private static void AddVehicleParameters(SqlCommand command, Vehicle vehicle)
    {
        command.Parameters.AddWithValue("@LicensePlate", vehicle.LicensePlate);
        command.Parameters.AddWithValue("@Brand", vehicle.Brand);
        command.Parameters.AddWithValue("@Model", vehicle.Model);
        command.Parameters.AddWithValue("@Year", vehicle.Year);
        command.Parameters.AddWithValue("@FuelType", vehicle.FuelType);
        command.Parameters.AddWithValue("@CurrentMileage", vehicle.CurrentMileage);
        command.Parameters.AddWithValue("@Status", vehicle.Status);
    }

    private static void ValidateVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        var validationError = VehicleRules.Validate(
            vehicle.LicensePlate,
            vehicle.Brand,
            vehicle.Model,
            vehicle.Year,
            vehicle.FuelType,
            vehicle.CurrentMileage,
            vehicle.Status);

        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }
    }
}
