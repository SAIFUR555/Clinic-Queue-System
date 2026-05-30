using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class PatientService
    {
        PatientRepo repo;
        Mapper mapper;

        public PatientService(PatientRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(PatientDTO p)
        {
            var data = mapper.Map<Patient>(p);
            return repo.Create(data);
        }

        public List<PatientDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<PatientDTO>>(data);
        }

        public PatientDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<PatientDTO>(data);
        }

        public bool Update(PatientDTO p)
        {
            var data = mapper.Map<Patient>(p);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}