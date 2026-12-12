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
    public class CourierRepository : ICourierRepository
    {
        private readonly AppDbContext _context;

        public CourierRepository(AppDbContext context) { 
        _context = context;
        }

        public Courier? GetById(long userId) {
            return _context.Couriers.Include(c => c.User).OrderBy(c => c.User.Fullname).FirstOrDefault(c=>c.UserId==userId);
        }

        public List<Courier> GetAll()
        {
            return _context.Couriers.Include(c=>c.User).OrderBy(c=>c.User.Fullname).ToList();
        }

        public List<Courier> GetAvailable() {
            return _context.Couriers.Include(c => c.User).Where(c => c.Available && c.User.Active).OrderBy(c => c.User.Fullname).ToList();
        }

        public void Add(Courier courier) { 
        _context.Couriers.Add(courier);
        }
    }
}
