using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("address")]
    public class Address
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customerId")]
        [Required]
        public int CustomerId { get; set; }

        [Column("location")]
        [Required, StringLength(255)]
        public string? Location { get; set; }

        [Column("lat")]
        [Required, StringLength(20)]
        public string? Lat { get; set; }

        [Column("lng")]
        [Required, StringLength(20)]
        public string? Lng { get; set; }

        [Column("reference")]
        [StringLength(100)]
        public string? Reference { get; set; }

        [Column("distance")]
        [Required, Precision(10, 2), Range(0, 9999999999.99)]
        public decimal Distance { get; set; }
        public Customer? Customer { get; set; }

    }
}