using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IServices;
using ic_tienda_business.IServices.Mobile;
using ic_tienda_business.IServices.Voucher;
using ic_tienda_data.Mapper.Mobile;
using ic_tienda_utils.Utilities;

namespace ic_tienda_data.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IFCMService _fCM;
        private readonly IReceiptService _receiptService;
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly ICustomerDetailRepository _customerDetailRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly INubefactService _nubefactService;
        private readonly ICustomerRepository _customerRepository;

        private readonly IOrderMobileRepository _orderMobile;
        public OrderService(IOrderRepository orderRepository,
            IFCMService fCMService,
            IReceiptService receiptService,
            IOrderDetailRepository orderDetailRepository,
            ICustomerDetailRepository customerDetailRepository,
            ICompanyRepository companyRepository,
            INubefactService nubefactService,
            IOrderMobileRepository orderMobile,
            ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _fCM = fCMService;
            _orderDetailRepository = orderDetailRepository;
            _customerDetailRepository = customerDetailRepository;
            _receiptService = receiptService;
            _companyRepository = companyRepository;
            _nubefactService = nubefactService;
            _customerRepository = customerRepository;
            _orderMobile = orderMobile;
        }

        public async Task<OrderResponse> AddAsync(OrderRequest orderRequest)
        {
            return await _orderRepository.AddAsync(orderRequest);
        }

        public async Task DeleteAsync(OrderResponse orderResponse)
        {
            await _orderRepository.DeleteAsync(orderResponse);
            //return await _orderRepository.DeleteAsync(orderResponse);
        }

        public async Task<PaginatedResponse<OrderResponse>> GetAllAsync(QueryObjectOrder query)
        {
            return await _orderRepository.GetAllAsync(query);
        }

        public async Task<PaginatedResponse<OrderResponse>> GetAllInProcessAsync(QueryObjectOrder query)
        {
            return await _orderRepository.GetAllInProcessAsync(query);
        }

        public async Task<OrderResponse> GetByIdAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<OrderResponse>> GetInProcessOrdersByCustomerIdAsync(int customerId)
        {
            return await _orderRepository.GetInProcessOrdersByCustomerIdAsync(customerId);
        }

        public async Task<IEnumerable<OrderDetailResponse>> GetOrderDetailsAsync(int orderId)
        {
            return await _orderRepository.GetOrderDetailsAsync(orderId);
        }

        public async Task<PaginatedResponse<OrderResponse>> GetOrdersByStatusAsync(QueryObjectOrderTwo query)
        {
            return await _orderRepository.GetOrdersByStatusAsync(query);
        }

        // Para manejar Estados
        public async Task<OrderResponse> UpdateAsync(int id, OrderRequest orderRequest)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(id);
            if (existingOrder == null) throw new NotFoundException("El pedido no existe.");

            var updatedOrder = await _orderRepository.UpdateAsync(id, orderRequest);

            Console.WriteLine("Antes de comprobar el cambio de estado");

            if (existingOrder.State != "Listo para envio" && updatedOrder.State == "Listo para envio")
            {
                Console.WriteLine($"Enviando notificación para el pedido ID: {updatedOrder.Id}");
                await _fCM.SendOrderReadyNotification(id);
                Console.WriteLine($"Notificación enviada.");
            }

            // Si el pedido pasó a "Finalizado", generamos el comprobante automáticamente
            if (existingOrder.State != "Finalizado" && updatedOrder.State == "Finalizado")
            {
                Console.WriteLine($"Generando comprobante para el pedido ID: {updatedOrder.Id}");

                try
                {
                    var customerDetail = await _customerRepository.GetCustomerDetailsAsync(updatedOrder.CustomerId);
                    var company = await _companyRepository.GetByIdAsync(1);
                    var orderDetail = await _orderDetailRepository.GetByOrderIdDetailAsync(updatedOrder.Id);

                    // Validar que el TotalAmount coincida con la suma de SubTotals + envío
                    decimal expectedTotal = orderDetail.Sum(od => od.SubTotal) + (updatedOrder.PriceShipping ?? 0);
                    if (Math.Abs(expectedTotal - updatedOrder.TotalAmount) > 0.1m)
                    {
                        throw new Exception($"El TotalAmount del pedido no coincide con la suma de SubTotals + envío. " +
                                         $"Esperado: {expectedTotal}, Actual: {updatedOrder.TotalAmount}");
                    }

                    if (updatedOrder.ReceiptType == "Factura")
                    {
                        await GenerateElectronicInvoice(updatedOrder, customerDetail, company, orderDetail);
                    }
                    else
                    {
                        await GenerateStandardReceipt(updatedOrder, customerDetail, company, orderDetail);
                    }
                }
                catch (Exception ex)
                {
                    // Revertir el estado a "Entregado" si falla
                    Console.WriteLine($"[ERROR] Fallo al generar comprobante. Revertiendo estado: {ex.Message}");

                    try
                    {
                        await _orderMobile.UpdateOrderStateAsync(updatedOrder.Id, new UpdateOrderStateRequest
                        {
                            NewState = "Entregado",
                            MessageStatus = "Pedido entregado"
                        });

                        Console.WriteLine($"Error al generar comprobante: {ex.Message}");

                    }
                    catch (Exception revertEx)
                    {
                        Console.WriteLine($"[ERROR CRÍTICO] No se pudo revertir el estado del pedido: {revertEx.Message}");
                        // Aquí podrías notificar a un administrador
                    }

                    throw; // Relanzar la excepción original
                }
            }

            return updatedOrder;
        }

        private async Task GenerateElectronicInvoice(
            OrderResponse order,
            CustomerDetailResponse customerDetail,
            CompanyResponse company,
            IEnumerable<OrderDetailResponse> orderDetails)
        {
            try
            {
                Console.WriteLine("[Nubefact] Preparando datos para factura electrónica");


                // Validaciones comunes
                ReceiptValidator.ValidateCommonData(order, customerDetail, company, orderDetails);
                ReceiptValidator.ValidateInvoiceCustomer(customerDetail);
                ReceiptValidator.ValidateTotals(order, orderDetails);

                // No necesitas el switch para tipoDocumentoCliente en facturas, porque siempre será RUC
                int tipoDocumentoCliente = 6;

                var receiptNumber = await _receiptService.GetNextReceiptNumberAsync("Factura");
                var numero = int.Parse(receiptNumber.Split('-').Last()); // Esto tomará "00000001" de "F001-00000001"

                // Generar items usando el helper
                var nubefactItems = ReceiptHelper.GenerateNubefactItems(order, orderDetails, out decimal totalMat);

                // Validación final de totales
                if (Math.Abs(totalMat - order.TotalAmount) > 0.1m)
                {
                    throw new Exception($"Discrepancia en totales. Calculado: {totalMat}, SubTotals: {orderDetails.Sum(od => od.SubTotal)}, Pedido: {order.TotalAmount}");
                }

#pragma warning disable CS8601
                // Crear request para Nubefact
                var nubefactRequest = new ComprobanteRequest
                {
                    TipoComprobante = 1, // Factura
                    Numero = numero,
                    ClienteTipoDocumento = tipoDocumentoCliente,
                    ClienteNumeroDocumento = customerDetail.DocumentNumber,
                    ClienteDenominacion = customerDetail.Names,
                    ClienteDireccion = customerDetail.FiscalAddress,
                    ClienteEmail = "i2317251@continental.edu.pe",
                    TotalGravada = nubefactItems.Sum(i => i.Subtotal),
                    TotalIgv = nubefactItems.Sum(i => i.Igv),
                    Total = totalMat,
                    Items = nubefactItems
                };
#pragma warning restore CS8601

                var nubefactResponse = await _nubefactService.EmitirComprobante(nubefactRequest);


                if (!string.IsNullOrEmpty(nubefactResponse.Errors))
                {
                    Console.WriteLine($"[ERROR Nubefact] Error en la respuesta: {nubefactResponse.Errors}");
                    throw new Exception($"Error al emitir factura electrónica: {nubefactResponse.Errors}");
                }

                Console.WriteLine($"[Nubefact] Factura emitida exitosamente: {nubefactResponse.Serie}-{nubefactResponse.Numero}");

                // Crear registro del recibo en la base de datos
                var receiptRequest = new ReceiptRequest
                {
                    CustomerId = order.CustomerId,
                    OrderId = order.Id,
                    CompanyId = 1,
                    ReceiptType = "Factura",
                    Amount = nubefactRequest.TotalGravada,
                    Igv = nubefactRequest.TotalIgv,
                    Total = nubefactRequest.Total,
                    State = "Emitido",
                    ReceiptNumber = $"{nubefactResponse.Serie}-{nubefactResponse.Numero}",
                    IssueDate = DateTime.UtcNow,
                    PdfUrl = nubefactResponse.PdfUrl
                };

                var receipt = await _receiptService.AddAsync(receiptRequest);

                // 1. Descargar PDF desde Nubefact
                Console.WriteLine("[DEBUG] Descargando PDF de Nubefact...");
                await ReceiptHelper.ProcessPdfAndSendEmail(
                    nubefactResponse.PdfUrl,
                    receipt.ReceiptNumber,
                    order.CustomerId,
                    _receiptService);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR Nubefact] Error durante la generación de factura electrónica: {ex.Message}");
                Console.WriteLine($"[ERROR Nubefact] StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        private async Task GenerateStandardReceipt(
            OrderResponse order,
            CustomerDetailResponse customerDetail,
            CompanyResponse company,
            IEnumerable<OrderDetailResponse> orderDetails)
        {

            try
            {
                Console.WriteLine("[Nubefact] Preparando datos para boleta electrónica");

                // Validaciones comunes
                ReceiptValidator.ValidateCommonData(order, customerDetail, company, orderDetails);
                ReceiptValidator.ValidateTotals(order, orderDetails);

                // Validación específica para boletas
                if (string.IsNullOrEmpty(customerDetail.DocumentType))
                    throw new Exception("El cliente no tiene tipo de documento");


                Console.WriteLine("tipo de documento del cliente: " + customerDetail.DocumentType);
                // Mapear tipo de documento a formato Nubefact
                int tipoDocumentoCliente = customerDetail.DocumentType.ToUpper() switch
                {
                    "DNI" => 1,
                    "CEDULA" => 4,
                    "PASAPORTE" => 7,
                    _ => throw new Exception($"Tipo de documento del cliente no válido: {customerDetail.DocumentType}")
                };

                var receiptNumber = await _receiptService.GetNextReceiptNumberAsync("Boleta");
                var numero = int.Parse(receiptNumber.Split('-').Last());

                Console.WriteLine("[DEBUG] Iniciando cálculo de totales");

                // Generar items usando el helper (el mismo método)
                var nubefactItems = ReceiptHelper.GenerateNubefactItems(order, orderDetails, out decimal totalMat);

                // Validación final de totales
                if (Math.Abs(totalMat - order.TotalAmount) > 0.1m)
                {
                    throw new Exception($"Discrepancia en totales. Calculado: {totalMat}, Pedido: {order.TotalAmount}");
                }


                // Crear request para Nubefact
                var nubefactRequest = new ComprobanteRequest
                {
                    TipoComprobante = 2, // 2=Boleta
                    Numero = numero,
                    ClienteTipoDocumento = tipoDocumentoCliente,
                    ClienteNumeroDocumento = customerDetail.DocumentNumber,
                    ClienteDenominacion = customerDetail.Names,
                    ClienteEmail = "i2317251@continental.edu.pe",
                    TotalGravada = nubefactItems.Sum(i => i.Subtotal),
                    TotalIgv = nubefactItems.Sum(i => i.Igv),
                    Total = totalMat,
                    Items = nubefactItems
                };

                Console.WriteLine("[Nubefact] Enviando solicitud de boleta a Nubefact");
                var nubefactResponse = await _nubefactService.EmitirComprobante(nubefactRequest);

                if (!string.IsNullOrEmpty(nubefactResponse.Errors))
                    throw new Exception($"Error al emitir boleta electrónica: {nubefactResponse.Errors}");

                Console.WriteLine($"[Nubefact] Boleta emitida exitosamente: {nubefactResponse.Serie}-{nubefactResponse.Numero}");

                // Crear registro del recibo en la base de datos
                var receiptRequest = new ReceiptRequest
                {
                    CustomerId = order.CustomerId,
                    OrderId = order.Id,
                    CompanyId = 1,
                    ReceiptType = "Boleta",
                    Amount = nubefactRequest.TotalGravada,
                    Igv = nubefactRequest.TotalIgv,
                    Total = nubefactRequest.Total,
                    State = "Emitido",
                    ReceiptNumber = $"{nubefactResponse.Serie}-{nubefactResponse.Numero}",
                    IssueDate = DateTime.UtcNow,
                    PdfUrl = nubefactResponse.PdfUrl
                };

                var receipt = await _receiptService.AddAsync(receiptRequest);

                // 1. Descargar PDF desde Nubefact
                Console.WriteLine("[DEBUG] Descargando PDF de Nubefact...");
                // Procesar PDF y enviar email (el mismo método)
                await ReceiptHelper.ProcessPdfAndSendEmail(
                    nubefactResponse.PdfUrl,
                    receipt.ReceiptNumber,
                    order.CustomerId,
                    _receiptService);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR Nubefact] Error durante la generación de boleta electrónica: {ex.Message}");
                throw;
            }
        }

    }
}