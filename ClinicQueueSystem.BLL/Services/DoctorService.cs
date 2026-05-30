using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class DoctorService
    {
        DoctorRepo repo;
        Mapper mapper;

        public DoctorService(DoctorRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(DoctorDTO d)
        {
            var data = mapper.Map<Doctor>(d);
            return repo.Create(data);
        }

        public List<DoctorDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<DoctorDTO>>(data);
        }

        public DoctorDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<DoctorDTO>(data);
        }

        public bool Update(DoctorDTO d)
        {
            var data = mapper.Map<Doctor>(d);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}