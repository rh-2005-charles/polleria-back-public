using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("option_product")]
    public class OptionProduct
    {
        public int OptionId { get; set; }
        public Option? Option { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}