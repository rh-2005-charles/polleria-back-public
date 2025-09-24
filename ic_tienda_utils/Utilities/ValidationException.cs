using System.Net;
using ic_tienda_utils.Exceptions;

namespace ic_tienda_utils.Utilities
{
    public class ValidationException : CustomException
    {
        public List<string> Errors { get; }

        public ValidationException(List<string> errors)
            : base("Error de validación", (int)HttpStatusCode.BadRequest)
        {
            Errors = errors;
            tipoError = "Validation";
        }

        public ValidationException(string error)
            : base(error, (int)HttpStatusCode.BadRequest)
        {
            Errors = new List<string> { error };
            tipoError = "Validation";
        }
    }
}