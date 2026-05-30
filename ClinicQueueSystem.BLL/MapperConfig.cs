using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;

namespace ClinicQueueSystem.BLL
{
    public class MapperConfig
    {
        private static Mapper mapper;

        public static Mapper GetMapper()
        {
            if (mapper == null)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Department, DepartmentDTO>();
                    cfg.CreateMap<DepartmentDTO, Department>();

                    cfg.CreateMap<Doctor, DoctorDTO>();
                    cfg.CreateMap<DoctorDTO, Doctor>();

                    cfg.CreateMap<Patient, PatientDTO>();
                    cfg.CreateMap<PatientDTO, Patient>();

                    cfg.CreateMap<DoctorSchedule, DoctorScheduleDTO>();
                    cfg.CreateMap<DoctorScheduleDTO, DoctorSchedule>();

                    cfg.CreateMap<Appointment, AppointmentDTO>();
                    cfg.CreateMap<AppointmentDTO, Appointment>();

                    cfg.CreateMap<Payment, PaymentDTO>();
                    cfg.CreateMap<PaymentDTO, Payment>();

                    cfg.CreateMap<Queue, QueueDTO>();
                    cfg.CreateMap<QueueDTO, Queue>();

                    /*cfg.CreateMap<ClinicQueueSystem.DAL.EF.Tables.Queue, QueueDTO>();
                    cfg.CreateMap<QueueDTO, ClinicQueueSystem.DAL.EF.Tables.Queue>();*/

                    cfg.CreateMap<Notification, NotificationDTO>();
                    cfg.CreateMap<NotificationDTO, Notification>();

                });

                mapper = new Mapper(config);
            }

            return mapper;
        }
    }
}