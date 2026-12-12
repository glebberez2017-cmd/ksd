using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface ITransportRepository
    {
        Transport? GetById(long id);
        List<Transport> GetAll();
        void Add(Transport transport);
        void Remove(Transport transport);
    }
}
