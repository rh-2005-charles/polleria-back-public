using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests
{
    public class CardRequest
    {
        //public int Id { get; set; }
        public string? Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool State { get; set; }
        public List<DayOfWeek> DayAvailable { get; set; } = new List<DayOfWeek>();
        public List<int> ProductIds { get; set; } = new List<int>();
    }

    public class CardStateUpdateRequest
    {
         public int Id { get; set; }
        public bool Status { get; set; }
    }

    public class CardavailableRequest
    {
        public string? Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool Status { get; set; }
        public List<DayOfWeek> AvailableDays { get; set; } = new List<DayOfWeek>();
    }
}