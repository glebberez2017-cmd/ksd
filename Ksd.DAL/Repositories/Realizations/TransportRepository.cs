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
    public class TransportRepository : ITransportRepository
    {
        private readonly AppDbContext _context;

        public TransportRepository(AppDbContext context)
        {
            _context = context;
        }
        public Transport? GetById(long id)
        {
            return _context.Transports.Include(t => t.TransportType).FirstOrDefault(t => t.Id == id);
        }

        public List<Transport> GetAll()
        {
            return _context.Transports.Include(t => t.TransportType).OrderBy(t => t.PlateNumber).ToList();
        }
        public void Add(Transport transport)
        {
            _context.Transports.Add(transport);
        }

        public void Remove(Transport transport)
        {
            _context.Transports.Remove(transport);
        }
    }
}
