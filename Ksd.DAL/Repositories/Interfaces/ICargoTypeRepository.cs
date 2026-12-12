using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface ICargoTypeRepository
    {
        List<CargoType> GetAll();
        CargoType? GetById(short id);
        void Add(CargoType cargoType);
        void Remove(CargoType cargoType);

    }
}
