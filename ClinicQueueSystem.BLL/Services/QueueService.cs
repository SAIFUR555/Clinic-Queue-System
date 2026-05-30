using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class QueueService
    {
        QueueRepo repo;
        Mapper mapper;

        public QueueService(QueueRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(QueueDTO q)
        {
            var data = mapper.Map<ClinicQueueSystem.DAL.EF.Tables.Queue>(q);
            return repo.Create(data);
        }

        public List<QueueDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<QueueDTO>>(data);
        }

        public QueueDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<QueueDTO>(data);
        }

        public bool Update(QueueDTO q)
        {
            var data = mapper.Map<ClinicQueueSystem.DAL.EF.Tables.Queue>(q);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        // Update queue status
        public bool UpdateStatus(int id, string status)
        {
            return repo.UpdateStatus(id, status);
        }
    }
}