using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Transport
    {
        public long Id { get; set; }
        public string PlateNumber { get; set; } = "";
        public short TransportTypeId { get; set; }

        public TransportType TransportType { get; set; } = null!;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
