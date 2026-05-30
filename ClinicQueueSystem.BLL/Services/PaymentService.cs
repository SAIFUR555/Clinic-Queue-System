using AutoMapper;
using ClinicQueueSystem.BLL.DTOs;
using ClinicQueueSystem.DAL.EF.Tables;
using ClinicQueueSystem.DAL.Repository;

namespace ClinicQueueSystem.BLL.Services
{
    public class PaymentService
    {
        PaymentRepo repo;
        Mapper mapper;

        public PaymentService(PaymentRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public bool Create(PaymentDTO p)
        {
            var data = mapper.Map<Payment>(p);

            if (string.IsNullOrEmpty(data.PaymentStatus))
            {
                data.PaymentStatus = "Unpaid";
            }

            if (data.PaymentDate == null)
            {
                data.PaymentDate = DateTime.Now;
            }

            return repo.Create(data);
        }

        public List<PaymentDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<PaymentDTO>>(data);
        }

        public PaymentDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<PaymentDTO>(data);
        }

        public bool Update(PaymentDTO p)
        {
            var data = mapper.Map<Payment>(p);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        // Extra Functionality: Update payment status
        public bool UpdateStatus(int id, string status)
        {
            return repo.UpdateStatus(id, status);
        }

        // Patient wise payment list
        public List<PaymentDTO> GetByUserId(int userId)
        {
            var data = repo.GetByUserId(userId);
            return mapper.Map<List<PaymentDTO>>(data);
        }

    }
}