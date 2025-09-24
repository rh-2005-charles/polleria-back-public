using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("permission_user")]
    public class PermissionUser
    {
        [Column("userId")]
        public int UserId { get; set; }

        [Column("permissionId")]
        public int PermissionId { get; set; }
        public User? User { get; set; }
        public Permission? Permission { get; set; }
    }
}