using System.Text;
using DentalClinicScheduler.Models;
using DentalClinicScheduler.Services;
using DentalClinicScheduler.Utilities;

Console.OutputEncoding = Encoding.UTF8;

AppointmentBook book = new();
ClinicNotificationCenter notifications = new();
book.AppointmentAlert += notifications.HandleAppointmentAlert;
ClinicSeeder.LoadSampleData(book);

bool running = true;

while (running)
{
    PrintHeader(book);
    PrintMenu();
    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            PrintAppointments(book);
            Pause();
            break;
        case "2":
            AddAppointment(book);
            Pause();
            break;
        case "3":
            CompleteAppointment(book);
            Pause();
            break;
        case "4":
            PrintUrgentCases(book);
            Pause();
            break;
        case "5":
            notifications.PrintMessages();
            Pause();
            break;
        case "6":
            PrintStatistics(book);
            Pause();
            break;
        case "0":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid option.");
            Pause();
            break;
    }
}

static void PrintHeader(AppointmentBook book)
{
    Console.Clear();
    Console.WriteLine("====================================================");
    Console.WriteLine("          Dental Clinic Scheduler - Console         ");
    Console.WriteLine("====================================================");
    Console.WriteLine($"Appointments in current book: {book.Appointments.Count}");
    Console.WriteLine($"Created appointment objects: {DentalAppointment.TotalAppointmentsCreated}");
    Console.WriteLine($"Registered appointments: {AppointmentBook.RegisteredAppointments}");
    Console.WriteLine($"Estimated revenue: {book.CalculateTotalRevenue():0.00} USD");
    Console.WriteLine("====================================================");
}

static void PrintMenu()
{
    Console.WriteLine("1. Show all appointments");
    Console.WriteLine("2. Add appointment");
    Console.WriteLine("3. Complete appointment");
    Console.WriteLine("4. Show urgent cases");
    Console.WriteLine("5. Show notifications");
    Console.WriteLine("6. Show statistics");
    Console.WriteLine("0. Exit");
    Console.WriteLine();
}

static void PrintAppointments(AppointmentBook book)
{
    if (book.Appointments.Count == 0)
    {
        Console.WriteLine("No appointments available.");
        return;
    }

    foreach (DentalAppointment appointment in book.Appointments)
    {
        string shortId = appointment.AppointmentId.ToString("N")[..8];
        Console.WriteLine($"ID: {shortId}");
        Console.WriteLine(appointment.BuildSummaryLine());
        Console.WriteLine($"Clinical note: {appointment.BuildClinicalNote()}");
        Console.WriteLine(new string('-', 70));
    }
}

static void AddAppointment(AppointmentBook book)
{
    try
    {
        Console.WriteLine("Select treatment type:");
        Console.WriteLine("1. Checkup");
        Console.WriteLine("2. Root canal");
        Console.WriteLine("3. Surgical extraction");
        Console.Write("Type: ");
        string? type = Console.ReadLine();
        string name = ReadRequired("Patient name: ");
        string phone = ReadRequired("Phone number: ");
        DateTime time = ReadAppointmentTime();
        DentalAppointment appointment = CreateAppointment(type, name, phone, time);
        book.Add(appointment);
        Console.WriteLine("Appointment added successfully.");
        Console.WriteLine(appointment.BuildSummaryLine());
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Operation failed: {ex.Message}");
    }
}

static DentalAppointment CreateAppointment(string? type, string name, string phone, DateTime time)
{
    return type switch
    {
        "1" => new CheckupAppointment(name, phone, time, AskYesNo("Need x-ray? y/n: ")),
        "2" => new RootCanalAppointment(name, phone, time, ReadInt("Canal count 1-4: ", 1, 4), AskYesNo("Severe pain? y/n: ")),
        "3" => new SurgicalExtractionAppointment(name, phone, time, AskYesNo("Impacted tooth? y/n: "), AskYesNo("Requires sutures? y/n: ")),
        _ => throw new InvalidOperationException("Unknown treatment type.")
    };
}

static void CompleteAppointment(AppointmentBook book)
{
    Console.Write("Enter first 8 characters of appointment ID: ");
    string? shortId = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(shortId))
    {
        Console.WriteLine("ID is required.");
        return;
    }

    DentalAppointment? appointment = book.FindByShortId(shortId);

    if (appointment is null)
    {
        Console.WriteLine("Appointment was not found.");
        return;
    }

    book.Complete(appointment.AppointmentId);
    Console.WriteLine("Appointment completed.");
}

static void PrintUrgentCases(AppointmentBook book)
{
    List<DentalAppointment> urgent = book.GetUrgentAppointments().ToList();

    if (urgent.Count == 0)
    {
        Console.WriteLine("No urgent cases.");
        return;
    }

    foreach (DentalAppointment appointment in urgent)
    {
        Console.WriteLine($"{appointment.PatientName} | {appointment.TreatmentName} | Priority {appointment.PriorityScore} | {appointment.CalculateCost():0.00} USD");
    }
}

static void PrintStatistics(AppointmentBook book)
{
    Console.WriteLine($"Total appointments: {book.Appointments.Count}");
    Console.WriteLine($"Urgent appointments: {book.GetUrgentAppointments().Count()}");
    Console.WriteLine($"Estimated revenue: {book.CalculateTotalRevenue():0.00} USD");
    Console.WriteLine($"Created appointment objects: {DentalAppointment.TotalAppointmentsCreated}");
    Console.WriteLine($"Registered appointments: {AppointmentBook.RegisteredAppointments}");
}

static string ReadRequired(string label)
{
    Console.Write(label);
    string? value = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException("Value is required.");
    }

    return value.Trim();
}

static DateTime ReadAppointmentTime()
{
    Console.Write("Appointment date and time yyyy-MM-dd HH:mm: ");
    string? value = Console.ReadLine();

    if (!DateTime.TryParse(value, out DateTime time))
    {
        throw new InvalidOperationException("Invalid date format.");
    }

    if (!ClinicValidator.IsValidAppointmentTime(time))
    {
        throw new InvalidOperationException("Appointment must be between 08:00 and 18:00.");
    }

    return time;
}

static int ReadInt(string label, int min, int max)
{
    Console.Write(label);
    string? value = Console.ReadLine();

    if (!int.TryParse(value, out int number) || number < min || number > max)
    {
        throw new InvalidOperationException($"Number must be between {min} and {max}.");
    }

    return number;
}

static bool AskYesNo(string label)
{
    Console.Write(label);
    return ClinicValidator.IsYes(Console.ReadLine());
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Press Enter to continue...");
    Console.ReadLine();
}
