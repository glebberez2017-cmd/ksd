using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Realizations
{
    public class CargoTypeRepository :ICargoTypeRepository
    {
        private readonly AppDbContext _context;

        public CargoTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<CargoType> GetAll()
        {
            return _context.CargoTypes.OrderBy(c=>c.Name).ToList();
        }

        public CargoType? GetById(short id)
        {
            return _context.CargoTypes.Find(id);
        }

        public void Add(CargoType cargoType)
        {
            _context.CargoTypes.Add(cargoType);
        }

        public void Remove(CargoType cargoType)
        {
            _context.CargoTypes.Remove(cargoType);
        }
    }
}
