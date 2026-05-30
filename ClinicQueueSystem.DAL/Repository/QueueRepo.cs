using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class QueueRepo
    {
        ClinicDbContext db;

        public QueueRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public bool Create(Queue q)
        {
            db.Queues.Add(q);
            return db.SaveChanges() > 0;
        }

        public Queue Get(int id)
        {
            return db.Queues.Find(id);
        }

        public List<Queue> Get()
        {
            return db.Queues.ToList();
        }

        public bool Update(Queue q)
        {
            var exobj = Get(q.QueueId);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(q);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);

            if (exobj == null)
            {
                return false;
            }

            db.Queues.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        //Update queue status
        public bool UpdateStatus(int id, string status)
        {
            var queue = Get(id);

            if (queue == null)
            {
                return false;
            }

            queue.QueueStatus = status;
            return db.SaveChanges() > 0;
        }
    }
}