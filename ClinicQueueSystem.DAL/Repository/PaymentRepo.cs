using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class PaymentRepo
    {
        ClinicDbContext db;

        public PaymentRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(Payment p)
        {
            db.Payments.Add(p);
            return db.SaveChanges() > 0;
        }

        public Payment Get(int id)
        {
            return db.Payments.Find(id);
        }

        public List<Payment> Get()
        {
            return db.Payments.ToList();
        }



        public bool Update(Payment p)
        {
            var exobj = Get(p.PaymentId);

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

            db.Payments.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        // Update payment status
        public bool UpdateStatus(int id, string status)
        {
            var payment = Get(id);

            if (payment == null)
            {
                return false;
            }

            payment.PaymentStatus = status;
            return db.SaveChanges() > 0;
        }

        // Patient wise payment list
        public List<Payment> GetByUserId(int userId)
        {
            return db.Payments
                     .Where(p => p.Appointment.Patient.UserId == userId)
                     .ToList();
        }
    }
}