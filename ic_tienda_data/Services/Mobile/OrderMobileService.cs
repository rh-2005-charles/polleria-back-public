using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Requests.Mobile;
using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.Dtos.Responses.Mobile;
using ic_tienda_business.Helpers;
using ic_tienda_business.IRepositories;
using ic_tienda_business.IRepositories.Mobile;
using ic_tienda_business.IServices;
using ic_tienda_business.IServices.Mobile;
using ic_tienda_business.IServices.Voucher;
using ic_tienda_data.Mapper.Mobile;

namespace ic_tienda_data.Services.Mobile
{
    public class OrderMobileService : IOrderMobileService
    {
        private readonly IOrderMobileRepository _orderMobile;
        private readonly IReceiptService _receiptService;
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerDetailRepository _customerDetailRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly INubefactService _nubefactService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IFCMService _fCMService;
        public OrderMobileService(
            IOrderMobileRepository orderMobileRepository,
            IReceiptService receiptService,
            IOrderRepository orderRepository,
            ICustomerDetailRepository customerDetailRepository,
            ICompanyRepository companyRepository,
            IOrderDetailRepository orderDetailRepository,
            INubefactService nubefactService,
            ICustomerRepository customerRepository,
            IFCMService fCMService
        )
        {
            _orderMobile = orderMobileRepository;
            _receiptService = receiptService;
            _orderRepository = orderRepository;
            _customerDetailRepository = customerDetailRepository;
            _companyRepository = companyRepository;
            _orderDetailRepository = orderDetailRepository;
            _nubefactService = nubefactService;
            _customerRepository = customerRepository;
            _fCMService = fCMService;
        }

        public async Task<PaginatedResponse<OrderResponse>> GetAllInProcessDeliveryAsync(QueryObjectOrder query)
        {
            return await _orderMobile.GetAllInProcessDeliveryAsync(query);
        }


        public async Task<PaginatedResponse<OrderFullDetailsResponse>> GetAllOrdersAsync(QueryObjectOrder query)
        {
            return await _orderMobile.GetAllOrdersWithDetailsAsync(query);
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

            if (existingOrder.State != "Listo para envio" && request.NewState == "Listo para envio")
            {
                Console.WriteLine($"Enviando notificación para el pedido ID: {orderId}");

                await _fCMService.SendOrderReadyNotification(orderId);
                Console.WriteLine($"Notificación enviada.");
            } 

            Console.WriteLine($"Estado del pedido {orderId} actualizado a {request.NewState}");

            // Si el pedido pasó a "Finalizado", generamos el recibo automáticamente
            if (existingOrder.State != "Finalizado" && request.NewState == "Finalizado")
            {
                Console.WriteLine($"Generando comprobante para el pedido con Id: {orderId}");

                try
                {
                    var updatedOrder = await _orderRepository.GetByIdAsync(orderId);
                    // var customerDetail = await _customerDetailRepository.GetByIdAsync(updatedOrder.CustomerId);
                    var customerDetail = await _customerRepository.GetCustomerDetailsAsync(updatedOrder.CustomerId);

                    if (customerDetail == null)
                    {
                        throw new Exception("No se puede finalizar el pedido: detalles del cliente no encontrados.");
                    }

                    var company = await _companyRepository.GetByIdAsync(1);
                    var orderDetail = await _orderDetailRepository.GetByOrderIdDetailAsync(updatedOrder.Id);


                    // Validar TotalAmount con la suma de subtotal mas envio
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
                        await _orderMobile.UpdateOrderStateAsync(orderId, new UpdateOrderStateRequest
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
                    throw;
                }

            }

            return true;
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

                Console.WriteLine("Numero que se asigna a comprobante", numero);
                // Generar items usando el helper
                var nubefactItems = ReceiptHelper.GenerateNubefactItems(order, orderDetails, out decimal totalMat);

                // Validación final de totales
                if (Math.Abs(totalMat - order.TotalAmount) > 0.1m)
                {
                    throw new Exception($"Discrepancia en totales. Calculado: {totalMat}, SubTotals: {orderDetails.Sum(od => od.SubTotal)}, Pedido: {order.TotalAmount}");
                }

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

                // Descargar PDF desde Nubefact y enviar email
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
                    "CARNET DE EXTRANJERÍA" => 4,
                    "PASAPORTE" => 7,
                    _ => throw new Exception($"Tipo de documento del cliente no válido: {customerDetail.DocumentType}")
                };

                // Pasaporte
                // CARNET DE EXTRANJERÍA

                // Carné de Extranjería

                var receiptNumber = await _receiptService.GetNextReceiptNumberAsync("Boleta");
                var numero = int.Parse(receiptNumber.Split('-').Last());

                Console.WriteLine("[DEBUG] Iniciando cálculo de totales");
                Console.WriteLine($"Número para Nubefact: {numero}");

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

                // Descargar PDF desde Nubefact y enviar email
                Console.WriteLine("[DEBUG] Descargando PDF de Nubefact...");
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