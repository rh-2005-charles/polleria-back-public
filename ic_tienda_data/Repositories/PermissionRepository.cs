using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper.Auth;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly IcTiendaDbContext _context;
        public PermissionRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task AssignPermissionsUserAsync(int userId, List<int> permissionIds)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);

            if (!userExists) throw new NotFoundException(nameof(User), userExists);

            // Eliminar asociaciones anteriores
            var existingAssociations = _context.PermissionUsers.Where(pu => pu.UserId == userId);
            _context.PermissionUsers.RemoveRange(existingAssociations);

            // Crear nuevas asociaciones
            if (permissionIds != null && permissionIds.Any())
            {
                var newAssociations = permissionIds.Select(permissionId => new PermissionUser
                {
                    UserId = userId,
                    PermissionId = permissionId
                }).ToList();

                await _context.PermissionUsers.AddRangeAsync(newAssociations);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<PaginatedResponse<PermissionResponse>> GetAllAsync(QueryObject query)
        {
            var queryAble = _context.Permissions.AsQueryable();

#pragma warning disable CS8602
            // Aplicar filtro de búsqueda
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryAble = queryAble.Where(p => p.Name.Contains(query.Search) || p.Description.Contains(query.Search));
            }
#pragma warning restore CS8602

            // Contar el total de elementos después de aplicar el filtro
            var totalCount = await queryAble.CountAsync();

            queryAble = query.SortBy switch
            {
                "name" => query.IsDecsending ? queryAble.OrderBy(p => p.Name) : queryAble.OrderByDescending(p => p.Name),
                "description" => query.IsDecsending ? queryAble.OrderBy(p => p.Description) : queryAble.OrderByDescending(p => p.Description),
                _ => query.IsDecsending ? queryAble.OrderBy(p => p.Id) : queryAble.OrderByDescending(p => p.Id),
            };

            // Obtener los datos paginados
            var items = (await queryAble
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync()) // Primero se obtiene la lista
                .Select(p => p.ToDto()) // Luego se aplica la conversión
                .ToList(); // Finalmente se obtiene la lista convertida

            return new PaginatedResponse<PermissionResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
            };
        }
    }
}