using FleetManagement.Core.Services;
using Xunit;

namespace FleetManagement.Tests;

public class DriverValidationTests
{
    [Fact]
    public void Validate_AcceptsCompleteDriverData()
    {
        var result = DriverRules.Validate("Kovács Anna", "AB123456", "+36 30 123 4567", "anna@example.com");

        Assert.Null(result);
    }

    [Theory]
    [InlineData("", "AB123456", "anna@example.com")]
    [InlineData("Kovács Anna", "", "anna@example.com")]
    [InlineData("Kovács Anna", "AB123456", "annaexample.com")]
    public void Validate_RejectsMissingOrInvalidRequiredData(string name, string licenseNumber, string email)
    {
        var result = DriverRules.Validate(name, licenseNumber, null, email);

        Assert.NotNull(result);
    }

    [Fact]
    public void Validate_AcceptsEmptyOptionalContactData()
    {
        var result = DriverRules.Validate("Kovács Anna", "AB123456", null, null);

        Assert.Null(result);
    }
}
