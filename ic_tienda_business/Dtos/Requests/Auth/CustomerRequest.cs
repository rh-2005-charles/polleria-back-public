using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests.Auth
{
    public class CustomerRequest
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public string? VerificationToken { get; set; }
        public bool IsEmailVerified { get; set; }
    }

    public class CustomerRegisterRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
    public class CustomerLoginRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class CustomerVerifyEmailRequest
    {
        public string? VerificationToken { get; set; }
        public bool IsEmailVerified { get; set; }
    }
}