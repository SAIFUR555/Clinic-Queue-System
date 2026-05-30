using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class NotificationService
    {
        NotificationRepo repo;
        Mapper mapper;

        public NotificationService(NotificationRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(NotificationDTO n)
        {
            var data = mapper.Map<Notification>(n);
            return repo.Create(data);
        }

        public List<NotificationDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<NotificationDTO>>(data);
        }

        // User wise notification list
        public List<NotificationDTO> GetByUserId(int userId)
        {
            var data = repo.GetByUserId(userId);
            return mapper.Map<List<NotificationDTO>>(data);
        }

        public NotificationDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<NotificationDTO>(data);
        }

        public bool Update(NotificationDTO n)
        {
            var data = mapper.Map<Notification>(n);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}