using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Finlab.Models.DTOs
{
    public class OrdersResponse
    {
        [JsonPropertyName("data")]
        public List<Order>? Data { get; set; }
    }

    public class Order
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("number")]
        public string OrderNumber { get; set; } = string.Empty;

        [JsonPropertyName("customerId")]
        public string? CustomerId { get; set; }

        [JsonPropertyName("totalWithVat")]
        public decimal TotalWithVat { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}
