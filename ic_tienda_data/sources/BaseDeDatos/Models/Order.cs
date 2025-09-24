using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.sources.BaseDeDatos.Models
{
    [Table("order")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("date")]
        [Required]
        public DateTime Date { get; set; }

        [Column("paymentType")]
        [Required, StringLength(50)]
        public string? PaymentType { get; set; }

        [Column("shippingType")] //Tipo_Envio
        [Required, StringLength(50)]
        public string? ShippingType { get; set; }

        [Column("receiptType")] //Tipo_Recibo
        [Required, StringLength(50)]
        public string? ReceiptType { get; set; }

        [Column("priceShipping")] // Precio_Envio
        [Precision(8, 2)]
        public decimal? PriceShipping { get; set; }

        [Column("totalAmount")]
        [Precision(10, 2)] // Monto_Total
        public decimal TotalAmount { get; set; }

        [Column("customerId")]
        [Required]
        public int CustomerId { get; set; }//ClientId

        [Column("state")]
        [Required, StringLength(50)]
        public string? State { get; set; }

        [Column("messageStatus")] // Mensage_Estado
        [StringLength(100)]
        public string? MessageStatus { get; set; }
        //opcional, solo si el tipo de envio es delivery

        [Column("location")]
        [StringLength(255)]
        public string? Location { get; set; }

        [Column("reference")]
        [StringLength(100)]
        public string? Reference { get; set; }

        [Column("lat")]
        [StringLength(20)]
        public string? Lat { get; set; }

        [Column("lng")]
        [StringLength(20)]
        public string? Lng { get; set; }

        [Column("img_url")]
        [StringLength(50)]
        public string? ImgUrl { get; set; }

        // Navigation property for order details
        public Customer? Customer { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public Payment? Payment { get; set; }
        public Receipt? Receipt { get; set; }
    }
}