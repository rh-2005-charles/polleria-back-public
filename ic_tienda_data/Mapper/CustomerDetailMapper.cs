using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class CustomerDetailMapper
    {
        public static CustomerDetailResponse MapCustomerDetailTo(this CustomerDetail customerDetail)
        {
            return new CustomerDetailResponse
            {
                Id = customerDetail.Id,
                CustomerId = customerDetail.CustomerId,
                CustomerType = customerDetail.CustomerType,
                DocumentType = customerDetail.DocumentType,
                DocumentNumber = customerDetail.DocumentNumber,
                Names = customerDetail.Names,
                PhoneN = customerDetail.PhoneN,
                FiscalAddress = customerDetail.FiscalAddress
            };
        }

        public static CustomerDetail MapToCustomerDetail(this CustomerDetailRequest request)
        {
            return new CustomerDetail
            {
                CustomerId = request.CustomerId,
                CustomerType = request.CustomerType,
                DocumentType = request.DocumentType,
                DocumentNumber = request.DocumentNumber,
                Names = request.Names,
                PhoneN = request.PhoneN,
                FiscalAddress = request.FiscalAddress
            };
        }

        public static bool HasChanges(this CustomerDetail customerDetail, CustomerDetailRequest request)
        {
            return customerDetail.CustomerType != request.CustomerType ||
                   customerDetail.DocumentType != request.DocumentType ||
                   customerDetail.DocumentNumber != request.DocumentNumber ||
                   customerDetail.Names != request.Names ||
                   customerDetail.PhoneN != request.PhoneN ||
                   customerDetail.FiscalAddress != request.FiscalAddress;
        }

        public static void UpdateFromRequest(this CustomerDetail customerDetail, CustomerDetailRequest request)
        {
            customerDetail.CustomerType = request.CustomerType;
            customerDetail.DocumentType = request.DocumentType;
            customerDetail.DocumentNumber = request.DocumentNumber;
            customerDetail.Names = request.Names;
            customerDetail.PhoneN = request.PhoneN;
            customerDetail.FiscalAddress = request.FiscalAddress;
        }

        public static List<CustomerDetailResponse> MapToCustomerDetailList(this IEnumerable<CustomerDetail> customerDetails)
        {
            return customerDetails.Select(cd => cd.MapCustomerDetailTo()).ToList();
        }

        public static CustomerDetailResponse MapToCustomerDetailResponse(this CustomerDetail customerDetail, int customerId)
        {
            return new CustomerDetailResponse
            {
                Id = customerDetail.Id,
                CustomerId = customerId, // Se usa el parámetro en lugar del de la entidad
                CustomerType = customerDetail.CustomerType,
                DocumentType = customerDetail.DocumentType,
                DocumentNumber = customerDetail.DocumentNumber,
                Names = customerDetail.Names,
                PhoneN = customerDetail.PhoneN,
                FiscalAddress = customerDetail.FiscalAddress
            };
        }

    }
}