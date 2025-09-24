using System.Net;
using ic_tienda_utils.Exceptions;

namespace ic_tienda_utils.Utilities
{
    public class UnprocessableEntityException : CustomException
    {
        public List<string> Errors { get; }

        public UnprocessableEntityException(List<string> errors)
            : base("Error de validación de negocio", (int)HttpStatusCode.UnprocessableEntity)
        {
            Errors = errors;
            tipoError = "BusinessValidation";
        }

        public UnprocessableEntityException(string error)
            : base(error, (int)HttpStatusCode.UnprocessableEntity)
        {
            Errors = new List<string> { error };
            tipoError = "BusinessValidation";
        }
    }
}