using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class DoctorScheduleRepo
    {
        ClinicDbContext db;

        public DoctorScheduleRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(DoctorSchedule s)
        {
            db.DoctorSchedules.Add(s);
            return db.SaveChanges() > 0;
        }

        public DoctorSchedule Get(int id)
        {
            return db.DoctorSchedules.Find(id);
        }

        public List<DoctorSchedule> Get()
        {
            return db.DoctorSchedules.ToList();
        }

        public bool Update(DoctorSchedule s)
        {
            var exobj = Get(s.ScheduleId);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(s);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);

            if (exobj == null)
            {
                return false;
            }

            db.DoctorSchedules.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}