namespace DentalClinicScheduler.Utilities;

public static class ClinicValidator
{
    public static bool IsValidName(string? value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.Trim().Length >= 3;
    }

    public static bool IsValidPhoneNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length >= 8 && digits.Length <= 15;
    }

    public static bool IsValidAppointmentTime(DateTime value)
    {
        TimeSpan start = new(8, 0, 0);
        TimeSpan end = new(18, 0, 0);
        return value.TimeOfDay >= start && value.TimeOfDay <= end;
    }

    public static bool IsYes(string? value)
    {
        return string.Equals(value?.Trim(), "y", StringComparison.OrdinalIgnoreCase) || string.Equals(value?.Trim(), "yes", StringComparison.OrdinalIgnoreCase);
    }
}
