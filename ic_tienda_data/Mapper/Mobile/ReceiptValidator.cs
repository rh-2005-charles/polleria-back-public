using System.Text.Json;
using ic_tienda_business.Dtos.Responses;

namespace ic_tienda_data.Mapper.Mobile
{
    public class ReceiptValidator
    {
        public static void ValidateCommonData(
        OrderResponse order,
        CustomerDetailResponse customerDetail,
        CompanyResponse company,
        IEnumerable<OrderDetailResponse> orderDetails)
        {
            Console.WriteLine("[Validación] Verificando datos básicos");

            if (order == null) throw new Exception("El pedido no puede ser nulo");
            if (customerDetail == null) throw new Exception("Los detalles del cliente no pueden ser nulos");
            if (company == null) throw new Exception("Los datos de la empresa no pueden ser nulos");
            if (orderDetails == null || !orderDetails.Any()) throw new Exception("El pedido no tiene items/detalles");

            Console.WriteLine("[Validación] Verificando datos de la empresa emisora");
            if (string.IsNullOrEmpty(company.Ruc) || company.Ruc.Length != 11)
                throw new Exception($"RUC de la empresa no válido: {company.Ruc}");
            if (string.IsNullOrEmpty(company.Name))
                throw new Exception("La empresa no tiene nombre registrado");

            Console.WriteLine("[Validación] Verificando items del pedido");
            foreach (var item in orderDetails)
            {
                if (string.IsNullOrEmpty(item.ProductName) || item.ProductName.Length < 3)
                    throw new Exception($"Descripción de producto inválida para el item {item.ProductId}");
                if (item.ProductQuantity <= 0)
                    throw new Exception($"Cantidad inválida ({item.ProductQuantity}) para producto {item.ProductId}");
                if (item.ProductPrice <= 0)
                    throw new Exception($"Precio inválido ({item.ProductPrice}) para producto {item.ProductId}");
            }
        }

        public static void ValidateInvoiceCustomer(CustomerDetailResponse customerDetail)
        {
            Console.WriteLine("[Validación Factura] Verificando datos del cliente");

            if (customerDetail.DocumentType?.ToUpper() != "RUC")
                throw new Exception($"Para facturas electrónicas el cliente debe tener RUC. Tipo recibido: {customerDetail.DocumentType}");

            if (string.IsNullOrEmpty(customerDetail.DocumentNumber) || customerDetail.DocumentNumber.Length != 11)
                throw new Exception($"RUC del cliente no válido: {customerDetail.DocumentNumber}");

            if (string.IsNullOrEmpty(customerDetail.Names) || customerDetail.Names.Length < 3)
                throw new Exception($"Nombre/Razón Social del cliente no válido: {customerDetail.Names}");

            if (string.IsNullOrEmpty(customerDetail.FiscalAddress) || customerDetail.FiscalAddress.Length < 5)
                throw new Exception($"Dirección fiscal debe tener al menos 10 caracteres. Actual: {customerDetail.FiscalAddress}");
        }

        public static void ValidateTotals(OrderResponse order, IEnumerable<OrderDetailResponse> orderDetails)
        {
            Console.WriteLine("[Validación] Verificando cálculos de totales");

            decimal totalCalculado = 0;

            foreach (var od in orderDetails)
            {
                // Total del producto base
                decimal subtotalProducto = od.ProductPrice * od.ProductQuantity;

                // Sumar opciones si existen
                decimal subtotalOpciones = 0;
                if (!string.IsNullOrWhiteSpace(od.Options))
                {
                    try
                    {
                        var productOptions = JsonSerializer.Deserialize<ProductOptions>(od.Options);
                        var options = productOptions?.GetOptions();

                        if (options != null)
                        {
                            foreach (var category in options)
                            {
                                foreach (var item in category.Value)
                                {
                                    subtotalOpciones += item.Price * item.Quantity;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] No se pudieron deserializar las opciones para el producto ID {od.ProductId}: {ex.Message}");
                        // Puedes decidir lanzar una excepción o continuar
                    }
                }

                // Sumar al total general
                totalCalculado += subtotalProducto + subtotalOpciones;
            }

            // Sumar envío
            totalCalculado += order.PriceShipping ?? 0;

            // Validar diferencia menor a 0.01
            if (Math.Abs(totalCalculado - order.TotalAmount) > 0.01m)
            {
                throw new Exception($"Total del pedido ({order.TotalAmount}) no coincide con suma de productos + opciones + delivery ({totalCalculado})");
            }
        }

    }
}