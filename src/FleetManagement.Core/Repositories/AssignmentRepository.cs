using FleetManagement.Core.Data;
using FleetManagement.Core.Models;
using FleetManagement.Core.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FleetManagement.Core.Repositories;

public class AssignmentRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public AssignmentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Assignment> GetAll()
    {
        var assignments = new List<Assignment>();
        const string sql = @"
            SELECT a.AssignmentId, a.VehicleId, a.DriverId, a.StartDate, a.EndDate,
                   v.LicensePlate, d.Name
            FROM dbo.Assignments AS a
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = a.VehicleId
            INNER JOIN dbo.Drivers AS d ON d.DriverId = a.DriverId
            ORDER BY a.StartDate DESC;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            assignments.Add(new Assignment
            {
                AssignmentId = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                DriverId = reader.GetInt32(2),
                StartDate = reader.GetDateTime(3),
                EndDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                LicensePlate = reader.GetString(5),
                DriverName = reader.GetString(6)
            });
        }

        return assignments;
    }

    public List<Assignment> GetActive()
    {
        var assignments = new List<Assignment>();
        const string sql = @"
            SELECT a.AssignmentId, a.VehicleId, a.DriverId, a.StartDate, a.EndDate,
                   v.LicensePlate, d.Name
            FROM dbo.Assignments AS a
            INNER JOIN dbo.Vehicles AS v ON v.VehicleId = a.VehicleId
            INNER JOIN dbo.Drivers AS d ON d.DriverId = a.DriverId
            WHERE a.EndDate IS NULL
            ORDER BY a.StartDate DESC;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            assignments.Add(new Assignment
            {
                AssignmentId = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                DriverId = reader.GetInt32(2),
                StartDate = reader.GetDateTime(3),
                EndDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                LicensePlate = reader.GetString(5),
                DriverName = reader.GetString(6)
            });
        }

        return assignments;
    }

    public List<VehicleOption> GetAvailableVehicles()
    {
        const string sql = @"
            SELECT v.VehicleId, v.LicensePlate
            FROM dbo.Vehicles AS v
            WHERE v.[Status] = N'Aktív'
              AND NOT EXISTS
                  (SELECT 1 FROM dbo.Assignments AS a
                   WHERE a.VehicleId = v.VehicleId AND a.EndDate IS NULL)
            ORDER BY v.LicensePlate;";

        var vehicles = new List<VehicleOption>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehicles.Add(new VehicleOption
            {
                VehicleId = reader.GetInt32(0),
                LicensePlate = reader.GetString(1)
            });
        }
        return vehicles;
    }

    public List<Driver> GetAvailableDrivers()
    {
        const string sql = @"
            SELECT d.DriverId, d.Name
            FROM dbo.Drivers AS d
            WHERE NOT EXISTS
                  (SELECT 1 FROM dbo.Assignments AS a
                   WHERE a.DriverId = d.DriverId AND a.EndDate IS NULL)
            ORDER BY d.Name;";

        var drivers = new List<Driver>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            drivers.Add(new Driver
            {
                DriverId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }
        return drivers;
    }

    public void Add(int vehicleId, int driverId, DateTime startDate)
    {
        var validationError = AssignmentRules.ValidateCreate(vehicleId, driverId);
        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "INSERT INTO dbo.Assignments (VehicleId, DriverId, StartDate) VALUES (@VehicleId, @DriverId, @StartDate);",
            connection);
        command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
        command.Parameters.Add("@DriverId", SqlDbType.Int).Value = driverId;
        command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public bool Close(int assignmentId, DateTime startDate, DateTime endDate)
    {
        var validationError = AssignmentRules.ValidateDateRange(startDate, endDate);
        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "UPDATE dbo.Assignments SET EndDate = @EndDate WHERE AssignmentId = @AssignmentId AND EndDate IS NULL AND StartDate <= @EndDate;",
            connection);
        command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Date;
        command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;
        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }
}

public class VehicleOption
{
    public int VehicleId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public override string ToString() => LicensePlate;
}
