using Microsoft.AspNetCore.Http;

namespace ic_tienda_business.Dtos.Requests
{
    public class CompanyRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneN { get; set; }
        public string? Ruc { get; set; }
        public string? Location { get; set; }
        public IFormFile? ImgPath { get; set; }

        public TimeSpan? BusinessOpeningTimeLab { get; set; }
        public TimeSpan? BusinessClosingTimeLab { get; set; }

        public TimeSpan? BusinessOpeningTimeFin { get; set; }
        public TimeSpan? BusinessClosingTimeFin { get; set; }
        public List<DayOfWeek>? BusinessDays { get; set; } = new List<DayOfWeek>();
    }
}