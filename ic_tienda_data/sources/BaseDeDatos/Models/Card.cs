using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("card")]
    public class Card
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("start_time")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Column("end_time")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Column("state")]
        public bool State { get; set; }

        [Column("day_available")]
        public List<DayOfWeek> DayAvailable { get; set; } = new List<DayOfWeek>();
        //List days "L", "M", "M", "J", "V", "S" y "D"
        public ICollection<CardProduct> CardProducts { get; set; } = new List<CardProduct>();
    }
}