namespace FleetManagement.Core.Models;

public class MaintenanceRecord
{
    public int MaintenanceId { get; set; }
    public int VehicleId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public int MileageAtService { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleSummary { get; set; } = string.Empty;
}
