using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class OrderListItemDto
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StatusName { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public decimal TotalSum  { get; set; }
        public string StatusCode { get; set; } = "";

        public string CourierName { get; set; } = "";
        public string TransportName { get; set; } = "";
        public bool CanAssign => StatusCode == "paid";
        public bool CanCancel => StatusCode == "new";
        public bool CanStart => StatusCode == "assigned";
        public bool CanFinish => StatusCode == "in_transit";

    }
}
