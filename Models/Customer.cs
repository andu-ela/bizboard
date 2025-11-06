using System.Text.Json.Serialization;

namespace Finlab.Models
{
    public class Customer
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }   // ✅ Changed from long → string

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("phone")]
        public string? Phone { get; set; }

        [JsonPropertyName("created")]
        public DateTime? Created { get; set; }

        [JsonPropertyName("tags")]
        public List<string>? Tags { get; set; }
    }

    public class CustomersResponse
    {
        [JsonPropertyName("data")]
        public List<Customer>? Data { get; set; }
    }
}
