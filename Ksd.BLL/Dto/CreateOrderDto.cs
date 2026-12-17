using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class CreateOrderDto
    {
        public string PickupAddress { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public DateTime? DesiredTime { get; set; }
        public decimal DistanceKm { get; set; }
        public string? Comment { get; set; }
        public List<CreateOrderLineDto> Lines { get; set; } = new();
    }
}
