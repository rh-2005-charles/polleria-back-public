using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("discount")]
    public class Discount
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("percentage")]
        [Range(0.01, 100.00, ErrorMessage = "El porcentaje de descuento debe estar entre 0.01% y 100.00%.")]
        [Required, Precision(5, 2)]
        public decimal Percentage { get; set; }

        [Column("start_date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Column("end_date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        //[NotMapped] // Este atributo indica que no debe mapearse a una columna de base de datos

        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}