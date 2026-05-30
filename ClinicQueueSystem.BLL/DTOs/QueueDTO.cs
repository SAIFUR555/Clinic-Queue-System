namespace ClinicQueueSystem.BLL.DTOs
{
    public class QueueDTO
    {
        public int QueueId { get; set; }

        public int AppointmentId { get; set; }

        public int TokenNumber { get; set; }

        public string QueueStatus { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}