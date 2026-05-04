using DentalClinicScheduler.Models;

namespace DentalClinicScheduler.Services;

public sealed class ClinicNotificationCenter
{
    private readonly List<string> _messages;

    public ClinicNotificationCenter()
    {
        _messages = new List<string>();
    }

    public IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public void HandleAppointmentAlert(DentalAppointment appointment, string message)
    {
        string shortId = appointment.AppointmentId.ToString("N")[..8];
        _messages.Add($"[{DateTime.Now:HH:mm:ss}] {shortId} - {message}");
    }

    public void PrintMessages()
    {
        if (_messages.Count == 0)
        {
            Console.WriteLine("No notifications yet.");
            return;
        }

        foreach (string message in _messages)
        {
            Console.WriteLine(message);
        }
    }
}
