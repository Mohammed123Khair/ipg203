using DentalClinicScheduler.Models;

namespace DentalClinicScheduler.Services;

public static class ClinicSeeder
{
    public static void LoadSampleData(AppointmentBook book)
    {
        DateTime day = DateTime.Today.AddDays(1);

        book.Add(new CheckupAppointment("Rami Haddad", "0991234567", day.AddHours(9), true));
        book.Add(new RootCanalAppointment("Lina Saad", "0944443332", day.AddHours(11), 3, true));
        book.Add(new SurgicalExtractionAppointment("Omar Nasser", "0933322211", day.AddHours(14), true, true));
    }
}
