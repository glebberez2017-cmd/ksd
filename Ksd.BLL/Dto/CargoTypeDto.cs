using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class CargoTypeDto
    {
        public short Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Markup { get; set; }

        public decimal PayCoefficient { get; set; }
    }
}
