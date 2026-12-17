using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;

namespace Ksd.PL
{
    public static class AppSession
    {
        public static LoginResultDto? Current { get; set; }
    }
}
