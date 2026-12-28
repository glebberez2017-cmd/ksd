using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Repositories.Interfaces;

namespace Ksd.DAL.Repositories.Realizations
{
    public class SettingsRepository : ISettingsRepository
    {
        private readonly AppDbContext _context;

        public SettingsRepository(AppDbContext context)
        {
            _context = context;
        }

        public decimal GetKmRate()
        {
            return _context.Settings.Single(s => s.Id == 1).KmRate;
        }

        public void SetKmRate(decimal rate)
        {
            var setting = _context.Settings.Single(s => s.Id == 1);
            setting.KmRate = rate;
        }

        public decimal GetCargoRate()
        {
            return _context.Settings.Single(s => s.Id == 1).CargoRate;
        }

        public void SetCargoRate(decimal rate)
        {
            var setting = _context.Settings.Single(s => s.Id == 1);
            setting.CargoRate = rate;
        }
    }
}
