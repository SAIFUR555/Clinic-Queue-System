namespace ClinicQueueSystem.BLL.DTOs
{
    public class DoctorScheduleDTO
    {
        public int ScheduleId { get; set; }

        public int DoctorId { get; set; }

        public string AvailableDay { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int MaxPatients { get; set; }
    }
}