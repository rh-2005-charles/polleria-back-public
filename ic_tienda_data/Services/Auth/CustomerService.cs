using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.Dtos.Requests.Auth;
using ic_tienda_business.Dtos.Requests.VerificationCode;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices.Auth;
using ic_tienda_utils.Utilities;

namespace ic_tienda_data.Services.Auth
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly EmailService _emailService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IVerificationCodeService _verificationCode;

        public CustomerService(ICustomerRepository customerRepository, IJwtTokenGenerator jwtTokenGenerator, EmailService emailService, IVerificationCodeService verificationCode)
        {
            _customerRepository = customerRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailService = emailService;
            _verificationCode = verificationCode;
        }

        public async Task DeleteAsync(int id)
        {
            await _customerRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<AddressResponse>> GetAddressByCustomerIdAsync(int id, QueryObjectCustomer query)
        {
            return await _customerRepository.GetAddressByCustomerIdAsync(id, query);
        }

        public async Task<PaginatedResponse<CustomerDetailResponse>> GetAllAsync(QueryObject query)
        {
            return await _customerRepository.GetAllAsync(query);
        }

        public Task<CustomerResponse> GetByIdAsync(int id) =>
            _customerRepository.GetByIdAsync(id);

        public async Task<CustomerDetailResponse> GetCustomerDetailsAsync(int customerId)
        {
            return await _customerRepository.GetCustomerDetailsAsync(customerId);
        }

        public async Task<LoginResponseCustomer> LoginAsync(CustomerLoginRequest customerLogin)
        {
            var customer = await _customerRepository.GetByEmailAsync(customerLogin.Email);

            //var errors = new List<string>();

            if (customer == null)
            {
                throw new ValidationException(new List<string>
                    {
                        "Este correo no está registrado"
                    });
            }

            // Segunda validación: contraseña correcta
            if (!BCrypt.Net.BCrypt.Verify(customerLogin.Password, customer.Password))
            {
                throw new ValidationException(new List<string>
                    {
                        "Credenciales incorrectas"
                    });
            }


            if (!customer.IsEmailVerified)
            {
                // Generar y enviar nuevo código de verificación
                await _verificationCode.GenerateAndSendVerificationCodeAsync(customer.Email, "EmailVerification");
                throw new ValidationException(new List<string>
                    {
                        "unverified email"
                    });
            }


            var token = _jwtTokenGenerator.GenerateToken(customer);

            return new LoginResponseCustomer
            {
                Id = customer.Id,
                Email = customer.Email,
                Token = token
            };
        }

        public async Task<string> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var customer = await _customerRepository.GetByEmailAsync(request.Email);

            if (customer == null)
                throw new KeyNotFoundException("Usuario no encontrado");

            // Generar y enviar código de recuperación
            await _verificationCode.GenerateAndSendVerificationCodeAsync(request.Email, "PasswordReset");

            return "Código de recuperación enviado al correo";
        }

        public async Task<CustomerResponse> RegisterAsync(CustomerRegisterRequest customerRegisterRequest)
        {
            var errors = new List<string>();

            if (await _customerRepository.ExistsByEmailAsync(customerRegisterRequest.Email))
                errors.Add("El correo ya está registrado, inicie sesion");

            if (string.IsNullOrWhiteSpace(customerRegisterRequest.Password) || customerRegisterRequest.Password.Length < 6)
                errors.Add("La contraseña debe tener al menos 6 caracteres.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Generar código de verificación
            await _verificationCode.GenerateAndSendVerificationCodeAsync(customerRegisterRequest.Email, "EmailVerification");

            // Crear cliente pero no verificado aún
            var customer = new CustomerResponse
            {
                Email = customerRegisterRequest.Email,
                Password = customerRegisterRequest.Password,
                IsEmailVerified = false
            };

            return await _customerRepository.AddAsync(customer);
        }

        public async Task<CustomerResponse> UpdateEmailAsync(int id, CustomerRequest customerRequest)
        {
            // Verificar si el cliente existe
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) throw new Exception("Cliente no encontrado.");

            bool emailUpdated = false;

            // Solo verificar si el nuevo correo es diferente al actual
            if (!string.IsNullOrEmpty(customerRequest.Email) && customerRequest.Email != customer.Email)
            {
                // Verificar que el nuevo correo no exista
                if (await _customerRepository.ExistsByEmailAsync(customerRequest.Email))
                {
                    throw new Exception("El correo ya está en uso.");
                }

                // Generar un nuevo token
                var verificationToken = Guid.NewGuid().ToString();

                customer.Email = customerRequest.Email;
                customer.IsEmailVerified = false; // Resetear verificación
                customer.VerificationToken = verificationToken; // Asignar el token generado
                emailUpdated = true; // Marcamos que el correo fue actualizado

                // Enviar correo de verificación
                await _emailService.SendVerificationEmailAsync(customer.Email, verificationToken);
            }

            // Actualiza la contraseña si se proporciona
            if (!string.IsNullOrEmpty(customerRequest.Password))
            {
                customer.Password = BCrypt.Net.BCrypt.HashPassword(customerRequest.Password); // Encriptar la nueva contraseña
            }

            // Crear un nuevo UpdateDto para la actualización
            var updateCustomerDto = new CustomerRequest
            {
                Id = customer.Id,
                Email = customer.Email,
                Password = customerRequest.Password, // Solo si se proporciona
                VerificationToken = emailUpdated ? customer.VerificationToken : null, // Agregar el token si se actualiza el correo
                IsEmailVerified = customer.IsEmailVerified
            };

            // Actualiza el cliente en el repositorio
            await _customerRepository.UpdateEmailAsync(id, updateCustomerDto);
            //await _customerRepository.UpdateEmailAsync(updateCustomerDto);

            // Retornar el DTO del cliente actualizado
            return new CustomerResponse
            {
                Id = customer.Id,
                Email = customer.Email,
                IsEmailVerified = customer.IsEmailVerified,
                VerificationToken = emailUpdated ? customer.VerificationToken : null // Solo enviar el token si el correo fue actualizado
            };
        }

        public async Task<LoginResponseCustomer> VerifyEmailAndLoginAsync(VerificationRequest request)
        {
            // Verificar código
            var isValid = await _verificationCode.VerifyCodeAsync(request.Email, request.Code, "EmailVerification");

            if (!isValid)
                throw new ValidationException(new List<string> { "Código de verificación inválido o expirado" });

            // Actualizar usuario como verificado
            var customer = await _customerRepository.GetByEmailAsync(request.Email);
            if (customer == null)
                throw new ValidationException(new List<string> { "Usuario no encontrado" });

            customer.IsEmailVerified = true;
            await _customerRepository.UpdateEmailVerificationStatusAsync(customer.Email, customer.IsEmailVerified);

            // Generar token JWT
            var token = _jwtTokenGenerator.GenerateToken(customer);

            return new LoginResponseCustomer
            {
                Id = customer.Id,
                Email = customer.Email,
                Token = token
            };
        }

        public async Task<CustomerResponse> VerifyEmailAsync(string token)
        {
            var customer = await _customerRepository.GetByVerificationTokenAsync(token);

            // Si se encuentra al cliente, actualizamos su estado
            if (customer != null)
            {
                // Si ya está verificado, simplemente retornamos el estado
                if (customer.IsEmailVerified)
                {
                    return new CustomerResponse
                    {
                        Id = customer.Id,
                        Email = customer.Email,
                        IsEmailVerified = true // Indica que ya fue verificado
                    };
                }

                // Preparamos el DTO para actualizar el estado de verificación
                var verifyEmailDto = new CustomerVerifyEmailRequest
                {
                    VerificationToken = token,
                    IsEmailVerified = true
                };

                // Actualiza el estado de verificación
                await _customerRepository.VerifyEmailAsync(verifyEmailDto); // Actualiza el registro

                return new CustomerResponse
                {
                    Id = customer.Id,
                    Email = customer.Email,
                    IsEmailVerified = true // Devuelve el estado actualizado
                };
            }

            // Si no se encuentra al cliente y no está verificado, retorna un mensaje genérico
            return new CustomerResponse
            {
                Id = 0,
                Email = "",
                //Email = null,
                IsEmailVerified = false // O algún otro manejo que prefieras
            };
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            // Verificar código
            var isValid = await _verificationCode.VerifyCodeAsync(request.Email, request.Code, "PasswordReset");

            if (!isValid)
                throw new ValidationException(new List<string> { "Código de recuperación inválido o expirado" });

            // Validar nueva contraseña
            if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 6)
                throw new ValidationException(new List<string> { "La contraseña debe tener al menos 6 caracteres" });

            // Actualizar contraseña
            var customer = await _customerRepository.GetByEmailAsync(request.Email);
            if (customer == null)
                throw new KeyNotFoundException("Usuario no encontrado");

            customer.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _customerRepository.UpdatePasswordAsync(customer.Email, customer.Password);

            return true;
        }
    }
}