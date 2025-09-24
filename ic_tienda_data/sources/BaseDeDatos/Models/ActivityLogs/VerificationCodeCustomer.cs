using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ic_tienda_data.sources.BaseDeDatos.Models.ActivityLogs
{
    [Table("verification_code_customer")]
    public class VerificationCodeCustomer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("email")]
        [Required, StringLength(200)]
        public string? Email { get; set; }

        [Column("code")]
        [Required, StringLength(6)]
        public string? Code { get; set; }

        [Column("type")]
        [Required, StringLength(20)] // 'EmailVerification', 'PasswordReset'
        public string? Type { get; set; }

        [Column("expiration")]
        [Required]
        public DateTime Expiration { get; set; }

        [Column("is_used")]
        [Required]
        public bool IsUsed { get; set; }

        [Column("created_at")]
        [Required]
        public DateTime CreatedAt { get; set; }
    }
}