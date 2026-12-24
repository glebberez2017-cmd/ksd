using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Repositories.Realizations;
using Ksd.DAL.Repositories.Interfaces;
using Ksd.DAL.Entities;
using System.Data;

namespace Ksd.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Clients = new ClientRepository(context);
            Couriers = new CourierRepository(context);
            CargoTypes = new CargoTypeRepository(context);
            Transports = new TransportRepository(context);
            TransportTypes = new TransportTypeRepository(context);
            OrderStatuses = new OrderStatusRepository(context);
            Orders = new OrderRepository(context);
            Contracts = new ContractRepository(context);
            Settings = new SettingsRepository(context);
            Roles = new RoleRepository(context);
        }
        public IUserRepository Users { get; }
        public IClientRepository Clients { get; }
        public ICourierRepository Couriers { get; }
        public ICargoTypeRepository CargoTypes { get; }
        public ITransportRepository Transports { get; }
        public ITransportTypeRepository TransportTypes { get; }
        public IOrderStatusRepository OrderStatuses { get; }
        public IOrderRepository Orders { get; }
        public IContractRepository Contracts { get; }
        public ISettingsRepository Settings { get; }
        public IRoleRepository Roles { get; }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
