using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class NotificationRepo
    {
        ClinicDbContext db;

        public NotificationRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(Notification n)
        {
            db.Notifications.Add(n);
            return db.SaveChanges() > 0;
        }

        public Notification Get(int id)
        {
            return db.Notifications.Find(id);
        }

        public List<Notification> Get()
        {
            return db.Notifications.ToList();
        }

        // User wise notification list
        public List<Notification> GetByUserId(int userId)
        {
            return db.Notifications
                     .Where(n => n.UserId == userId)
                     .ToList();
        }

        public bool Update(Notification n)
        {
            var exobj = Get(n.NotificationId);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(n);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);

            if (exobj == null)
            {
                return false;
            }

            db.Notifications.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}