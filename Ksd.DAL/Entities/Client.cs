using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Client
    {
        public long UserId { get; set; }
        public string? Phone {  get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public decimal DiscountPercent { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
