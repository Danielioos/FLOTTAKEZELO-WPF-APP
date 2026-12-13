namespace FleetManagement.Core.Services;

public static class VehicleRules
{
    public static string? Validate(
        string licensePlate,
        string brand,
        string model,
        int year,
        string fuelType,
        int currentMileage,
        string status)
    {
        if (string.IsNullOrWhiteSpace(licensePlate) || licensePlate.Trim().Length > 20)
        {
            return "A rendszám kötelező, és legfeljebb 20 karakter lehet.";
        }

        if (string.IsNullOrWhiteSpace(brand) || brand.Trim().Length > 50)
        {
            return "A márka kötelező, és legfeljebb 50 karakter lehet.";
        }

        if (string.IsNullOrWhiteSpace(model) || model.Trim().Length > 50)
        {
            return "A típus kötelező, és legfeljebb 50 karakter lehet.";
        }

        if (year < 1950 || year > 2100)
        {
            return "Az évjárat 1950 és 2100 közötti egész szám legyen.";
        }

        if (string.IsNullOrWhiteSpace(fuelType) || fuelType.Trim().Length > 30)
        {
            return "Az üzemanyag típusa kötelező, és legfeljebb 30 karakter lehet.";
        }

        if (currentMileage < 0)
        {
            return "A kilométeróra-állás nem lehet negatív.";
        }

        if (status is not ("Aktív" or "Szervizben" or "Inaktív"))
        {
            return "Érvénytelen járműállapot.";
        }

        return null;
    }
}
