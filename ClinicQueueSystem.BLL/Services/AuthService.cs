using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class AuthService
    {
        AuthRepo repo;

        public AuthService(AuthRepo repo)
        {
            this.repo = repo;
        }

        public User Login(LoginDTO l)
        {
            return repo.Login(l.Email, l.Password);
        }

        public bool Register(RegisterDTO r)
        {
            if (repo.IsEmailExist(r.Email))
            {
                return false;
            }

            var user = new User()
            {
                FullName = r.FullName,
                Email = r.Email,
                Password = r.Password,
                Phone = r.Phone,
                RoleId = r.RoleId
            };

            return repo.Register(user);
        }
    }
}