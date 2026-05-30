using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class DoctorScheduleService
    {
        DoctorScheduleRepo repo;
        Mapper mapper;

        public DoctorScheduleService(DoctorScheduleRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(DoctorScheduleDTO s)
        {
            var data = mapper.Map<DoctorSchedule>(s);
            return repo.Create(data);
        }

        public List<DoctorScheduleDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<DoctorScheduleDTO>>(data);
        }

        public DoctorScheduleDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<DoctorScheduleDTO>(data);
        }

        public bool Update(DoctorScheduleDTO s)
        {
            var data = mapper.Map<DoctorSchedule>(s);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}