namespace ClinicQueueSystem.BLL.DTOs
{
    public class PatientDTO
    {
        public int PatientId { get; set; }

        public int UserId { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string Address { get; set; }

        public string BloodGroup { get; set; }
    }
}