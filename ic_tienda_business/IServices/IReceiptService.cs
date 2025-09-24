using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.IServices
{
    public interface IReceiptService
    {
        Task<PaginatedResponse<ReceiptResponse>> GetAllAsync(QueryObjectReceipt query);

        Task<string?> GetPdfUrlAsync(int orderId);

        Task<ReceiptResponse> GetByIdAsync(int id);
        Task<ReceiptResponse> AddAsync(ReceiptRequest receiptRequest);
        Task<ReceiptResponse> UpdateAsync(int id, UpdateReceiptRequest updateReceiptRequest);
        Task<ReceiptResponse> GetByOrderIdAsync(int orderId);
        Task<string> GetNextReceiptNumberAsync(string type);

        Task SendReceiptEmailAsync(int customerId, IFormFile file);

        // public Task<(IEnumerable<ReceiptDto> Items, int TotalCount)> GetAllAsync(string? search = null, int pageNumber = 1, int pageSize = 10, string sortBy = "id", bool ascending = false)
        // {
        //    throw new NotImplementedException();
        // }


    }
}