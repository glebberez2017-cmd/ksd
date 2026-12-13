using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Ksd.DAL
{
    public static class DbContextFactory
    {
        public static AppDbContext Create(string connectionString)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connectionString) .Options;
            return new AppDbContext(options);
        }
    }
}
