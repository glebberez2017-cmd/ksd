using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ksd.DAL.Repositories.Realizations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public Order? GetById(long id)
        {
            return Query().FirstOrDefault(o => o.Id == id);
        }

        public List<Order> GetByClient(long clientId)
        {
            return Query().Where(o => o.ClientId == clientId).OrderByDescending(o => o.CreatedAt) .ToList();
        }

        public List<Order> GetByCourier(long courierId)
        {
            return Query().Where(o => o.CourierId == courierId).OrderByDescending(o => o.CreatedAt) .ToList();
        }

        public List<Order> GetByStatusCode(string statusCode)
        {
            return Query().Where(o => o.Status.Code == statusCode).OrderBy(o => o.CreatedAt).ToList();
        }

        private IQueryable<Order> Query()
        {
            return _context.Orders .Include(o => o.Status) .Include(o => o.Client).ThenInclude(c => c.User).Include(o => o.Courier).ThenInclude(c => c!.User).Include(o => o.Transport).ThenInclude(t=>t.TransportType) .Include(o => o.Lines).ThenInclude(l => l.CargoType).Include(o => o.Contract);
        }

        public Order? GetByIdForClient(long orderId, long userId)
        {
            return _context.Orders
                .Include(o => o.Status)
                .Include(o => o.Lines)
                .ThenInclude(l => l.CargoType)
                .FirstOrDefault(o => o.Id == orderId && o.ClientId == userId);
        }
    }
}
