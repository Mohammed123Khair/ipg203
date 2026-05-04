namespace DentalClinicScheduler.Models;

public sealed class RootCanalAppointment : DentalAppointment
{
    private int _canalCount;
    private bool _hasSeverePain;

    public override string OperationCode => "RTC";
    public override string TreatmentName => "Root Canal Treatment";
    public override int DurationMinutes => 75 + (_canalCount * 10);
    public override int PriorityScore => _hasSeverePain ? 9 : 6;

    public int CanalCount
    {
        get => _canalCount;
        set
        {
            if (value < 1 || value > 4)
            {
                throw new ArgumentException("Canal count must be between 1 and 4.");
            }

            _canalCount = value;
        }
    }

    public bool HasSeverePain
    {
        get => _hasSeverePain;
        set => _hasSeverePain = value;
    }

    public RootCanalAppointment(string patientName, string phoneNumber, DateTime startTime, int canalCount, bool hasSeverePain)
        : base(patientName, phoneNumber, startTime, 80m)
    {
        CanalCount = canalCount;
        _hasSeverePain = hasSeverePain;
    }

    public override decimal CalculateCost()
    {
        return BaseFee + (_canalCount * 25m) + (_hasSeverePain ? 20m : 0m);
    }

    public override string BuildClinicalNote()
    {
        return _hasSeverePain ? $"Root canal with {_canalCount} canal(s), urgent pain control." : $"Root canal with {_canalCount} canal(s), regular priority.";
    }
}
