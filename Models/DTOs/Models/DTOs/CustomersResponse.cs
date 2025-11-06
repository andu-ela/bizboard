using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Finlab.Models.DTOs
{
    public class CustomersResponse
    {
        [JsonPropertyName("data")]
        public List<Customer>? Data { get; set; }
    }

    public class Customer
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone")]
        public string? Phone { get; set; }
    }
}
