using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class PayrollDto
    {
        public string CourierName { get; set; } = "";
        public List<PayrollRowDto> Rows { get; set; } = new();
        public decimal Total => Rows.Sum(r => r.Pay);
    }
}
