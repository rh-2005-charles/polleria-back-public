using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("option")]
    public class Option
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Column("is_multiple")]
        public bool? IsMultiple { get; set; }

        public ICollection<OptionDetail> OptionDetails { get; set; } = new List<OptionDetail>();
        public ICollection<OptionProduct> OptionProducts { get; set; } = new List<OptionProduct>();
    }
}