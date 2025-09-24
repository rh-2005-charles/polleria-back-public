using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("card_product")]
    public class CardProduct
    {
        [Column("card_id")]
        public int CardId { get; set; }
        public Card? Card { get; set; }


        [Column("product_id")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}