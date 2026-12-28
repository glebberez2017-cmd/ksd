using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.Enums
{
    public enum OrderStatus
    {
        New,
        AwaitingPayment,
        Paid,
        Assigned,
        InTransit,
        Delivered,
        NotDelivered,
        Cancelled
    }
}
