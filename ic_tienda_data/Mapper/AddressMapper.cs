using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class AddressMapper
    {
        public static Address MapToEntity(AddressRequest address)
        {
            return new Address
            {
                CustomerId = address.CustomerId,
                Location = address.Location,
                Lat = address.Lat,
                Lng = address.Lng,
                Reference = address.Reference,
                Distance = address.Distance
            };
        }

        public static AddressResponse MapToAddressDto(this Address address)
        {
            return new AddressResponse
            {
                Id = address.Id,
                CustomerId = address.CustomerId,
                Location = address.Location,
                Lat = address.Lat,
                Lng = address.Lng,
                Reference = address.Reference,
                Distance = address.Distance
            };
        }

        public static void UpdateEntity(Address address, AddressRequest addressRequest)
        {
            address.CustomerId = addressRequest.CustomerId;
            address.Location = addressRequest.Location;
            address.Lat = addressRequest.Lat;
            address.Lng = addressRequest.Lng;
            address.Reference = addressRequest.Reference;
            address.Distance = addressRequest.Distance;
        }

        public static List<AddressResponse> MapToAddressDtoList(this IEnumerable<Address> addresses)
        {
            return addresses.Select(a => a.MapToAddressDto()).ToList();
        }
    }
}