using FleetManagement.Core.Services;
using Xunit;

namespace FleetManagement.Tests;

public class VehicleValidationTests
{
    [Fact]
    public void Validate_AcceptsCompleteVehicleData()
    {
        var result = VehicleRules.Validate("ABC-123", "Toyota", "Corolla", 2020, "Benzin", 65400, "Aktív");

        Assert.Null(result);
    }

    [Theory]
    [InlineData("", "Toyota", "Corolla", 2020, "Benzin", 0, "Aktív")]
    [InlineData("ABC-123", "Toyota", "Corolla", 1949, "Benzin", 0, "Aktív")]
    [InlineData("ABC-123", "Toyota", "Corolla", 2020, "Benzin", -1, "Aktív")]
    [InlineData("ABC-123", "Toyota", "Corolla", 2020, "Benzin", 0, "Ismeretlen")]
    public void Validate_RejectsInvalidVehicleData(
        string licensePlate,
        string brand,
        string model,
        int year,
        string fuelType,
        int currentMileage,
        string status)
    {
        var result = VehicleRules.Validate(licensePlate, brand, model, year, fuelType, currentMileage, status);

        Assert.NotNull(result);
    }
}
