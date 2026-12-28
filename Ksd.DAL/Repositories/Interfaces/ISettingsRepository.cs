using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Repositories.Interfaces;

public interface ISettingsRepository
{
    decimal GetKmRate();
    void SetKmRate(decimal rate);

    decimal GetCargoRate();

    void SetCargoRate(decimal rate);
}