namespace ic_tienda_business.Dtos.Requests.VerificationCode
{
    public class VerificationCodeResponse
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public DateTime Expiration { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}