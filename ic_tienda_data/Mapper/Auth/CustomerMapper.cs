using ic_tienda_business.Dtos.Responses.Auth;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper.Auth
{
#pragma warning disable CS8601
    public static class CustomerMapper
    {
        public static CustomerResponse MapToCustomerDto(this Customer customer)
        {
            return new CustomerResponse
            {
                Email = customer.Email,
                Password = customer.Password,
                IsEmailVerified = customer.IsEmailVerified,
            };
        }

        public static CustomerResponse MapCustomerTo(this Customer customer)
        {
            return new CustomerResponse
            {
                Id = customer.Id,
                Email = customer.Email,
                IsEmailVerified = customer.IsEmailVerified,
            };
        }

        public static CustomerResponse MapCustomer(this Customer customer)
        {
            return new CustomerResponse
            {
                Id = customer.Id,
                Email = customer.Email,
                IsEmailVerified = customer.IsEmailVerified,
                VerificationToken = customer.VerificationToken
            };
        }

        public static Customer MapToCustomer(this CustomerResponse customerResponse)
        {
            return new Customer
            {
                Email = customerResponse.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(customerResponse.Password), // Encriptar la contraseña
                VerificationToken = customerResponse.VerificationToken, // Asignar el token de verificación
                IsEmailVerified = false
            };
        }

        public static CustomerResponse MapToCustomerService(this Customer customer, string verificationToken)
        {
            return new CustomerResponse
            {
                Email = customer.Email,
                //Password = BCrypt.Net.BCrypt.HashPassword(customer.Password), // Encriptar la contraseña
                Password = customer.Password, // Encriptar la contraseña
                VerificationToken = verificationToken, // Asignar el token de verificación
                IsEmailVerified = false
            };
        }
    }
#pragma warning restore CS8601

}