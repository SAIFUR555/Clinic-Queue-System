using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class PatientRepo
    {
        ClinicDbContext db;

        public PatientRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(Patient p)
        {
            db.Patients.Add(p);
            return db.SaveChanges() > 0;
        }

        public Patient Get(int id)
        {
            return db.Patients.Find(id);
        }

        public List<Patient> Get()
        {
            return db.Patients.ToList();
        }

        public bool Update(Patient p)
        {
            var exobj = Get(p.PatientId);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(p);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);

            if (exobj == null)
            {
                return false;
            }

            db.Patients.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}