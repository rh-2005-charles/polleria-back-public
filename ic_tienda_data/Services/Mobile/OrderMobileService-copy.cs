/* using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IServices;
using ic_tienda_business.IServices.Images;
using ic_tienda_business.IServices.Mobile;
using ic_tienda_utils.Utilities;
using Microsoft.AspNetCore.Http;

namespace ic_tienda_data.Services.Mobile
{
    public class OrderMobileService : IOrderMobileService
    {
        private readonly IOrderMobileRepository _orderMobile;
        private readonly IReceiptService _receiptService;
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerDetailRepository _customerRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly IPdfGeneratorService _pdfGeneratorService;
        public OrderMobileService(
            IOrderMobileRepository orderMobileRepository,
            IReceiptService receiptService,
            IOrderRepository orderRepository,
            ICustomerDetailRepository customerRepository,
            ICompanyRepository companyRepository,
            IOrderDetailRepository orderDetailRepository,
            IPdfGeneratorService pdfGeneratorService
        )
        {
            _orderMobile = orderMobileRepository;
            _receiptService = receiptService;
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _companyRepository = companyRepository;
            _orderDetailRepository = orderDetailRepository;
            _pdfGeneratorService = pdfGeneratorService;
        }

        public async Task<PaginatedResponse<OrderResponse>> GetAllInProcessDeliveryAsync(QueryObjectOrder query)
        {
            return await _orderMobile.GetAllInProcessDeliveryAsync(query);
        }

        // public async Task<List<OrderFullDetailsResponse>> GetAllOrdersAsync()
        // {
        //     return await _orderMobile.GetAllOrdersWithDetailsAsync();
        // }

        public async Task<PaginatedResponse<OrderFullDetailsResponse>> GetAllOrdersAsync(QueryObjectOrder query)
        {
            return await _orderMobile.GetAllOrdersWithDetailsAsync(query);
        }

        // public async Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request)
        // {
        //     return await _orderMobile.UpdateOrderStateAsync(orderId, request);
        // }

        /* public async Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(orderId);
            if (existingOrder == null) throw new KeyNotFoundException("El pedido no existe.");

            var updated = await _orderMobile.UpdateOrderStateAsync(orderId, request);

            if (!updated) return false;

            Console.WriteLine($"Estado del pedido {orderId} actualizado a {request.NewState}");

            // Si el pedido pasó a "Finalizado", generamos el recibo automáticamente
            if (existingOrder.State != "Finalizado" && request.NewState == "Finalizado")
            {
                Console.WriteLine($"Generando recibo para el pedido ID: {orderId}");

                // Generar el número de recibo de forma automática
                string receiptNumber = await _receiptService.GetNextReceiptNumberAsync("Boleta");

                var receiptRequest = new ReceiptRequest
                {
                    CustomerId = existingOrder.CustomerId,
                    OrderId = existingOrder.Id,
                    CompanyId = 1, // Ajusta según corresponda
                    ReceiptType = "Boleta",
                    Amount = existingOrder.TotalAmount / 1.18m, // Suponiendo que el Total incluye IGV (18%)
                    Igv = existingOrder.TotalAmount * 0.18m / 1.18m, // IGV extraído del total
                    Total = existingOrder.TotalAmount,
                    State = "Emitido",
                    ReceiptNumber = receiptNumber,
                    IssueDate = DateTime.UtcNow
                };

                Console.WriteLine($"Creando recibo con los siguientes datos:");
                Console.WriteLine(receiptRequest);
                var receipt = await _receiptService.AddAsync(receiptRequest);
                Console.WriteLine($"Recibo generado con ID: {receipt.Id}");
                Console.WriteLine($"Recibo generado en el pedido con ID: {receipt.OrderId}");
            }

            return true;
        } 

        public async Task<bool> UploadOrderImageAsync(int orderId, UpdateOrderImageRequest request)
        {
            return await _orderMobile.UpdateOrderImageAsync(orderId, request);
        }


        public async Task<bool> UpdateOrderStateAsync(int orderId, UpdateOrderStateRequest request)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(orderId);
            if (existingOrder == null) throw new KeyNotFoundException("El pedido no existe.");

            var updated = await _orderMobile.UpdateOrderStateAsync(orderId, request);

            if (!updated) return false;

            Console.WriteLine($"Estado del pedido {orderId} actualizado a {request.NewState}");

            // Si el pedido pasó a "Finalizado", generamos el recibo automáticamente
            if (existingOrder.State != "Finalizado" && request.NewState == "Finalizado")
            {
                Console.WriteLine($"Generando recibo para el pedido ID: {orderId}");

                // Generar el número de recibo de forma automática
                string receiptNumber = await _receiptService.GetNextReceiptNumberAsync("Boleta");

                var receiptRequest = new ReceiptRequest
                {
                    CustomerId = existingOrder.CustomerId,
                    OrderId = existingOrder.Id,
                    CompanyId = 1, // Ajusta según corresponda
                    ReceiptType = "Boleta",
                    Amount = Math.Round(existingOrder.TotalAmount / 1.18m, 2),
                    Igv = Math.Round(existingOrder.TotalAmount - (existingOrder.TotalAmount / 1.18m), 2),
                    Total = Math.Round(existingOrder.TotalAmount, 2),
                    State = "Emitido",
                    ReceiptNumber = receiptNumber,
                    IssueDate = DateTime.UtcNow
                };

                Console.WriteLine($"Creando recibo con los siguientes datos:");
                Console.WriteLine(receiptRequest);
                var receipt = await _receiptService.AddAsync(receiptRequest);
                Console.WriteLine($"Recibo generado con ID: {receipt.Id}");
                Console.WriteLine($"Recibo generado en el pedido con ID: {receipt.OrderId}");

                try
                {
                    // Obtener el order actualizado para tener todos los datos frescos
                    var updatedOrder = await _orderRepository.GetByIdAsync(orderId);

                    // Obtener todos los datos necesarios para el PDF
                    Console.WriteLine("[PDF Generation] Obteniendo datos para el PDF...");

                    Console.WriteLine($"[PDF Generation] Obteniendo cliente ID: {updatedOrder.CustomerId}");
                    var customer = await _customerRepository.GetByIdAsync(updatedOrder.CustomerId);
                    Console.WriteLine($"[PDF Generation] Cliente obtenido: {(customer != null ? "Éxito" : "No encontrado")}");

                    Console.WriteLine("[PDF Generation] Obteniendo compañía ID: 1");
                    var company = await _companyRepository.GetByIdAsync(1);
                    Console.WriteLine($"[PDF Generation] Compañía obtenida: {(company != null ? "Éxito" : "No encontrada")}");

                    Console.WriteLine($"[PDF Generation] Obteniendo detalles de orden ID: {updatedOrder.Id}");
                    var orderDetail = await _orderDetailRepository.GetByOrderIdDetailAsync(updatedOrder.Id);
                    Console.WriteLine($"[DEBUG] Número de items en el pedido: {orderDetail.Count()}");

                    Console.WriteLine("[PDF Generation] Creando DTO para PDF...");
                    var receiptPdfData = new ReceiptPdfResponse
                    {
                        Receipt = receipt,
                        Order = updatedOrder,
                        Customer = customer,
                        Company = company,
                        OrderDetails = orderDetail
                    };
                    Console.WriteLine("[PDF Generation] DTO creado exitosamente");

                    // Generar el PDF
                    Console.WriteLine("[PDF Generation] Generando PDF...");
                    var pdfBytes = await _pdfGeneratorService.GenerateReceiptPdfAsync(receiptPdfData);
                    Console.WriteLine($"[PDF Generation] PDF generado. Tamaño: {pdfBytes.Length} bytes");

                    // Guardar el PDF
                    Console.WriteLine("[PDF Generation] Guardando PDF en sistema de archivos...");
                    var receiptsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Receipts");
                    Console.WriteLine($"[PDF Generation] Ruta de destino: {receiptsDirectory}");

                    if (!Directory.Exists(receiptsDirectory))
                    {
                        Console.WriteLine("[PDF Generation] Creando directorio Receipts...");
                        Directory.CreateDirectory(receiptsDirectory);
                    }

                    var pdfPath = Path.Combine(receiptsDirectory, $"{receiptNumber}.pdf");
                    Console.WriteLine($"[PDF Generation] Ruta completa del archivo: {pdfPath}");

                    await File.WriteAllBytesAsync(pdfPath, pdfBytes);
                    Console.WriteLine($"[PDF Generation] PDF guardado exitosamente en: {pdfPath}");

                    // Enviar el recibo por correo
                    Console.WriteLine($"[Email] Preparando envío de recibo a cliente ID: {updatedOrder.CustomerId}");

                    var formFile = pdfBytes.CreateFormFile($"{receiptNumber}.pdf");
                    await _receiptService.SendReceiptEmailAsync(updatedOrder.CustomerId, formFile);
                    Console.WriteLine($"[Email] Recibo enviado exitosamente");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Error durante la generación del PDF o envío de correo: {ex.Message}");
                    Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");

                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"[ERROR] Inner Exception: {ex.InnerException.Message}");
                    }

                    // Puedes decidir si quieres lanzar la excepción o solo loguearla
                    throw;
                }
            }

            return true;
        }
    }
} */