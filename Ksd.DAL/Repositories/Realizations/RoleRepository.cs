using Ksd.DAL.Entities;
using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Repositories.Realizations
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public Role? GetByCode(string code)
        {
            return _context.Roles.SingleOrDefault(r => r.Code == code);
        }

        public List<Role> GetAll()
        {
            return _context.Roles.OrderBy(r => r.Name).ToList();
        }
    }
}
