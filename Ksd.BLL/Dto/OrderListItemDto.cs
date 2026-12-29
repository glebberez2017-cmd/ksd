using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.Enums;

namespace Ksd.BLL.DTO
{
    public class OrderListItemDto
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StatusName { get; set; } = "";
        public OrderStatus Status { get; set; }
        public string DeliveryAddress { get; set; } = "";
        public decimal TotalSum { get; set; }
        public string CourierName { get; set; } = "";
        public string TransportName { get; set; } = "";

        public string PickupAddress { get; set; } = "";
        public decimal? DistanceKm { get; set; }
        public DateTime? DesiredTime { get; set; }
        public string ClientPhone { get; set; } = "";
        public List<string> Lines { get; set; } = new();
        public string Comment { get; set; } = "";

        public bool CanCancel => Status == OrderStatus.New;
        public bool CanPay => Status == OrderStatus.New;
        public bool CanStart => Status == OrderStatus.Assigned;
        public bool CanFinish => Status == OrderStatus.InTransit;
        public bool CanAssign => Status == OrderStatus.Paid || Status == OrderStatus.Assigned;
    }
}
