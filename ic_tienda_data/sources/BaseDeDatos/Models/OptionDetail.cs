using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("option_detail")]
    public class OptionDetail
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Column("price")]
        [Required, Precision(5, 2), Range(0, 999.99)]
        public decimal? Price { get; set; }

        [Column("optionId")]
        [Required]
        public int OptionId { get; set; }
        public Option? Option { get; set; }
    }
}