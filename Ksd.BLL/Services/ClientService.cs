using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.DAL;


namespace Ksd.BLL.Services
{
    public class ClientService
    {
        private readonly IUnitOfWork _uow;

        public ClientService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public ClientProfileDto? GetProfile(long userId)
        {
            RecalculateDiscount(userId);
            var client = _uow.Clients.GetById(userId);
            if (client == null)
            {
                return null;
            }

            return new ClientProfileDto
            {
                FullName = client.User.Fullname,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
                DiscountPercent = client.DiscountPercent,
                DeliveredCount = CountDelivered(userId)
            };
        }

        public string? UpdateProfile(long userId, ClientProfileDto dto) {
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                return "Укажите ФИО";
            }

            var client=_uow.Clients.GetById(userId);
            if (client == null) {
                return "Клиент не найден";
            }

            client.User.Fullname = dto.FullName.Trim();
            client.Phone = dto.Phone.Trim();
            client.Email = dto.Email.Trim();
            client.Address = dto.Address.Trim();
            _uow.SaveChanges();
            return null;
        }

        public int CountDelivered(long userId) { 
        return _uow.Orders.GetByStatusCode(StatusMap.ToCode(OrderStatus.Delivered)).Count(o=>o.ClientId==userId);
        }
        public static decimal DiscountFor(int delivered) => delivered switch
        {
            >= 150 => 50,
            >= 100 => 40,
            >= 80 => 30,
            >= 60 => 20,
            >= 40 => 15,
            >= 20 => 10,
            >= 10 => 5,
            _ => 0
        };

        public decimal RecalculateDiscount(long userId) { 
        var client=_uow.Clients.GetById(userId);
            if (client == null)
            {
                return 0;
            }

            var percent = DiscountFor(CountDelivered(userId));
            if (client.DiscountPercent != percent)
            {
                client.DiscountPercent = percent;
                _uow.SaveChanges();
            }

            return percent;
        }

    }
}
