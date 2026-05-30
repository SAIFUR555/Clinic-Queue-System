using System;
using System.Collections.Generic;

namespace ClinicQueueSystem.DAL.EF.Tables;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public int ScheduleId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public string AppointmentStatus { get; set; } = null!;

    public string? ProblemDescription { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Queue> Queues { get; set; } = new List<Queue>();

    public virtual DoctorSchedule Schedule { get; set; } = null!;
}
