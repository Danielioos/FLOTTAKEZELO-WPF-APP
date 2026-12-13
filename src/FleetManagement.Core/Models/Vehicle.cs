namespace FleetManagement.Core.Models;

public class Vehicle
{
    public int VehicleId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string FuelType { get; set; } = string.Empty;
    public int CurrentMileage { get; set; }
    public string Status { get; set; } = "Aktív";
}
