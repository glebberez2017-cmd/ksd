using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class OrderLine
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineSum { get; set; }
        public short CargoTypeId { get; set; }
        public decimal Markup {  get; set; }

        public Order Order { get; set; } = null!;
        public CargoType CargoType { get; set; } = null!;
    }
}
