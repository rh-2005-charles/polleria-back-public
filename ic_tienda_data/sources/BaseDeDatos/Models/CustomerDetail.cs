using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("customer_detail")]
    public class CustomerDetail
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customerType")]
        [Required, StringLength(50)]
        public string? CustomerType { get; set; }

        [Column("documentType")]
        [Required, StringLength(30)]
        public string? DocumentType { get; set; }

        [Column("documentNumber")]
        [Required, StringLength(30)]
        public string? DocumentNumber { get; set; }

        [Column("names")]
        [Required, StringLength(100)]
        public string? Names { get; set; }

        [Column("fiscalAddress")]
        [StringLength(100)]
        public string? FiscalAddress { get; set; }

        [Column("phoneN")]
        [Required, StringLength(20)]
        public string? PhoneN { get; set; }

        [Column("customerId")]
        [Required]
        public int CustomerId { get; set; }//ClientId
        public Customer? Customer { get; set; }
    }
}