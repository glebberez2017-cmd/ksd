using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Realizations
{
    public class OrderStatusRepository : IOrderStatusRepository
    {
        private readonly AppDbContext _context;

        public OrderStatusRepository(AppDbContext context)
        {
            _context = context;
        }

        public OrderStatus? GetByCode(string code)
        {
            return _context.OrderStatuses.FirstOrDefault(s => s.Code == code);
        }

        public List<OrderStatus> GetAll()
        {
            return _context.OrderStatuses.OrderBy(s=>s.Id).ToList();
        }
    }
}
