using System.Text.Json.Serialization;

namespace Finlab.Models
{
    public class Order
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }   // string is safer because API sometimes returns GUIDs

        [JsonPropertyName("number")]
        public string? Number { get; set; }

        [JsonPropertyName("created")]
        public DateTime? Created { get; set; }

        [JsonPropertyName("priceTotal")]
        public decimal? PriceTotal { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("note")]
        public string? Note { get; set; }
    }

    public class OrdersResponse
    {
        [JsonPropertyName("data")]
        public List<Order>? Data { get; set; }
    }
}
