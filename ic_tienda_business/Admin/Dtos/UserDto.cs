using System;


namespace ic_tienda_business.Admin.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public int Id_Company { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string Password { get; set; }
    }
}