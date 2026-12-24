using Ksd.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        Role? GetByCode(string code);
        List<Role> GetAll();
    }
}
