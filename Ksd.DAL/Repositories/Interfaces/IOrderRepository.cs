using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        void Add(Order order);
        Order? GetById(long id);
        List<Order> GetByClient(long clientId);
        List<Order> GetByCourier(long courierId);
        List<Order> GetByStatusCode(string statusCode);

        Order? GetByIdForClient(long orderId, long clientId);
    }
}
