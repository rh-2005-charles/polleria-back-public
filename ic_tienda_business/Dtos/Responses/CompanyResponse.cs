using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class CompanyResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Ruc { get; set; }
        public string? Location { get; set; }
        public string? PhoneN { get; set; }
        public string? ImgPath { get; set; }
        public TimeSpan? BusinessOpeningTimeLab { get; set; }
        public TimeSpan? BusinessClosingTimeLab { get; set; }
        public TimeSpan? BusinessOpeningTimeFin { get; set; }
        public TimeSpan? BusinessClosingTimeFin { get; set; }
        public List<DayOfWeek>? BusinessDays { get; set; } = new List<DayOfWeek>();
    }
}