using DentalClinicScheduler.Contracts;
using DentalClinicScheduler.Core;
using DentalClinicScheduler.Utilities;

namespace DentalClinicScheduler.Models;

public abstract class DentalAppointment : IClinicOperation
{
    private readonly Guid _appointmentId;
    private string _patientName;
    private string _phoneNumber;
    private DateTime _startTime;
    private AppointmentStatus _status;
    private decimal _baseFee;

    public static int TotalAppointmentsCreated { get; private set; }

    public Guid AppointmentId => _appointmentId;

    public string PatientName
    {
        get => _patientName;
        set
        {
            if (!ClinicValidator.IsValidName(value))
            {
                throw new ArgumentException("Patient name must contain at least three letters.");
            }

            _patientName = value.Trim();
        }
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (!ClinicValidator.IsValidPhoneNumber(value))
            {
                throw new ArgumentException("Phone number must contain between 8 and 15 digits.");
            }

            _phoneNumber = value.Trim();
        }
    }

    public DateTime StartTime
    {
        get => _startTime;
        private set
        {
            if (!ClinicValidator.IsValidAppointmentTime(value))
            {
                throw new ArgumentException("Appointment time must be between 08:00 and 18:00.");
            }

            _startTime = value;
        }
    }

    public AppointmentStatus Status => _status;

    public decimal BaseFee
    {
        get => _baseFee;
        protected set
        {
            if (value < 0)
            {
                throw new ArgumentException("Base fee cannot be negative.");
            }

            _baseFee = value;
        }
    }

    public abstract string OperationCode { get; }
    public abstract string TreatmentName { get; }
    public abstract int DurationMinutes { get; }
    public abstract int PriorityScore { get; }

    protected DentalAppointment(string patientName, string phoneNumber, DateTime startTime, decimal baseFee)
    {
        _appointmentId = Guid.NewGuid();
        _patientName = string.Empty;
        _phoneNumber = string.Empty;
        _startTime = DateTime.Today.AddHours(8);
        _status = AppointmentStatus.Draft;
        PatientName = patientName;
        PhoneNumber = phoneNumber;
        StartTime = startTime;
        BaseFee = baseFee;
        TotalAppointmentsCreated++;
    }

    public void Schedule(DateTime startTime)
    {
        StartTime = startTime;
        _status = AppointmentStatus.Scheduled;
    }

    public void Complete()
    {
        _status = AppointmentStatus.Completed;
    }

    public void Cancel()
    {
        _status = AppointmentStatus.Cancelled;
    }

    public abstract decimal CalculateCost();

    public abstract string BuildClinicalNote();

    public virtual string BuildSummaryLine()
    {
        return $"{OperationCode} | {PatientName} | {TreatmentName} | {StartTime:yyyy-MM-dd HH:mm} | {DurationMinutes} min | {CalculateCost():0.00} USD | {Status}";
    }
}
