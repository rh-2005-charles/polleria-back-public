using ic_tienda_business.Dtos.Requests.VerificationCode;
using ic_tienda_business.IRepositories.VerificationCode;
using ic_tienda_business.IServices.Auth;

namespace ic_tienda_data.Services.Auth
{
    public class VerificationCodeService : IVerificationCodeService
    {
        private readonly IVerificationCodeRepository _repository;
        private readonly EmailService _email;
        public VerificationCodeService(IVerificationCodeRepository repository, EmailService email)
        {
            _email = email;
            _repository = repository;
        }

        public async Task<string> GenerateAndSendVerificationCodeAsync(string email, string type)
        {
            // Invalidar códigos anteriores
            await _repository.InvalidatePreviousCodesAsync(email, type);

            // Generar código de 6 caracteres (letras y números)
            var code = GenerateRandomCode(6);

            var verificationCode = new VerificationCodeRequest
            {
                Email = email,
                Code = code,
                Type = type,
                Expiration = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };

            await _repository.CreateAsync(verificationCode);

            // Enviar email
            if (type == "EmailVerification")
            {
                await _email.SendVerificationEmailAsync(email, code);
            }
            else if (type == "PasswordReset")
            {
                await _email.SendPasswordResetEmailAsync(email, code);
            }

            return code;
        }

        public async Task<bool> VerifyCodeAsync(string email, string code, string type)
        {
            var verificationCode = await _repository.GetValidCodeAsync(email, code, type);

            if (verificationCode == null) return false;

            // Marcar código como usado
            await _repository.MarkAsUsedAsync(verificationCode.Id);
            return true;
        }

        private string GenerateRandomCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}