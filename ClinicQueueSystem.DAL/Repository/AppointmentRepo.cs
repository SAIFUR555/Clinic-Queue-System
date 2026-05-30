using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class AppointmentRepo
    {
        ClinicDbContext db;

        public AppointmentRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(Appointment a)
        {
            db.Appointments.Add(a);
            return db.SaveChanges() > 0;
        }

        public Appointment Get(int id)
        {
            return db.Appointments.Find(id);
        }

        public List<Appointment> Get()
        {
            return db.Appointments.ToList();
        }

        //Search appointment by status
        public List<Appointment> Search(string status)
        {
            return db.Appointments
                     .Where(a => a.AppointmentStatus.Contains(status))
                     .ToList();
        }

        public bool Update(Appointment a)
        {
            var exobj = Get(a.AppointmentId);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(a);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);

            if (exobj == null)
            {
                return false;
            }

            db.Appointments.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}