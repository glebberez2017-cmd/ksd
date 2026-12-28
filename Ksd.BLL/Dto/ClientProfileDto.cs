using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class ClientProfileDto
    {
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public decimal DiscountPercent { get; set; }
        public int DeliveredCount { get; set; }
    }
}
