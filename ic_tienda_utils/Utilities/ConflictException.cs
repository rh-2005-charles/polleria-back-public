using System.Net;
using ic_tienda_utils.Exceptions;

namespace ic_tienda_utils.Utilities
{
    public class ConflictException : CustomException
    {
        public ConflictException(string message)
          : base(message, (int)HttpStatusCode.Conflict)
        {
            tipoError = "Conflict";
        }
    }
}