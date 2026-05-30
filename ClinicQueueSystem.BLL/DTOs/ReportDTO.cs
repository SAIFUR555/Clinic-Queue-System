namespace ClinicQueueSystem.BLL.DTOs
{
    public class ReportDTO
    {
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public int TotalAppointments { get; set; }
        public int PendingAppointments { get; set; }
        public int TotalPayments { get; set; }
        public int PaidPayments { get; set; }
    }
}