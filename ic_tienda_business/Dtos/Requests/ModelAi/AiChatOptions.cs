using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ic_tienda_business.Dtos.Requests.ModelAi
{
    public class AiChatOptions
    {
        public const string SectionName = "OpenRouter";

        public string ApiKey { get; set; }
        public string Referer { get; set; }
        public string AppName { get; set; }
    }
}