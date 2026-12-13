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
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public Client? GetById(long userId)
        {
            return _context.Clients.Include(c=>c.User).FirstOrDefault(c=>c.UserId == userId);   
        }

        public List<Client> GetAll()
        {
            return _context.Clients.Include(c=>c.User).OrderBy(c=>c.User.Fullname).ToList();
        }

        public void Add(Client client)
        {
            _context.Clients.Add(client);
        }
    }
}
