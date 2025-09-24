using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests.Mobile
{
    public class LoginMobileRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class InitVerificationRequest
    {
        public string Email { get; set; }

        public string VerificationType { get; set; } // "two-verification" o "one-verification"
    }

    public class CompleteVerificationRequest
    {
        public string Email { get; set; }

        public string Code { get; set; } // Opcional para biometría
        public string VerificationType { get; set; }
    }

    public class VerifyCodeRequest
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }
}