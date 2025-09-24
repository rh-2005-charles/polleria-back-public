using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("company")]
    public class Company
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Column("email")]
        [Required, StringLength(100)]
        public string? Email { get; set; }

        [Column("ruc")]
        [Required, StringLength(11)]
        public string? Ruc { get; set; }

        [Column("location")]
        [Required, StringLength(255)]
        public string? Location { get; set; }

        [Column("phoneN")]
        [Required, StringLength(30)]
        public string? PhoneN { get; set; }

        [Column("logoUrl")]
        [Required, StringLength(50)]
        public string? LogoUrl { get; set; }

        [Column("business_opening_time_lab")]
        [Required, DataType(DataType.Time)]
        public TimeSpan? BusinessOpeningTimeLab { get; set; }

        [Column("business_closing_time_lab")]
        [Required, DataType(DataType.Time)]
        public TimeSpan? BusinessClosingTimeLab { get; set; }

        [Column("business_opening_time_fin")]
        [Required, DataType(DataType.Time)]
        public TimeSpan? BusinessOpeningTimeFin { get; set; }

        [Column("business_closing_time_fin")]
        [Required, DataType(DataType.Time)]
        public TimeSpan? BusinessClosingTimeFin { get; set; }

        [Column("business_days")]
        [Required]
        public List<DayOfWeek>? BusinessDays { get; set; } = new List<DayOfWeek>();

        public ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}