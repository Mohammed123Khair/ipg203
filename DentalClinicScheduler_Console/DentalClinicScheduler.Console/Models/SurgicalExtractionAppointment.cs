namespace DentalClinicScheduler.Models;

public sealed class SurgicalExtractionAppointment : DentalAppointment
{
    private bool _isImpactedTooth;
    private bool _requiresSutures;

    public override string OperationCode => "EXT";
    public override string TreatmentName => "Surgical Extraction";
    public override int DurationMinutes => _isImpactedTooth ? 90 : 60;
    public override int PriorityScore => _isImpactedTooth ? 10 : 7;

    public bool IsImpactedTooth
    {
        get => _isImpactedTooth;
        set => _isImpactedTooth = value;
    }

    public bool RequiresSutures
    {
        get => _requiresSutures;
        set => _requiresSutures = value;
    }

    public SurgicalExtractionAppointment(string patientName, string phoneNumber, DateTime startTime, bool isImpactedTooth, bool requiresSutures)
        : base(patientName, phoneNumber, startTime, 120m)
    {
        _isImpactedTooth = isImpactedTooth;
        _requiresSutures = requiresSutures;
    }

    public override decimal CalculateCost()
    {
        return BaseFee + (_isImpactedTooth ? 65m : 25m) + (_requiresSutures ? 30m : 0m);
    }

    public override string BuildClinicalNote()
    {
        if (_isImpactedTooth && _requiresSutures)
        {
            return "Impacted tooth extraction with sutures and post-operative follow-up.";
        }

        if (_isImpactedTooth)
        {
            return "Impacted tooth extraction without sutures.";
        }

        return _requiresSutures ? "Surgical extraction with sutures." : "Standard surgical extraction.";
    }
}
