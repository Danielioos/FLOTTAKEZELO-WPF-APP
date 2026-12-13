namespace FleetManagement.Core.Models;

public class FuelRecord
{
    public int FuelRecordId { get; set; }
    public int VehicleId { get; set; }
    public DateTime FuelDate { get; set; }
    public decimal Liters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal TotalCost { get; set; }
    public int MileageAtFueling { get; set; }
    public string LicensePlate { get; set; } = string.Empty;

    public static decimal CalculateTotalCost(decimal liters, decimal pricePerLiter)
    {
        return decimal.Round(liters * pricePerLiter, 2, MidpointRounding.AwayFromZero);
    }
}
