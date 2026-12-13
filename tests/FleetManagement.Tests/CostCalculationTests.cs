using FleetManagement.Core.Models;
using Xunit;

namespace FleetManagement.Tests;

public class CostCalculationTests
{
    [Theory]
    [InlineData(42.5, 620, 26350)]
    [InlineData(10, 599.99, 5999.90)]
    [InlineData(1.25, 600.40, 750.50)]
    public void CalculateTotalCost_ReturnsLitersTimesPricePerLiter(decimal liters, decimal pricePerLiter, decimal expected)
    {
        var result = FuelRecord.CalculateTotalCost(liters, pricePerLiter);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateTotalCost_RoundsToTwoDecimalPlaces()
    {
        var result = FuelRecord.CalculateTotalCost(1.333m, 100m);

        Assert.Equal(133.30m, result);
    }
}
