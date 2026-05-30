using System;
using System.Collections.Generic;

namespace ClinicQueueSystem.DAL.EF.Tables;

public partial class Queue
{
    public int QueueId { get; set; }

    public int AppointmentId { get; set; }

    public int TokenNumber { get; set; }

    public string QueueStatus { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;
}
