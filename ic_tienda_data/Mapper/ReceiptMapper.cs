using ic_tienda_business.Dtos.Requests;
using ic_tienda_business.Dtos.Responses;
using ic_tienda_data.sources.BaseDeDatos.Models;

namespace ic_tienda_data.Mapper
{
    public static class ReceiptMapper
    {
        public static ReceiptResponse ToReceiptResponse(this Receipt receipt)
        {
#pragma warning disable CS8602
            return new ReceiptResponse
            {
                Id = receipt.Id,
                CustomerId = receipt.CustomerId,
                OrderId = receipt.OrderId,
                CompanyId = receipt.CompanyId,
                ReceiptType = receipt.ReceiptType,
                Amount = receipt.Amount,
                Igv = receipt.Igv,
                Total = receipt.Total,
                State = receipt.State,
                ReceiptNumber = receipt.ReceiptNumber,
                IssueDate = receipt.IssueDate,
                PdfUrl = receipt.PdfUrl,
                ReceiptDetailResponses = receipt.Order.OrderDetails.Select(d => d.ToReceiptDetailResponse()).ToList()
            };
        }
#pragma warning restore CS8602

        public static ReceiptDetailResponse ToReceiptDetailResponse(this OrderDetail orderDetail)
        {
            return new ReceiptDetailResponse
            {
                ProductQuantity = orderDetail.ProductQuantity,
                ProductName = orderDetail.ProductName,
                Comment = orderDetail.Comment,
                Options = orderDetail.Options,
                ProductPrice = orderDetail.ProductPrice,
                SubTotal = orderDetail.SubTotal
            };
        }

        public static Receipt ToReceiptEntity(this ReceiptRequest receiptRequest)
        {
            return new Receipt
            {
                CustomerId = receiptRequest.CustomerId,
                OrderId = receiptRequest.OrderId,
                ReceiptType = receiptRequest.ReceiptType,
                CompanyId = receiptRequest.CompanyId,
                Amount = receiptRequest.Amount,
                Igv = receiptRequest.Igv,
                Total = receiptRequest.Total,
                State = receiptRequest.State,
                ReceiptNumber = receiptRequest.ReceiptNumber,
                IssueDate = DateTime.UtcNow,
                PdfUrl = receiptRequest.PdfUrl
            };
        }

        public static ReceiptResponse ToReceiptResponseTwo(this Receipt receipt)
        {
            return new ReceiptResponse
            {
                Id = receipt.Id,
                CustomerId = receipt.CustomerId,
                OrderId = receipt.OrderId,
                CompanyId = receipt.CompanyId,
                ReceiptType = receipt.ReceiptType,
                Amount = receipt.Amount,
                Igv = receipt.Igv,
                Total = receipt.Total,
                State = receipt.State,
                ReceiptNumber = receipt.ReceiptNumber,
                IssueDate = receipt.IssueDate,
                PdfUrl = receipt.PdfUrl,
            };
        }


        public static ReceiptResponse ToReceiptResponseTree(this Receipt receipt)
        {
            return new ReceiptResponse
            {
                Id = receipt.Id,
                CustomerId = receipt.CustomerId,
                CustomerName = receipt.Customer?.CustomerDetail?.Names,
                OrderId = receipt.OrderId,
                CompanyId = receipt.CompanyId,
                ReceiptType = receipt.ReceiptType,
                Amount = receipt.Amount,
                Igv = receipt.Igv,
                Total = receipt.Total,
                State = receipt.State,
                ReceiptNumber = receipt.ReceiptNumber,
                IssueDate = receipt.IssueDate,
                PdfUrl = receipt.PdfUrl,
            };
        }
    }
}