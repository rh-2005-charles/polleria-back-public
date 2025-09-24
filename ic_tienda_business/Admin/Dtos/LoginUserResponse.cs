using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Admin.Dtos
{
    public class LoginUserResponse
    {
        public string Token { get; set; }
        public UserAppProfile Profile { get; set; }
    }
}