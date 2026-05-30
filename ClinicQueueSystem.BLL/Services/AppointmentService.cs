using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class AppointmentService
    {
        AppointmentRepo repo;
        Mapper mapper;


        //Search appointment by status
        public List<AppointmentDTO> Search(string status)
        {
            var data = repo.Search(status);
            return mapper.Map<List<AppointmentDTO>>(data);
        }

        public AppointmentService(AppointmentRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(AppointmentDTO a)
        {
            var data = mapper.Map<Appointment>(a);

            if (string.IsNullOrEmpty(data.AppointmentStatus))
            {
                data.AppointmentStatus = "Pending";
            }

            return repo.Create(data);
        }

        public List<AppointmentDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<AppointmentDTO>>(data);
        }

        public AppointmentDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<AppointmentDTO>(data);
        }

        public bool Update(AppointmentDTO a)
        {
            var data = mapper.Map<Appointment>(a);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}