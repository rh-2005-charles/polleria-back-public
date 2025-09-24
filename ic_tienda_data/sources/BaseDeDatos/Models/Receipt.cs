using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("receipt")]
    public class Receipt
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customerId")]
        [Required]
        public int CustomerId { get; set; }

        [Column("orderId")]
        [Required]
        public int OrderId { get; set; }

        [Column("companyId")]
        [Required]
        public int CompanyId { get; set; }

        [Column("receiptType")]
        [Required, StringLength(50)]
        public string? ReceiptType { get; set; }

        [Column("amount")]
        [Required, Precision(10, 2), Range(0, 9999999999.99)]
        public decimal Amount { get; set; }

        [Column("igv")]
        [Required, Precision(10, 2), Range(0, 9999999999.99)]
        public decimal? Igv { get; set; }

        [Column("total")]
        [Required, Precision(10, 2), Range(0, 9999999999.99)]
        public decimal Total { get; set; }

        [Column("state")]
        [Required, StringLength(50)]
        public string? State { get; set; }

        [Column("receiptNumber")] // Numero_Recibo
        [StringLength(50)]
        public string? ReceiptNumber { get; set; }

        [Column("issueDate")] // Fecha_Emision
        public DateTime IssueDate { get; set; }

        [Column("pdf_url")]
        public string? PdfUrl { get; set; }

        public Company? Company { get; set; }
        public Customer? Customer { get; set; }
        public Order? Order { get; set; }
    }
}