using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Admin.Dtos
{
    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public int Id_Company { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string Password { get; set; }
    }
}