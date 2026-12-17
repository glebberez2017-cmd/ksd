using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.Services
{
    public interface IDistanceService
    {
        decimal? GetDistanceKm(string from, string to);
    }
}
