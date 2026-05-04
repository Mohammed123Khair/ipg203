namespace DentalClinicScheduler.Contracts;

public interface IClinicOperation
{
    Guid AppointmentId { get; }
    string PatientName { get; }
    string OperationCode { get; }
    void Schedule(DateTime startTime);
    decimal CalculateCost();
    string BuildSummaryLine();
}
