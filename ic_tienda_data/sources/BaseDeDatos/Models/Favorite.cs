using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("favorite")]
    public class Favorite
    {
        [Key]
        [Column("customerId")]
        public int CustomerId { get; set; }

        [Column("productId")]
        public int ProductId { get; set; }
        public Customer? Customer { get; set; }
        public Product? Product { get; set; }
    }
}