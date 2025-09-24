using System.Text.Json;
using System.Text.Json.Serialization;

namespace ic_tienda_business.Dtos.Responses
{
    public class OptionResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public bool? IsMultiple { get; set; }
    }

    public class OptionAndDetailResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public bool? IsMultiple { get; set; }
        public List<OptionDetailResponse> OptionDetails { get; set; } = new List<OptionDetailResponse>();
    }

    public class ProductOptionItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
    }

    public class ProductOptions
    {
        [JsonExtensionData]
        public Dictionary<string, JsonElement>? ExtensionData { get; set; } = new Dictionary<string, JsonElement>();

        public Dictionary<string, List<ProductOptionItem>> GetOptions()
        {
            var options = new Dictionary<string, List<ProductOptionItem>>();

            if (ExtensionData == null || ExtensionData.Count == 0)
            {
                Console.WriteLine("[DEBUG] No hay opciones o el objeto de opciones está vacío");
                return options;
            }

            foreach (var category in ExtensionData)
            {
                try
                {
                    var items = JsonSerializer.Deserialize<List<ProductOptionItem>>(category.Value.GetRawText());
                    if (items != null && items.Any())
                    {
                        options.Add(category.Key, items);
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"[ERROR] No se pudo deserializar opciones de la categoría {category.Key}: {ex.Message}");
                    // Continuar con las siguientes categorías
                }
            }

            return options;
        }
    }
}