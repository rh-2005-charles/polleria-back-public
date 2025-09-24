using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("user")]
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("companyId")]
        [Required]
        public int CompanyId { get; set; }

        [Column("name")]
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Column("email")]
        [Required, StringLength(100)]
        public string? Email { get; set; }

        [Column("password")]
        [Required, StringLength(100)]
        public string? Password { get; set; }

        [Column("role")]
        [Required, StringLength(50)]
        public string? Role { get; set; }
        public Company? Company { get; set; }
        public ICollection<PermissionUser>? PermissionUsers { get; set; }
    }
}