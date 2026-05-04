namespace DentalClinicScheduler.Models;

public sealed class CheckupAppointment : DentalAppointment
{
    private bool _needsXray;

    public override string OperationCode => "CHK";
    public override string TreatmentName => "Dental Checkup";
    public override int DurationMinutes => _needsXray ? 45 : 30;
    public override int PriorityScore => _needsXray ? 4 : 2;

    public bool NeedsXray
    {
        get => _needsXray;
        set => _needsXray = value;
    }

    public CheckupAppointment(string patientName, string phoneNumber, DateTime startTime, bool needsXray)
        : base(patientName, phoneNumber, startTime, 25m)
    {
        _needsXray = needsXray;
    }

    public override decimal CalculateCost()
    {
        return BaseFee + (_needsXray ? 15m : 0m);
    }

    public override string BuildClinicalNote()
    {
        return _needsXray ? "Routine examination with x-ray request." : "Routine examination without imaging.";
    }
}
