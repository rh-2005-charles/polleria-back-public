using System.Text.Json;
using ic_tienda_business.Dtos.Requests.Voucher;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_business.IServices;
using ic_tienda_utils.Utilities;

namespace ic_tienda_business.Helpers
{
    public class ReceiptHelper
    {
        public static List<ItemRequest> GenerateNubefactItems(
        OrderResponse order,
        IEnumerable<OrderDetailResponse> orderDetails,
        out decimal totalMat)
        {
            var nubefactItems = new List<ItemRequest>();
            totalMat = 0;

            foreach (var item in orderDetails)
            {
                // Producto principal
                var mainProduct = new ItemRequest
                {
                    Descripcion = item.ProductName ?? "Producto sin nombre",
                    Cantidad = item.ProductQuantity,
                    ValorUnitario = Math.Round(item.ProductPrice / 1.18m, 2),
                    PrecioUnitario = item.ProductPrice,
                    Subtotal = Math.Round((item.ProductPrice / 1.18m) * item.ProductQuantity, 2),
                    Igv = Math.Round((item.ProductPrice / 1.18m) * item.ProductQuantity * 0.18m, 2),
                    Total = Math.Round(item.ProductPrice * item.ProductQuantity, 2)
                };
                nubefactItems.Add(mainProduct);
                totalMat += mainProduct.Total;

                // Procesar opciones
                if (!string.IsNullOrEmpty(item.Options) && item.Options != "{}")
                {
                    try
                    {
                        var options = JsonSerializer.Deserialize<ProductOptions>(item.Options);
                        var processedOptions = options?.GetOptions() ?? new Dictionary<string, List<ProductOptionItem>>();

                        if (processedOptions.Any())
                        {
                            foreach (var optionGroup in processedOptions)
                            {
                                foreach (var optionItem in optionGroup.Value)
                                {
                                    var optionProduct = new ItemRequest
                                    {
                                        Descripcion = $"{optionGroup.Key}: {optionItem.Name}",
                                        Cantidad = optionItem.Quantity,
                                        ValorUnitario = Math.Round(optionItem.Price / 1.18m, 2),
                                        PrecioUnitario = optionItem.Price,
                                        Subtotal = Math.Round((optionItem.Price / 1.18m) * optionItem.Quantity, 2),
                                        Igv = Math.Round((optionItem.Price / 1.18m) * optionItem.Quantity * 0.18m, 2),
                                        Total = Math.Round(optionItem.Price * optionItem.Quantity, 2)
                                    };
                                    nubefactItems.Add(optionProduct);
                                    totalMat += optionProduct.Total;
                                }
                            }
                        }
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"[ERROR] No se pudo deserializar opciones: {ex.Message}");
                        throw new Exception($"Formato de opciones inválido para el producto {item.ProductId}: {ex.Message}");
                    }
                }
            }

            // Agregar envío si aplica
            if (order.PriceShipping > 0)
            {
                var shippingItem = new ItemRequest
                {
                    Descripcion = "COSTO DE ENVÍO",
                    Cantidad = 1,
                    ValorUnitario = Math.Round(order.PriceShipping.Value / 1.18m, 2),
                    PrecioUnitario = order.PriceShipping.Value,
                    Subtotal = Math.Round(order.PriceShipping.Value / 1.18m, 2),
                    Igv = Math.Round((order.PriceShipping.Value / 1.18m) * 0.18m, 2),
                    Total = order.PriceShipping.Value
                };
                nubefactItems.Add(shippingItem);
                totalMat += shippingItem.Total;
            }

            return nubefactItems;
        }

        public static async Task ProcessPdfAndSendEmail(
            string pdfUrl,
            string receiptNumber,
            int customerId,
            IReceiptService receiptService)
        {
            Console.WriteLine("[DEBUG] Descargando PDF de Nubefact...");
            using (var httpClient = new HttpClient())
            {
                var pdfBytes = await httpClient.GetByteArrayAsync(pdfUrl);

                // Guardar temporalmente (opcional)
                var tempPdfPath = Path.Combine(Path.GetTempPath(), $"{receiptNumber}.pdf");
                await File.WriteAllBytesAsync(tempPdfPath, pdfBytes);
                Console.WriteLine($"[DEBUG] PDF guardado en: {tempPdfPath}");

                // Enviar por correo
                var formFile = pdfBytes.CreateFormFile($"{receiptNumber}.pdf");
                await receiptService.SendReceiptEmailAsync(customerId, formFile);

                // Eliminar archivo temporal
                File.Delete(tempPdfPath);
                Console.WriteLine("[DEBUG] PDF temporal eliminado.");
            }
        }
    }
}