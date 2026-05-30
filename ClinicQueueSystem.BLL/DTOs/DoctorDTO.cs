namespace ClinicQueueSystem.BLL.DTOs
{
    public class DoctorDTO
    {
        public int DoctorId { get; set; }

        public int UserId { get; set; }

        public int DepartmentId { get; set; }

        public string Qualification { get; set; }

        public string Specialization { get; set; }

        public decimal ConsultationFee { get; set; }

        public int Experience { get; set; }
    }
}