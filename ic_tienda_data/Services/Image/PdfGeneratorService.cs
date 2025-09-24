using System.Globalization;
using ic_tienda_business.Dtos.Otros;
using ic_tienda_business.IServices.Images;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Previewer;

namespace ic_tienda_data.Services.Image
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        public async Task<byte[]> GenerateReceiptPdfAsync(ReceiptPdfResponse receiptData)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .AlignCenter()
                        .Text("RECIBO DE PAGO")
                        .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            // Informacion de la Empresa
                            column.Item().BorderBottom(1).PaddingBottom(5).Column(col =>
                            {
                                col.Item().Text($"Empresa: {receiptData.Company?.Name}");
                                col.Item().Text($"RUC: {receiptData.Company?.Ruc}");
                                col.Item().Text($"Direccion: {receiptData.Company?.Location}");
                            });

                            //Informacion del Cliente
                            column.Item().BorderBottom(1).PaddingBottom(5).Column(col =>
                            {
                                col.Item().Text($"Cliente: {receiptData.Customer?.Names}");
                                col.Item().Text($"Tipo Doc.: {receiptData.Customer?.DocumentType}");
                                col.Item().Text($"Numero: {receiptData.Customer?.DocumentNumber}");
                            });

                            // Detalles del recibo
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(10, Unit.Millimetre); // N°
                                    columns.RelativeColumn(3); // Descripción
                                    columns.RelativeColumn(); // Cantidad
                                    columns.RelativeColumn(); // Precio Unit.
                                    columns.RelativeColumn(); // Total
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("#");
                                    header.Cell().Text("Descripcion");
                                    header.Cell().AlignRight().Text("Cantidad");
                                    header.Cell().AlignRight().Text("P. Unitario");
                                    header.Cell().AlignRight().Text("Total");

                                    header.Cell().ColumnSpan(5).PaddingTop(5).BorderBottom(1).BorderColor(Colors.Black);
                                });


                                // Productos
                                foreach (var (item, index) in receiptData.OrderDetails.Select((item, index) => (item, index)))
                                {
                                    table.Cell().Element(CellStyle).Text(index + 1);
                                    table.Cell().Element(CellStyle).Text(item.ProductName);
                                    table.Cell().Element(CellStyle).AlignRight().Text(item.ProductQuantity.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text(item.ProductPrice.ToString("C", new CultureInfo("es-PE")));
                                    table.Cell().Element(CellStyle).AlignRight().Text(item.SubTotal.ToString("C", new CultureInfo("es-PE")));

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                }
                            });

                            column.Item().AlignRight().Column(col =>
                            {
                                col.Item().Text($"Subtotal: {receiptData.Receipt.Amount.ToString("C", new CultureInfo("es-PE"))}");
                                col.Item().Text($"IGV (18%): {receiptData.Receipt.Igv?.ToString("C", new CultureInfo("es-PE"))}");
                                col.Item().Text($"Total: {receiptData.Receipt.Total.ToString("C", new CultureInfo("es-PE"))}").Bold();


                            });

                            // Informacion adicional
                            column.Item().PaddingTop(10).Column(col =>
                            {
                                col.Item().Text($"Nº Recibo: {receiptData.Receipt.ReceiptNumber}");
                                col.Item().Text($"Fecha de Emisión: {receiptData.Receipt.IssueDate:dd/MM/yyyy}");
                                //col.Item().Text($"Estado: {receiptData.Receipt.State}");
                            });
                        });
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Gracias por su compra!");
                            x.CurrentPageNumber();
                        });
                });
            });


            //#if DEBUG
            //            await document.ShowInPreviewerAsync();
            //#endif

            // Genera el PDF como antes
            return document.GeneratePdf();

        }
    }
}