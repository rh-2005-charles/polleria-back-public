using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;

namespace ic_tienda_business.IRepositories
{
    public interface IReceiptRepository
    {
        Task<PaginatedResponse<ReceiptResponse>> GetAllAsync(QueryObjectReceipt query);

        Task<string?> GetPdfUrlAsync(int orderId);

        Task<ReceiptResponse> GetByIdAsync(int id);
        Task<ReceiptResponse> AddAsync(ReceiptRequest receiptRequest);
        Task<ReceiptResponse> UpdateAsync(int id, UpdateReceiptRequest updateReceiptRequest);
        Task<ReceiptResponse> GetByOrderIdAsync(int orderId);
        Task<string> GetNextReceiptNumberAsync(string type);


        // Task<CreateReceiptDto> AddAsync(CreateReceiptDto createReceiptDto);
        // Task<ReceiptDto> UpdateAsync(UpdateReceiptDto updateReceiptDto);
        //Task<ReceiptDto> GetByOrderIdAsync(int orderId);
    }
}