using Ksd.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User? GetByLogin(string login);
        User GetById(long id);
        List<User> GetAll();
        void Add(User user);

        Role? GetRoleByCode(string code);

    }
}
