using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("order_detail")]
    public class OrderDetail
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("orderId")]
        [Required]
        public int OrderId { get; set; }

        [Column("productId")]
        [Required]
        public int ProductId { get; set; }

        [Column("productName")]
        [Required, StringLength(100)]
        public string? ProductName { get; set; }

        [Column("comment")]
        [StringLength(255)]
        public string? Comment { get; set; }

        [Column("productQuantity")]
        [Required, Range(0, 99999)]
        public int ProductQuantity { get; set; }

        [Column("productPrice")]
        [Precision(10, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "The price must be greater than 0.")]
        public decimal ProductPrice { get; set; }

        [Column("subTotal")]
        [Precision(10, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "The price must be greater than 0.")]
        public decimal SubTotal { get; set; }

        [Column("options")]
        public string? Options { get; set; } // Subopciones en formato JSON, e.g., {"Talla":["S","M","L"],"Color":["Rojo","Azul"]}

        public Order? Order { get; set; } 

        public Product? Product { get; set; } 
    }
}