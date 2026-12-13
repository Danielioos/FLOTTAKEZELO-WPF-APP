using FleetManagement.Core.Services;
using Xunit;

namespace FleetManagement.Tests;

public class AssignmentValidationTests
{
    [Fact]
    public void ValidateCreate_AllowsPositiveVehicleAndDriverIds()
    {
        Assert.Null(AssignmentRules.ValidateCreate(vehicleId: 1, driverId: 1));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void ValidateCreate_RejectsMissingOrInvalidIds(int vehicleId, int driverId)
    {
        Assert.NotNull(AssignmentRules.ValidateCreate(vehicleId, driverId));
    }

    [Fact]
    public void ValidateDateRange_AllowsActiveAssignment()
    {
        Assert.Null(AssignmentRules.ValidateDateRange(new DateTime(2026, 1, 10), endDate: null));
    }

    [Fact]
    public void ValidateDateRange_AllowsClosureOnStartDate()
    {
        var date = new DateTime(2026, 1, 10, 15, 30, 0);

        Assert.Null(AssignmentRules.ValidateDateRange(date, date.Date));
    }

    [Fact]
    public void ValidateDateRange_RejectsEndDateBeforeStartDate()
    {
        Assert.NotNull(AssignmentRules.ValidateDateRange(
            new DateTime(2026, 1, 11),
            new DateTime(2026, 1, 10)));
    }
}
