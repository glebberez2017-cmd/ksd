using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.DAL.Entities
{
    public class Contract
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public string Number { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public decimal TotalSum { get; set; }
        public bool Issued { get; set; }
        public DateTime? HandDate { get; set; }

        public Order Order { get; set; } = null!;
    }
}
