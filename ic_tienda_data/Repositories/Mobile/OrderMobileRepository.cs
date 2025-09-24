using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IServices.Images;
using ic_tienda_data.Mapper;
using ic_tienda_data.Mapper.Mobile;
using ic_tienda_data.sources.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace ic_tienda_data.Repositories.Mobile
{
    public class OrderMobileRepository : IOrderMobileRepository
    {
        private readonly IcTiendaDbContext _context;
        private readonly IImageService _image;
        public OrderMobileRepository(IcTiendaDbContext context, IImageService imageFirebase)
        {
            _context = context;
            _image = imageFirebase;
        }

        public async Task<PaginatedResponse<OrderResponse>> GetAllInProcessDeliveryAsync(QueryObjectOrder query)
        {
            var queryAble = _context.Orders.AsQueryable();

#pragma warning disable CS8602
            // Apply search filter if provided
            if (!string.IsNullOrEmpty(query.Search))
            {
                queryAble = queryAble.Where(o => o.PaymentType.Contains(query.Search) || o.ShippingType.Contains(query.Search));
            }
#pragma warning restore CS8602

            if (query.Ids != null && query.Ids.Any())
            {
                queryAble = queryAble.Where(o => query.Ids.Contains(o.Id));
            }

            // queryAble = queryAble.Where(o => o.State == "Listo para envio");

            queryAble = queryAble.Where(o => new[] { "Listo para envio", "En camino", "Entregado" }.Contains(o.State));

            var totalCount = await queryAble.CountAsync();

            var orders = await queryAble
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(o => o.OrderResponseMap())
                .ToListAsync();

            return new PaginatedResponse<OrderResponse>
            {
                Items = orders,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<bool> UpdateOrderImageAsync(int orderId, UpdateOrderImageRequest request)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            if (request.ImgPath != null && request.ImgPath.Length > 0)
            {
                if (!string.IsNullOrEmpty(order.ImgUrl))
                {
                    var fileName = _image.GetPublicIdFromUrl(order.ImgUrl);
                    await _image.DeleteImageAsync(fileName);
                }
                var imageUrl = await _image.UploadImageAsync(request.ImgPath, $"pedido_{order.Id}");
                order.ImgUrl = imageUrl;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return false; // Pedido no encontrado

            order.State = request.NewState;

            // Si se proporciona un mensaje de estado, también lo actualizamos
            if (!string.IsNullOrEmpty(request.MessageStatus))
            {
                order.MessageStatus = request.MessageStatus;
            }

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            // Aquí podrías notificar cambios a la app móvil, por ejemplo con SignalR
            //await _notificationService.SendOrderStatusUpdateAsync(order.Id, newState);

            return true; // Actualización exitosa
        }

        public async Task<PaginatedResponse<OrderFullDetailsResponse>> GetAllOrdersWithDetailsAsync(QueryObjectOrder query)
        {
            var queryAble = _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Customer)
                    .ThenInclude(c => c.CustomerDetail)
                .AsQueryable();

            if (query.Ids != null && query.Ids.Any())
            {
                queryAble = queryAble.Where(o => query.Ids.Contains(o.Id));
            }


            if (!string.IsNullOrEmpty(query.Status))
            {
                queryAble = queryAble.Where(o => o.State == query.Status);
            }
            else
            {
                queryAble = queryAble.Where(o => new[] { "Listo para envio", "En camino", "Entregado" }.Contains(o.State));
            }

            var totalCount = await queryAble.CountAsync();

            var orders = await queryAble
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(o => o.ToOrderFullDetailsResponse())
                .ToListAsync();

            return new PaginatedResponse<OrderFullDetailsResponse>
            {
                Items = orders,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

    }
}