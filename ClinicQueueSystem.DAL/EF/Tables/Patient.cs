using System;
using System.Collections.Generic;

namespace ClinicQueueSystem.DAL.EF.Tables;

public partial class Patient
{
    public int PatientId { get; set; }

    public int UserId { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? BloodGroup { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual User User { get; set; } = null!;
}
