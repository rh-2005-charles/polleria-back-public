using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Responses
{
    public class CardResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool State { get; set; }
        public List<DayOfWeek> DayAvailable { get; set; } = new List<DayOfWeek>();
        public List<int> ProductIds { get; set; } = new List<int>();
    }

    public class CardStateUpdateResponse
    {
        public int Id { get; set; }
        public bool State { get; set; }
    }

    public class CardavailableResponse
    {
        public string? Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool State { get; set; }
        public List<DayOfWeek> DayAvailable { get; set; } = new List<DayOfWeek>();
    }
}

