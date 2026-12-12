using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface IContractRepository
    {
        Contract? GetByOrderId(long orderId);
        void Add(Contract contract);
    }
}
