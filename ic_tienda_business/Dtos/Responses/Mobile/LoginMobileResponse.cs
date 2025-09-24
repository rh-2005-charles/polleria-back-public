using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses.Mobile
{
    public class LoginMobileResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public UserProfileDto? Profile { get; set; }
    }

    public class SimpleResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }


    public class UserProfileDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Rol { get; set; }
        public List<PermissionDto>? Permissions { get; set; }
    }

    public class PermissionDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}