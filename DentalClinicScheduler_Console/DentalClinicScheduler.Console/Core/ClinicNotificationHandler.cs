using DentalClinicScheduler.Models;

namespace DentalClinicScheduler.Core;

public delegate void ClinicNotificationHandler(DentalAppointment appointment, string message);
