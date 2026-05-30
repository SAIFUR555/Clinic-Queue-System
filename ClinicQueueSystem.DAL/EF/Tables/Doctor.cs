using System;
using System.Collections.Generic;

namespace ClinicQueueSystem.DAL.EF.Tables;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }

    public int DepartmentId { get; set; }

    public string? Qualification { get; set; }

    public string? Specialization { get; set; }

    public decimal ConsultationFee { get; set; }

    public int? Experience { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public virtual User User { get; set; } = null!;
}
