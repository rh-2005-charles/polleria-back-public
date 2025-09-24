using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("category")]
    public class Category
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Column("description")]
        [StringLength(255)]
        public string? Description { get; set; }

        [Column("img_url")]
        [Required, StringLength(100)]
        public string? ImgUrl { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}