using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
   public interface ITransportTypeRepository
    {
        List<TransportType> GetAll();
        TransportType? GetById(short id);
        void Add(TransportType transportType);
        void Remove(TransportType transportType);
    }
}
