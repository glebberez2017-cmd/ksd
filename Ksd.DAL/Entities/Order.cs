using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Order
    {
        public long Id { get; set; }
        public long ClientId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PickupAddress { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";
        public DateTime? DesiredTime { get; set; }
        public decimal Markup {  get; set; }
        public decimal DiscountPercent { get; set; }
        public short StatusId { get; set; }
        public decimal TotalSum { get; set; }
        public string? Comment { get; set; }
        public long? CourierId { get; set; }
        public long? TransportId { get; set; }
        public decimal? DistanceKm { get; set; }

        public Client Client { get; set; } = null!;
        public OrderStatus Status { get; set; } = null!;
        public Courier? Courier { get; set; }
        public Transport? Transport { get; set; }
        public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();
        public Contract? Contract { get; set; }

    }
}
