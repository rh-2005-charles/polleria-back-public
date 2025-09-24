using ic_tienda_business.Dtos.Responses.ModelAi;
using ic_tienda_business.IServices.ModelAi;

namespace ic_tienda_data.Services.ModelAi
{
    public class QuestionService : IQuestionService
    {
        public AnalyzingQuestionResponse AnalyzingQuestionAI(string question)
        {

            var normalizedQuestion = question.ToLower().Trim();
            var currentDate = DateTime.Now;

            // Detectar si la pregunta es sobre ventas, cantidad o ambas
            bool isVentas = ContainsAny(normalizedQuestion, ["vender", "ventas", "venta", "venderé", "venderemos", "vendemos", "ingresos", "dinero", "soles", "ventas"]);

            bool isCantidad = ContainsAny(normalizedQuestion, ["pedidos", "ordenes", "cantidad", "productos", "unidades", "cantidad", "pedir", "solicitar", "comprar"]);

            string endPointType = isVentas ? "ventas" : "cantidad";
            bool needsBoth = isVentas && isCantidad;

            // Inicializar la respuesta
            var response = new AnalyzingQuestionResponse
            {
                EndPointType = endPointType,
                NeedsBoth = needsBoth
            };

            // Patrones para día
            if (ContainsAny(normalizedQuestion, ["hoy", "este día", "día de hoy", "hoy día"]))
            {
                response.EndPoint = "dia";
                response.Fecha = currentDate.ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["mañana", "día de mañana"]))
            {
                response.EndPoint = "dia";
                response.Fecha = currentDate.AddDays(1).ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["pasado mañana", "día pasado mañana"]))
            {
                response.EndPoint = "dia";
                response.Fecha = currentDate.AddDays(2).ToString("yyyy-MM-dd");
                return response;
            }

            // Patrones para semana
            if (ContainsAny(normalizedQuestion, ["esta semana", "semana actual", "semana en curso"]))
            {
                response.EndPoint = "semana";
                response.Fecha = currentDate.ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["próxima semana", "siguiente semana", "semana que viene"]))
            {
                response.EndPoint = "semana";
                response.Fecha = currentDate.AddDays(7).ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["semana pasada", "semana anterior"]))
            {
                response.EndPoint = "semana";
                response.Fecha = currentDate.AddDays(-7).ToString("yyyy-MM-dd");
                return response;
            }

            // Patrones para mes
            if (ContainsAny(normalizedQuestion, ["este mes", "mes actual", "mes en curso"]))
            {
                response.EndPoint = "mes";
                response.Fecha = currentDate.ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["próximo mes", "siguiente mes", "mes que viene"]))
            {
                response.EndPoint = "mes";
                response.Fecha = currentDate.AddMonths(1).ToString("yyyy-MM-dd");
                return response;
            }

            if (ContainsAny(normalizedQuestion, ["mes pasado", "mes anterior"]))
            {
                response.EndPoint = "mes";
                response.Fecha = currentDate.AddMonths(-1).ToString("yyyy-MM-dd");
                return response;
            }

            // Búsqueda de fechas específicas
            var dateMatch = System.Text.RegularExpressions.Regex.Match(normalizedQuestion, @"(\d{1,2}) de (\w+)");

            if (dateMatch.Success)
            {
                var day = int.Parse(dateMatch.Groups[1].Value);
                var month = ParseMonth(dateMatch.Groups[2].Value);
                var year = currentDate.Year;

                if (month < currentDate.Month && currentDate.Month == 12)
                {
                    year++;
                }

                response.EndPoint = "dia";
                response.Fecha = new DateTime(year, month, day).ToString("yyyy-MM-dd");
                return response;
            }

            // Preguntas combinadas (ventas y cantidad)
            if (ContainsAny(normalizedQuestion, ["cuántos pedidos con relación a ventas", "pedidos y ventas", "ventas y pedidos", "relación ventas pedidos"]))
            {
                response.EndPointType = "ambos";
                response.EndPoint = "semana";
                response.Fecha = currentDate.ToString("yyyy-MM-dd");
                response.NeedsBoth = true;
                return response;
            }

            // Default: predicción para hoy
            // response.EndPointType = endPointType;
            response.EndPoint = "dia";
            response.Fecha = currentDate.ToString("yyyy-MM-dd");
            //response.NeedsBoth = needsBoth;
            return response;

        }

        private bool ContainsAny(string text, string[] patterns)
        {
            return patterns.Any(pattern => text.Contains(pattern));
        }

        private int ParseMonth(string monthText)
        {
            var months = new Dictionary<string, int>
        {
            {"enero", 1}, {"febrero", 2}, {"marzo", 3}, {"abril", 4},
            {"mayo", 5}, {"junio", 6}, {"julio", 7}, {"agosto", 8},
            {"septiembre", 9}, {"octubre", 10}, {"noviembre", 11}, {"diciembre", 12},
            {"ene", 1}, {"feb", 2}, {"mar", 3}, {"abr", 4},
            {"may", 5}, {"jun", 6}, {"jul", 7}, {"ago", 8},
            {"sep", 9}, {"oct", 10}, {"nov", 11}, {"dic", 12}
        };

            return months.TryGetValue(monthText.ToLower(), out int month) ? month : DateTime.Now.Month;
        }
    }
}