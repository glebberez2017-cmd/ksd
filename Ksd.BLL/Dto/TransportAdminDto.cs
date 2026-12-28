using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class TransportAdminDto
    {
        public long Id { get; set; }
        public string PlateNumber { get; set; } = "";
        public short TypeId { get; set; }
        public string TypeName { get; set; } = "";
    }
}
