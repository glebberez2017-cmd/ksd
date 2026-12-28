using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class PayrollRowDto
    {
        public long OrderId { get; set; }
        public DateTime DeliveredAt { get; set; }
        public string Address { get; set; } = "";
        public int CargoCount { get; set; }
        public decimal DistanceKm { get; set; }
        public decimal Coefficient { get; set; }
        public decimal Pay { get; set; }
    }
}
