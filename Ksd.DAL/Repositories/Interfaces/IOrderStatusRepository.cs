using Ksd.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface IOrderStatusRepository
    {
        OrderStatus? GetByCode(string code);
        List<OrderStatus> GetAll();
    }
}
