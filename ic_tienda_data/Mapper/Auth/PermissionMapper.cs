using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper.Auth
{
    public static class PermissionMapper
    {
        public static PermissionResponse ToDto(this Permission permission)
        {
            return new PermissionResponse
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description
            };
        }

        public static List<PermissionResponse> ToDtoList(this IQueryable<Permission> permissions)
        {
            return permissions.Select(p => p.ToDto()).ToList();
        }
    }
}