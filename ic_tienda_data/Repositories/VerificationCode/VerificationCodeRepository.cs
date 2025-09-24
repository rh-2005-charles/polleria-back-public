using ic_tienda_business.Dtos.Requests.VerificationCode;
using ic_tienda_business.IRepositories.VerificationCode;
using ic_tienda_data.sources.BaseDeDatos;
using ic_tienda_data.sources.BaseDeDatos.Models.ActivityLogs;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.VerificationCode
{
    public class VerificationCodeRepository : IVerificationCodeRepository
    {
        private readonly IcTiendaDbContext _context;
        public VerificationCodeRepository(IcTiendaDbContext context)
        {
            _context = context;
        }

        public async Task<VerificationCodeResponse> CreateAsync(VerificationCodeRequest request)
        {
            var verification = new VerificationCodeCustomer
            {
                Email = request.Email,
                Code = request.Code,
                Type = request.Type,
                Expiration = request.Expiration,
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.VerificationCodes.Add(verification);
            await _context.SaveChangesAsync();

            return new VerificationCodeResponse
            {
                Id = verification.Id,
                Email = verification.Email,
                Code = verification.Code,
                Type = verification.Type,
                Expiration = verification.Expiration,
                IsUsed = verification.IsUsed,
                CreatedAt = verification.CreatedAt
            };
        }

        public async Task<VerificationCodeResponse> GetValidCodeAsync(string email, string code, string type)
        {
            var verification = await _context.VerificationCodes
                .Where(vc => vc.Email == email && vc.Code == code && vc.Expiration > DateTime.UtcNow && !vc.IsUsed)
                .FirstOrDefaultAsync();

            if (verification == null) return null;

            return new VerificationCodeResponse
            {
                Id = verification.Id,
                Email = verification.Email,
                Code = verification.Code,
                Type = verification.Type,
                Expiration = verification.Expiration,
                IsUsed = verification.IsUsed,
                CreatedAt = verification.CreatedAt
            };
        }

        public async Task<bool> InvalidatePreviousCodesAsync(string email, string type)
        {
            var codes = await _context.VerificationCodes
                .Where(vc => vc.Email == email && vc.Type == type && !vc.IsUsed)
            .ToListAsync();

            foreach (var code in codes)
            {
                code.IsUsed = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsUsedAsync(int id)
        {
            var code = await _context.VerificationCodes.FindAsync(id);
            if (code != null)
            {
                code.IsUsed = true;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}