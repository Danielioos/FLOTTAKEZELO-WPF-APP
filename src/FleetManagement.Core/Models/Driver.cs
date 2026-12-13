namespace FleetManagement.Core.Models;

public class Driver
{
    public int DriverId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
}
