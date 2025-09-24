using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_data.Mapper;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ic_tienda_data.Repositories
{
    public class ReceiptRepository : IReceiptRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IConfiguration _configuration;
        public ReceiptRepository(IcTiendaDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ReceiptResponse> AddAsync(ReceiptRequest receiptRequest)
        {
            // var receipt= ReceiptMapper.ToReceiptEntity(receiptRequest);
            var receipt = receiptRequest.ToReceiptEntity();

            _context.Receipts.Add(receipt);
            await _context.SaveChangesAsync();

            return receipt.ToReceiptResponseTwo();
        }

        public async Task<PaginatedResponse<ReceiptResponse>> GetAllAsync(QueryObjectReceipt query)
        {
            // var queryable = _context.Receipts.AsQueryable();

            var queryable = _context.Receipts
                .Include(r => r.Customer)
                    .ThenInclude(c => c.CustomerDetail)
                .AsQueryable();

            // Filtrar por nombre de cliente específico
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryable = queryable.Where(x =>
                    x.Customer != null &&
                    x.Customer.CustomerDetail != null &&
                    EF.Functions.Like(x.Customer.CustomerDetail.Names, $"%{query.Search}%")
                );
            }

            // Filtrar por tipo de recibo
            if (!string.IsNullOrEmpty(query.Type))
            {
                queryable = queryable.Where(x => x.ReceiptType == query.Type);
            }



            // Filtrar por rango de fechas
            if (query.StartDate.HasValue && query.EndDate.HasValue)
            {
                queryable = queryable.Where(x => x.IssueDate.Date >= query.StartDate.Value.Date && x.IssueDate.Date <= query.EndDate.Value.Date);
            }
            // Ordenar por fecha de emisión
            if (query.SortBy == "IssueDate")
            {
                queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.IssueDate) : queryable.OrderBy(x => x.IssueDate);
            }
            else
            {
                queryable = query.IsDecsending ? queryable.OrderByDescending(x => x.Id) : queryable.OrderBy(x => x.Id);
            }

            // Paginación
            var totalCount = await queryable.CountAsync();
            var items = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var receiptResponses = items.Select(r => r.ToReceiptResponseTree()).ToList();


            return new PaginatedResponse<ReceiptResponse>
            {
                Items = receiptResponses,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<ReceiptResponse> GetByIdAsync(int id)
        {
#pragma warning disable CS8602
            var receipt = await _context.Receipts
                .Include(r => r.Order)
                .Include(r => r.Order.OrderDetails)
                .FirstOrDefaultAsync(r => r.Id == id);

#pragma warning restore CS8602
            if (receipt == null) throw new Exception("No hay recibos.");

            return receipt.ToReceiptResponse();
        }

        public async Task<ReceiptResponse> GetByOrderIdAsync(int orderId)
        {
#pragma warning disable CS8602

            var receipt = await _context.Receipts
                .Include(r => r.Order)
                .Include(r => r.Order.OrderDetails)
                .FirstOrDefaultAsync(r => r.OrderId == orderId);

#pragma warning restore CS8602

            if (receipt == null) throw new InvalidOperationException($"No se encontró un recibo asociado al pedido con ID {orderId}.");

            return receipt.ToReceiptResponse();
        }

        public async Task<string> GetNextReceiptNumberAsync(string type)
        {
            Console.WriteLine($"[DEBUG] Iniciando GetNextReceiptNumberAsync para tipo: {type}");

            var lastReceipt = await _context.Receipts
                .Where(r => r.ReceiptType == type)
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync();

            // Console.WriteLine($"[DEBUG] Último recibo encontrado: {(lastReceipt != null ? lastReceipt.ReceiptNumber : "NULO")}");

            string nextNumber;

#pragma warning disable CS8602
            if (lastReceipt != null)
            {
                // Extraer el número actual
                var currentNumber = lastReceipt.ReceiptNumber;
                // Console.WriteLine($"[DEBUG] Número actual: {currentNumber}");

                var prefix = currentNumber.Substring(0, 4); // B001- o F001-
                // Console.WriteLine($"[DEBUG] Prefijo extraído: {prefix}");

                var currentSeq = int.Parse(currentNumber.Substring(5));
                // Console.WriteLine($"[DEBUG] Secuencia actual (int): {currentSeq}");

                var nextSeq = currentSeq + 1;
                // Console.WriteLine($"[DEBUG] Siguiente secuencia: {nextSeq}");

                // Asegúrate de incluir el guion al crear el siguiente número
                nextNumber = $"{prefix}{nextSeq:D4}";

                // Console.WriteLine($"[DEBUG] Número generado después de formateo: {nextNumber}");
#pragma warning restore CS8602
            }
            else
            {
                // Si no hay recibos, empezar desde el primer número
                nextNumber = type == "Factura" ? "F001-0001" : "B001-0001";
            }

            // Agregar el guion de forma explícita si falta
            if (!nextNumber.Contains("-"))
            {
                nextNumber = nextNumber.Insert(4, "-");
            }

            return nextNumber;
        }

        public async Task<string?> GetPdfUrlAsync(int orderId)
        {
            return await _context.Orders
                .Where(o => o.Id == orderId)
                .Select(o => o.Receipt != null ? o.Receipt.PdfUrl : null)
                .FirstOrDefaultAsync();
        }

        public async Task<ReceiptResponse> UpdateAsync(int id, UpdateReceiptRequest updateReceiptRequest)
        {
            var receipt = await _context.Receipts.FindAsync(id);
            if (receipt == null) throw new Exception("No hay recibos con el id.");

            // Solo se actualiza el estado
            receipt.State = updateReceiptRequest.State;

            await _context.SaveChangesAsync();

            return receipt.ToReceiptResponseTwo();
        }
    }
}