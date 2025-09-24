using ic_tienda_business.Admin.Dtos;
using ic_tienda_business.Admin.Repositories;
using ic_tienda_business.Helpers;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Admin.Repositories
{
#pragma warning disable CS8604
#pragma warning disable CS8603
#pragma warning disable CS8602
#pragma warning disable CS8601
#pragma warning disable CS8620
    public class AuthenticationUserRepository : IAuthenticationUserRepository
    {
        private readonly IcTiendaDbContext _context;

        public AuthenticationUserRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        // Obtiene un usuario por su correo electrónico e incluye sus roles
        public async Task<UserAppProfile> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.PermissionUsers) // Incluye la relación de roles del usuario
                .ThenInclude(ru => ru.Permission) // Incluye la entidad de permiso
                .FirstOrDefaultAsync(u => u.Email == email); // Busca el usuario por correo

            if (user == null) throw new Exception("Email no encontrado.");

            var roles = await GetUserRolesAsync(user.Id); // Obtiene los roles del usuario
            return new UserAppProfile
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Rol = user.Role,
                Permissions = roles.ToList() // Convierte los roles a lista
            };
        }

        // Obtiene un usuario con su contraseña en base al correo electrónico
        public async Task<UserDto> GetUserByEmailWithPasswordAsync(string email)
        {
            var user = await _context.Users
                .Where(u => u.Email == email) // Filtra por correo
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Rol = u.Role,
                    Password = u.Password
                })
                .FirstOrDefaultAsync();

            return user; // Retorna el usuario o null si no se encuentra
        }

        // Crea un nuevo usuario
        public async Task<int> CreateUserAsync(RegisterUserRequest userRequest)
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == userRequest.Email);

            if (emailExists)
            {
                throw new Exception("El correo electrónico ya está registrado.");
            }

            // Verificar si el Id_Empresa existe
            var empresaExists = await _context.Companies.AnyAsync(e => e.Id == userRequest.Id_Company);
            if (!empresaExists)
            {
                throw new Exception("El Id de la empresa no existe.");
            }

            // Crea un nuevo usuario con los datos proporcionados
            var newUser = new User
            {
                Name = userRequest.Name,
                Email = userRequest.Email,
                Role = userRequest.Rol,
                Password = BCrypt.Net.BCrypt.HashPassword(userRequest.Password),
                CompanyId = userRequest.Id_Company,
            };

            await _context.Users.AddAsync(newUser); // Agrega el usuario a la base de datos
            await _context.SaveChangesAsync();

            return newUser.Id;
        }

        // Obtiene los roles asociados a un usuario
        public async Task<IEnumerable<PermissionApp>> GetUserRolesAsync(int userId)
        {
            var roles = await _context.Permissions
                .Where(r => r.PermissionUsers.Any(ru => ru.UserId == userId))
                .Select(r => new PermissionApp { Id = r.Id, Name = r.Name })
                .ToListAsync();

            return roles;
        }

        // Obtiene un usuario por su ID e incluye sus roles
        public async Task<UserAppProfile> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.PermissionUsers)
                .ThenInclude(ru => ru.Permission)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var roles = await GetUserRolesAsync(user.Id); // Obtiene roles
            return new UserAppProfile
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Rol = user.Role,
                Permissions = roles.ToList()
            };
        }

        // Actualiza los datos de un usuario
        public async Task UpdateUserAsync(UpdateUserRequest userRequest)
        {
            var user = await _context.Users.FindAsync(userRequest.Id);
            if (user == null) throw new Exception("Usuario no encontrado.");


            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == userRequest.Email && u.Id != userRequest.Id);

            if (emailExists)
            {
                throw new Exception("El correo electrónico ya está registrado.");
            }

            user.Name = userRequest.Name;
            user.Email = userRequest.Email;
            user.Role = userRequest.Rol;
            user.CompanyId = userRequest.Id_Company;

            // Actualizar la contraseña solo si se proporciona una nueva
            if (!string.IsNullOrEmpty(userRequest.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(userRequest.Password); // Encriptar la nueva contraseña
            }

            await _context.SaveChangesAsync();
        }

        // Asigna un rol a un usuario
        public async Task AssignRoleToUserAsync(int userId, int roleId)
        {
            // Verifica si el usuario existe
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new Exception("El usuario no existe.");
            }

            // Verifica si el rol existe
            var roleExists = await _context.Permissions.AnyAsync(r => r.Id == roleId);
            if (!roleExists)
            {
                throw new Exception("El permiso no existe.");
            }
            // Crea la relación usuario-rol
            var userRole = new PermissionUser { UserId = userId, PermissionId = roleId };
            await _context.PermissionUsers.AddAsync(userRole);
            await _context.SaveChangesAsync();
        }

        // Elimina un rol asignado a un usuario
        public async Task RemoveRoleFromUserAsync(int userId, int roleId)
        {
            // Verifica si el usuario existe
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new Exception("El usuario no existe.");
            }

            // Verifica si el rol existe
            var roleExists = await _context.Permissions.AnyAsync(r => r.Id == roleId);
            if (!roleExists)
            {
                throw new Exception("El permiso no existe.");
            }
            // Busca el rol asignado al usuario
            var userRole = await _context.PermissionUsers
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.PermissionId == roleId);

            // Si se encuentra el rol, lo elimina
            if (userRole != null)
            {
                _context.PermissionUsers.Remove(userRole);
                await _context.SaveChangesAsync();
            }
        }

        // Obtiene una lista paginada de usuarios con sus roles
        public async Task<(IEnumerable<UserAppProfile> Items, int TotalCount)> GetAllAsync(string? search = null, int pageNumber = 1, int pageSize = 10, string sortBy = "id", bool ascending = false)
        {
            var query = _context.Users.AsQueryable();

            // Aplicar filtro de búsqueda
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Name.Contains(search) || u.Email.Contains(search));
            }
            // Aplicar ordenación dinámica
            if (sortBy == "id")
            {
                query = ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id);
            }
            else if (sortBy == "name")
            {
                query = ascending ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name);
            }
            else
            {
                // Ordenación por defecto si sortBy no coincide con ninguna propiedad
                query = ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id);
            }

            var totalCount = await query.CountAsync();


            // Obtener los usuarios y sus roles
            var users = await query
                .Include(u => u.PermissionUsers) // Incluir la relación de roles
                    .ThenInclude(ru => ru.Permission) // Incluir la entidad de rol
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserAppProfile
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Rol = u.Role,
                    Permissions = u.PermissionUsers.Select(ru => new PermissionApp
                    {

                        Id = ru.Permission.Id,
                        Name = ru.Permission.Name
                    }).ToList() // Convertir a lista de RolApp
                })
                .ToListAsync();

            return (users, totalCount); // Retorna los usuarios y el conteo total
        }

        public async Task<PaginatedResponse<UserAppProfile>> GetCompleteAsync(QueryObjectUser query)
        {
            var queryAble = _context.Users
                .Include(u => u.PermissionUsers)
                    .ThenInclude(pu => pu.Permission)
                .AsQueryable();

            // Aplicar filtro de búsqueda nombre abajo rol
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryAble = queryAble.Where(p => p.Name.Contains(query.Search));
            }

            if (!string.IsNullOrEmpty(query.Rol))
            {
                queryAble = queryAble.Where(u => u.Role == query.Rol);
            }

            // Aplica ordenación si 'SortBy' tiene un valor.
            if (!string.IsNullOrEmpty(query.SortBy))
            {
                queryAble = query.IsDecsending
                ? queryAble.OrderByDescending(e => e.Id)
                : queryAble.OrderBy(e => e.Id);
            }

            var totalItems = await queryAble.CountAsync();
            var user = await queryAble
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var items = user.Select(user => new UserAppProfile
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Rol = user.Role,
                Permissions = user.PermissionUsers
                    .Select(pu => new PermissionApp
                    {
                        Id = pu.Permission.Id,
                        Name = pu.Permission.Name
                    }).ToList()
            }).ToList();

            return new PaginatedResponse<UserAppProfile>
            {
                Items = items,
                TotalCount = totalItems,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }
    }
#pragma warning restore CS8604
#pragma warning restore CS8603
#pragma warning restore CS8602
#pragma warning restore CS8601
#pragma warning restore CS8620
}