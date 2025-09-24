using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses.Auth
{
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? VerificationToken { get; set; }
        public bool IsEmailVerified { get; set; }
    }
    public class CustomerRegisterResponse
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
    public class CustomerLoginResponse
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class CustomerVerifyEmailResponse
    {
        public string? VerificationToken { get; set; }
        public bool IsEmailVerified { get; set; }
    }

    /* Logearse con Google */
    public class CustomerDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public bool IsEmailVerified { get; set; }
    }
}