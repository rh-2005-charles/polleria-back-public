using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("product")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required, StringLength(50)]
        public string? Name { get; set; }

        [Column("description")]
        [StringLength(100)]
        public string? Description { get; set; }

        [Column("price")]
        [Required, Precision(10, 2), Range(0, 1000, ErrorMessage = "El precio debe estar entre 0 y 1,000.")]
        public decimal? Price { get; set; }

        [Column("stock")]
        [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")]
        public int? Stock { get; set; }

        [Column("state")]
        public bool? State { get; set; }

        [Column("img_url")]
        public string? ImgUrl { get; set; }



        [Column("category_id")]
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [Column("discount_id")]
        public int? DiscountId { get; set; }
        public Discount? Discount { get; set; }

        public ICollection<OptionProduct> OptionProducts { get; set; } = new List<OptionProduct>();
        public ICollection<CardProduct> CardProducts { get; set; } = new List<CardProduct>();

        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}