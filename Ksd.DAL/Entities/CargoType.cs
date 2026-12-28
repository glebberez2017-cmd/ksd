using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class CargoType
    {
        public short Id { get; set; }
        public string Name { get; set; }= "";
        public string? Description { get; set; }
        public decimal Markup { get; set; }

        public decimal PayCoefficient { get; set; }

        public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }
}
