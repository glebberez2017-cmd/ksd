using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Role
    {
        public short Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
