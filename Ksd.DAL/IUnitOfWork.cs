using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Repositories.Interfaces;

namespace Ksd.DAL
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IClientRepository Clients { get; }
        ICourierRepository Couriers { get; }
        ICargoTypeRepository CargoTypes { get; }
        ITransportRepository Transports { get; }
        ITransportTypeRepository TransportTypes { get; }
        IOrderStatusRepository OrderStatuses { get; }
        IOrderRepository Orders { get; }
        IContractRepository Contracts { get; }
        ISettingsRepository Settings { get; }
        IRoleRepository Roles { get; }

        void SaveChanges();
    }
}
