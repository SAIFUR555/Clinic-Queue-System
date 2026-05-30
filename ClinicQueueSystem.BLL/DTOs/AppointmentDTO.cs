namespace ClinicQueueSystem.BLL.DTOs
{
    public class AppointmentDTO
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public int ScheduleId { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public string AppointmentStatus { get; set; }

        public string ProblemDescription { get; set; }
    }
}