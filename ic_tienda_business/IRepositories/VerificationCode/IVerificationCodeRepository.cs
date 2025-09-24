using ic_tienda_business.Dtos.Requests.VerificationCode;

namespace ic_tienda_business.IRepositories.VerificationCode
{
    public interface IVerificationCodeRepository
    {
        Task<VerificationCodeResponse> CreateAsync(VerificationCodeRequest request);
        Task<VerificationCodeResponse> GetValidCodeAsync(string email, string code, string type);
        Task<bool> InvalidatePreviousCodesAsync(string email, string type);
        Task<bool> MarkAsUsedAsync(int id);

    }
}