namespace FleetManagement.Core.Services;

public static class AssignmentRules
{
    public static string? ValidateCreate(int vehicleId, int driverId)
    {
        if (vehicleId <= 0)
        {
            return "Válassz ki egy érvényes járművet.";
        }

        if (driverId <= 0)
        {
            return "Válassz ki egy érvényes sofőrt.";
        }

        return null;
    }

    public static string? ValidateDateRange(DateTime startDate, DateTime? endDate)
    {
        return endDate.HasValue && endDate.Value.Date < startDate.Date
            ? "A lezárás dátuma nem lehet korábbi a kiosztás kezdeténél."
            : null;
    }
}
