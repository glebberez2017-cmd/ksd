using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Realizations
{
    internal class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _context;

        public ContractRepository(AppDbContext context)
        {
            _context = context;
        }

        public Contract? GetByOrderId(long orderId)
        {
            return _context.Contracts.FirstOrDefault(c => c.OrderId == orderId);
        }

        public void Add(Contract contract)
        {
            _context.Contracts.Add(contract);
        }
    }
}
