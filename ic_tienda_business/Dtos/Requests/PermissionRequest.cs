using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class PermissionRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class UserPermissionRequest
    {
        public List<PermissionRequest> Permissions { get; set; } = new List<PermissionRequest>();
    }
}