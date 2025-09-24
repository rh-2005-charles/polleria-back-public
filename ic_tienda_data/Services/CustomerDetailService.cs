using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IServices;

namespace ic_tienda_data.Services
{
    public class CustomerDetailService : ICustomerDetailService
    {
        private readonly ICustomerDetailRepository _customerDetailRepository;
        public CustomerDetailService(ICustomerDetailRepository customerDetailRepository)
        {
            _customerDetailRepository = customerDetailRepository;
        }

        public async Task<CustomerDetailResponse> AddAsync(CustomerDetailRequest customerDetailRequest)
        {
            return await _customerDetailRepository.AddAsync(customerDetailRequest);
        }

        public async Task<CustomerDetailResponse> GetByIdAsync(int id)
        {
            return await _customerDetailRepository.GetByIdAsync(id);
        }

        public async Task<CustomerDetailResponse> UpdateAsync(int id, CustomerDetailRequest customerDetailRequest)
        {
            return await _customerDetailRepository.UpdateAsync(id, customerDetailRequest);
        }
    }
}