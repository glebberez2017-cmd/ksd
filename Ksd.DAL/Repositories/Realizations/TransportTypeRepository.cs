using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Realizations
{
    public class TransportTypeRepository : ITransportTypeRepository
    {
        private readonly AppDbContext _context;

        public TransportTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<TransportType> GetAll()
        {
            return _context.TransportTypes.OrderBy(t => t.Name).ToList();
        }

        public TransportType? GetById(short id)
        {
            return _context.TransportTypes.Find(id);
        }

        public void Add(TransportType transportType)
        {
            _context.TransportTypes.Add(transportType);
        }

        public void Remove(TransportType transportType)
        {
            _context.TransportTypes.Remove(transportType);
        }
    }
}
