using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponse> AddAsync(ProductRequest productRequest)
        {
            return await _productRepository.AddAsync(productRequest);
        }

        public async Task DeleteAsync(int id)
        {
            await _productRepository.DeleteAsync(id);
        }

        public async Task<PaginatedResponse<ProductResponse>> GetAllAsync(QueryObject query)
        {
            return await _productRepository.GetAllAsync(query);
        }

        public async Task<PaginatedResponse<ProductResponse>> GetAllProductDiscountAsync(QueryPagined query)
        {
            return await _productRepository.GetAllProductDiscountAsync(query);
        }

        public async Task<PaginatedResponseProduct<ProductResponse>> GetAllProductInCardAsync(CardQueryObject query)
        {
            return await _productRepository.GetAllProductInCardAsync(query);
        }

        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<bool> ProductAvailableAsync(int id)
        {
            return await _productRepository.ProductAvailableAsync(id);
            //return await _productRepository.ProductAvailableAsync(id);
            //no que hace
        }

        public async Task UpdateAsync(int id, ProductRequest productRequest)
        {
            await _productRepository.UpdateAsync(id, productRequest);
        }

        public async Task<bool> UpdateStatusAsync(int id, ProductStatusUpdateRequest productStatusUpdateRequest)
        {
            return await _productRepository.UpdateStatusAsync(id, productStatusUpdateRequest);
        }
    }
}