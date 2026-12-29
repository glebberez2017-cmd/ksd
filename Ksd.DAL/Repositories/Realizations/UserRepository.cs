using Ksd.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ksd.DAL.Repositories.Realizations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User? GetByLogin(string login)
        {
            return _context.Users.Include(u=>u.Role).Include(u=>u.Client).Include(u=>u.Courier).FirstOrDefault(u=>u.Login==login);
        }

        public User? GetById(long id)
        {
            return _context.Users.Include(u => u.Role).Include(u => u.Courier).FirstOrDefault(u => u.Id == id);
        }

        public List<User> GetAll()
        {
            return _context.Users.Include(u => u.Role).Include(u => u.Courier).OrderBy(u => u.Fullname).ToList();
        }

        public Role? GetRoleByCode(string code)
        {
            return _context.Roles.FirstOrDefault(r => r.Code == code);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }
    }
}
