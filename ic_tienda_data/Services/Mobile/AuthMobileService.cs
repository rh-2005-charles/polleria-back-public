using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IServices.Mobile;
using Microsoft.Extensions.Logging;

namespace ic_tienda_data.Services.Mobile
{
    public class AuthMobileService : IAuthMobileService
    {
        private readonly IAuthMobileRepository _repository;
        private readonly ILogger<AuthMobileService> _logger;
        public AuthMobileService(IAuthMobileRepository mobileRepository, ILogger<AuthMobileService> logger)
        {
            _repository = mobileRepository;
            _logger = logger;
        }

        public async Task<LoginMobileResponse> CompleteVerificationAsync(CompleteVerificationRequest request)
        {
            try
            {
                // Para one-verification, no necesita código
                if (request.VerificationType == "one-verification")
                {
                    return await _repository.CompleteVerificationAsync(request.Email);
                }

                // Para two-verification, requiere código
                if (string.IsNullOrEmpty(request.Code))
                {
                    return new LoginMobileResponse
                    {
                        Success = false,
                        Message = "Se requiere código de verificación"
                    };
                }

                return await _repository.CompleteVerificationAsync(request.Email, request.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completando verificación");
                return new LoginMobileResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                };
            }
        }

        public async Task<SimpleResponse> InitVerificationAsync(InitVerificationRequest request)
        {
            try
            {
                var success = await _repository.InitVerificationProcessAsync(request.Email, request.VerificationType);

                return new SimpleResponse
                {
                    Success = success,
                    Message = success ?
                        (request.VerificationType == "two-verification" ?
                            "Código enviado" : "Verificación biométrica iniciada") :
                        "Error al iniciar verificación"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error iniciando verificación");
                return new SimpleResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                };
            }
        }

        public async Task<SimpleResponse> ValidateCredentialsAsync(LoginMobileRequest request)
        {
            try
            {
                var isValid = await _repository.ValidateCredentialsAsync(request.Email, request.Password);

                return new SimpleResponse
                {
                    Success = isValid,
                    Message = isValid ? "Credenciales válidas" : "Credenciales inválidas"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validando credenciales");
                return new SimpleResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                };
            }
        }

    }
}