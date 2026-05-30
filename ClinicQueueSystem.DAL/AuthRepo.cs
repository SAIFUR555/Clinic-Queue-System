using ClinicQueueSystem.DAL.EF;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.DAL.Repository
{
    public class AuthRepo
    {
        ClinicDbContext db;

        public AuthRepo(ClinicDbContext db)
        {
            this.db = db;
        }

        public User Login(string email, string password)
        {
            return db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public bool Register(User u)
        {
            db.Users.Add(u);
            return db.SaveChanges() > 0;
        }

        public bool IsEmailExist(string email)
        {
            return db.Users.Any(u => u.Email == email);
        }
    }
}