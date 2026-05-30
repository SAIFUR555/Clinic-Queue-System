using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF;

namespace ClinicQueueSystem.BLL.Services
{
    public class ReportService
    {
        ClinicDbContext db;

        public ReportService(ClinicDbContext db)
        {
            this.db = db;
        }

        public ReportDTO GetReport()
        {
            var report = new ReportDTO();

            report.TotalDoctors = db.Doctors.Count();
            report.TotalPatients = db.Patients.Count();
            report.TotalAppointments = db.Appointments.Count();
            report.PendingAppointments = db.Appointments.Count(a => a.AppointmentStatus == "Pending");
            report.TotalPayments = db.Payments.Count();
            report.PaidPayments = db.Payments.Count(p => p.PaymentStatus == "Paid");

            return report;
        }
    }
}