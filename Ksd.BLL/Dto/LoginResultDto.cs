using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.DTO
{
    public class LoginResultDto
    {
        public long UserId { get; set; }
        public string Login { get; set; } = "";
        public string FullName { get; set; } = "";
        public string RoleCode { get; set; }= "";
    }
}
