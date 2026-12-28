using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Setting
    {
        public short Id { get; set; }
        public decimal KmRate { get; set; }

        public decimal CargoRate { get; set; }
    }
}
