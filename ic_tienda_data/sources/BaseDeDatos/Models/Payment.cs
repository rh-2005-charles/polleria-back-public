using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("payment")]
    public class Payment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("type")]
        public string? Type { get; set; }

        [Column("voucher")]
        public string? Voucher { get; set; }

        [Column("totalAmount")] // Monto_Total
        [Precision(10, 2)]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
        public decimal? TotalAmount { get; set; }

        [Column("orderId")]
        public int OrderId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }
        public Order? Order { get; set; }
    }
}