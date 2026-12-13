namespace FleetManagement.Core.Services;

public static class DriverRules
{
    public static string? Validate(string name, string licenseNumber, string? phone, string? email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "A sofőr neve kötelező.";
        }

        if (name.Trim().Length > 100)
        {
            return "A sofőr neve legfeljebb 100 karakter lehet.";
        }

        if (string.IsNullOrWhiteSpace(licenseNumber))
        {
            return "A jogosítványszám kötelező.";
        }

        if (licenseNumber.Trim().Length > 50)
        {
            return "A jogosítványszám legfeljebb 50 karakter lehet.";
        }

        if (!string.IsNullOrWhiteSpace(phone) && phone.Trim().Length > 30)
        {
            return "A telefonszám legfeljebb 30 karakter lehet.";
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.Length > 254)
            {
                return "Az e-mail-cím legfeljebb 254 karakter lehet.";
            }

            if (!trimmedEmail.Contains('@') || trimmedEmail.StartsWith('@') || trimmedEmail.EndsWith('@'))
            {
                return "Az e-mail-cím formátuma nem megfelelő.";
            }
        }

        return null;
    }
}
