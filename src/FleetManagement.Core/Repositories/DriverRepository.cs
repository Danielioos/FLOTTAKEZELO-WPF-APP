using FleetManagement.Core.Data;
using FleetManagement.Core.Models;
using FleetManagement.Core.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FleetManagement.Core.Repositories;

public class DriverRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DriverRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Driver> GetAll()
    {
        var drivers = new List<Driver>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "SELECT DriverId, Name, Phone, Email, LicenseNumber FROM dbo.Drivers ORDER BY Name;",
            connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            drivers.Add(new Driver
            {
                DriverId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                LicenseNumber = reader.GetString(4)
            });
        }

        return drivers;
    }

    public void Add(Driver driver)
    {
        ValidateDriver(driver);

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Drivers (Name, Phone, Email, LicenseNumber) VALUES (@Name, @Phone, @Email, @LicenseNumber);",
            connection);
        AddDriverParameters(command, driver);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(Driver driver)
    {
        ValidateDriver(driver);

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.Drivers SET Name = @Name, Phone = @Phone, Email = @Email, LicenseNumber = @LicenseNumber WHERE DriverId = @DriverId;",
            connection);
        AddDriverParameters(command, driver);
        command.Parameters.Add("@DriverId", SqlDbType.Int).Value = driver.DriverId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(int driverId)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "DELETE FROM dbo.Drivers WHERE DriverId = @DriverId;", connection);
        command.Parameters.Add("@DriverId", SqlDbType.Int).Value = driverId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public List<Driver> Search(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return GetAll();
        }

        var drivers = new List<Driver>();
        const string sql = """
            SELECT DriverId, Name, Phone, Email, LicenseNumber
            FROM dbo.Drivers
            WHERE Name LIKE @Search
               OR Phone LIKE @Search
               OR Email LIKE @Search
               OR LicenseNumber LIKE @Search
            ORDER BY Name;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 254).Value = $"%{searchText.Trim()}%";
        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            drivers.Add(new Driver
            {
                DriverId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                LicenseNumber = reader.GetString(4)
            });
        }

        return drivers;
    }

    private static void AddDriverParameters(SqlCommand command, Driver driver)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = driver.Name.Trim();
        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = (object?)driver.Phone?.Trim() ?? DBNull.Value;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = (object?)driver.Email?.Trim() ?? DBNull.Value;
        command.Parameters.Add("@LicenseNumber", SqlDbType.NVarChar, 50).Value = driver.LicenseNumber.Trim();
    }

    private static void ValidateDriver(Driver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);

        var validationError = DriverRules.Validate(driver.Name, driver.LicenseNumber, driver.Phone, driver.Email);
        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }
    }
}
