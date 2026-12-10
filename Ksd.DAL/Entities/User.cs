using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class User
    {
        public long Id { get; set; }
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Fullname { get; set; } = "";
        public bool Active { get; set; } = true;

        public short RoleId { get; set; }

        public Role Role { get; set; } = null!;
        public Client? Client { get; set; }
        public Courier? Courier { get; set; }
    }
}
