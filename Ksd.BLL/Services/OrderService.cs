using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;
using Ksd.DAL;

namespace Ksd.BLL.Services
{
    public class OrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<OrderListItemDto> GetForClient(long clientId)
        {
            return _uow.Orders.GetByClient(clientId).Select(order => new OrderListItemDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                StatusName = order.Status.Name,
                DeliveryAddress = order.DeliveryAddress ?? "",
                TotalSum = order.TotalSum,
                StatusCode = order.Status.Code,
            })
            .ToList();
        }

        public string? Cancel(long orderId, long clientId) { 
        var order=_uow.Orders.GetById(orderId);
            if (order == null || order.ClientId != clientId)
                return "Заказ не найден.";

            if (order.Status.Code != "new")
                return "Отменить можно только новый заказ.";

            var status = _uow.OrderStatuses.GetByCode("cancelled");
            if (status == null)
                return "В базе нет статуса отмены";

            order.Status = status;
            _uow.SaveChanges();
            return null;
        }
    }
}
