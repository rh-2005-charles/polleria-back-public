namespace ic_tienda_business.IServices.Auth
{
    public interface IVerificationCodeService
    {
        Task<string> GenerateAndSendVerificationCodeAsync(string email, string type);
        Task<bool> VerifyCodeAsync(string email, string code, string type);
    }
}