using DentalClinicScheduler.Core;
using DentalClinicScheduler.Models;

namespace DentalClinicScheduler.Services;

public sealed class AppointmentBook
{
    private readonly List<DentalAppointment> _appointments;

    public static int RegisteredAppointments { get; private set; }

    public event ClinicNotificationHandler? AppointmentAlert;

    public AppointmentBook()
    {
        _appointments = new List<DentalAppointment>();
    }

    public IReadOnlyList<DentalAppointment> Appointments => _appointments.AsReadOnly();

    public void Add(DentalAppointment appointment)
    {
        appointment.Schedule(appointment.StartTime);
        _appointments.Add(appointment);
        RegisteredAppointments++;
        RaiseAlertIfNeeded(appointment);
    }

    public void Complete(Guid appointmentId)
    {
        DentalAppointment? appointment = FindById(appointmentId);
        if (appointment is null)
        {
            throw new InvalidOperationException("Appointment was not found.");
        }

        appointment.Complete();
        AppointmentAlert?.Invoke(appointment, $"Completed appointment for {appointment.PatientName}.");
    }

    public DentalAppointment? FindByShortId(string value)
    {
        return _appointments.FirstOrDefault(appointment => appointment.AppointmentId.ToString("N").StartsWith(value.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public decimal CalculateTotalRevenue()
    {
        decimal total = 0m;

        foreach (DentalAppointment appointment in _appointments)
        {
            total += appointment.CalculateCost();
        }

        return total;
    }

    public IEnumerable<string> BuildPolymorphicReport()
    {
        foreach (DentalAppointment appointment in _appointments)
        {
            yield return appointment.BuildSummaryLine();
            yield return $"    Note: {appointment.BuildClinicalNote()}";
        }
    }

    public IEnumerable<DentalAppointment> GetUrgentAppointments()
    {
        return _appointments.Where(appointment => appointment.PriorityScore >= 8);
    }

    private DentalAppointment? FindById(Guid appointmentId)
    {
        return _appointments.FirstOrDefault(appointment => appointment.AppointmentId == appointmentId);
    }

    private void RaiseAlertIfNeeded(DentalAppointment appointment)
    {
        if (appointment.PriorityScore >= 8)
        {
            AppointmentAlert?.Invoke(appointment, $"Urgent dental case detected. Priority score: {appointment.PriorityScore}.");
        }

        if (appointment.CalculateCost() >= 170m)
        {
            AppointmentAlert?.Invoke(appointment, $"High cost appointment detected. Estimated cost: {appointment.CalculateCost():0.00} USD.");
        }
    }
}
