using System.Net;
using ic_tienda_utils.Exceptions;

namespace ic_tienda_utils.Utilities
{
    public class NotFoundException : CustomException
    {
        public NotFoundException(string message)
           : base(message, (int)HttpStatusCode.NotFound)
        {
            tipoError = "NotFound";
        }

        public NotFoundException(string resourceName, object key)
            : base($"El recurso '{resourceName}' con el identificador '{key}' no fue encontrado",
                  (int)HttpStatusCode.NotFound)
        {
            tipoError = "NotFound";
        }

    }
}