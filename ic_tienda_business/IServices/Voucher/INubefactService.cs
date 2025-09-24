using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.Dtos.Responses.Voucher;

namespace ic_tienda_business.IServices.Voucher
{
    public interface INubefactService
    {
        Task<ComprobanteResponse> EmitirComprobante(ComprobanteRequest request);
    }
}