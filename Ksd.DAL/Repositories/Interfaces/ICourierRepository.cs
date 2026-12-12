using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface ICourierRepository
    {
        Courier? GetById(long userId);
        List<Courier> GetAll();
        List<Courier> GetAvailable();
        void Add(Courier courier);
    }
}
