using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.Services;
using Ksd.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace Ksd.BLL.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddKsd(this IServiceCollection services, string connectionString)
        {
            services.AddSingleton(DbContextFactory.Create(connectionString));
            services.AddSingleton<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<AuthService>();
            services.AddSingleton<OrderService>();
            services.AddSingleton<AdminService>();
            services.AddSingleton<ClientService>();
            services.AddSingleton<ContractMailService>();
            services.AddSingleton<IDistanceService, NominatimDistanceService>();
            return services;
        }
    }
}
