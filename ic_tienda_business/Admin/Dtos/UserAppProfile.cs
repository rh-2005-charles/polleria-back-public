using System;

namespace ic_tienda_business.Admin.Dtos
{
    public class UserAppProfile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public ICollection<PermissionApp> Permissions { get; set; }
    }
}