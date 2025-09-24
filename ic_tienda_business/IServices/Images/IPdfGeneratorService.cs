using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ic_tienda_business.Dtos.Otros;

namespace ic_tienda_business.IServices.Images
{
    public interface IPdfGeneratorService
    {
        Task<byte[]> GenerateReceiptPdfAsync(ReceiptPdfResponse receiptData);
    }
}