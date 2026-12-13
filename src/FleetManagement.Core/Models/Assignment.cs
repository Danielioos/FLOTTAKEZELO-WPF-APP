namespace FleetManagement.Core.Models;

public class Assignment
{
    public int AssignmentId { get; set; }
    public int VehicleId { get; set; }
    public int DriverId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string Status => EndDate.HasValue ? "Lezárt" : "Aktív";
}
