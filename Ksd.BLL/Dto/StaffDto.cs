using Ksd.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class StaffDto
    {
        public long Id { get; set; }
        public string Login { get; set; } = "";
        public string FullName { get; set; } = "";
        public UserRole Role { get; set; }
        public string Phone { get; set; } = "";
    }
}
