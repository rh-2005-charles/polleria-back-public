using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Repositories;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_utils.Utilities;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Admin.Repositories
{
    public class UserPermissionRepository : IUserPermissionRepository
    {
        private readonly IcTiendaDbContext _context;
        public UserPermissionRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<PermisionResponse> RemoveAllPermissionsAsync(int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Obtener el usuario con sus permisos
                var user = await _context.Users
                    .Include(u => u.PermissionUsers)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null) throw new NotFoundException(nameof(User), userId);

                if (user.PermissionUsers != null && user.PermissionUsers.Any())
                {
                    _context.PermissionUsers.RemoveRange(user.PermissionUsers);
                }

                user.Role = "Sin permisos";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new PermisionResponse
                {
                    Success = true,
                    Message = "Permisos eliminados y rol actualizado correctamente",
                    Data = null
                };

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new PermisionResponse
                {
                    Success = false,
                    Message = $"Error al eliminar permisos: {ex.Message}"
                };
            }
        }
    }
}