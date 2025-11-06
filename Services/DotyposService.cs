using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Finlab.Data;
using Finlab.Models;
using Newtonsoft.Json;
using Finlab.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Aliases to avoid conflicts
using DTOCustomer = Finlab.Models.DTOs.Customer;
using DTOOrder = Finlab.Models.DTOs.Order;
using DTOCustomersResponse = Finlab.Models.DTOs.CustomersResponse;
using DTOOrdersResponse = Finlab.Models.DTOs.OrdersResponse;

namespace Finlab.Services
{
    public class DotyposService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        // ✅ Configuration fields
        private readonly string _baseUrl;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _cloudId;

        public DotyposService(HttpClient httpClient, IConfiguration config, ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _config = config;
            _context = context;

            _baseUrl = (_config["Dotypos:BaseUrl"] ?? "https://api.dotykacka.cz/v2").TrimEnd('/');
            _clientId = _config["Dotypos:ClientId"] ?? throw new Exception("Missing Dotypos ClientId in configuration.");
            _clientSecret = _config["Dotypos:ClientSecret"] ?? throw new Exception("Missing Dotypos ClientSecret in configuration.");
            _cloudId = _config["Dotypos:CloudId"] ?? throw new Exception("Missing Dotypos CloudId in configuration.");
        }

        // 🔐 Generate access token
        public async Task<string> GetAccessTokenAsync()
        {
            var refreshToken = _config["Dotypos:RefreshToken"] ?? throw new Exception("Missing Dotypos RefreshToken.");

            var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/signin/token");
            request.Headers.Authorization = new AuthenticationHeaderValue("User", refreshToken);
            request.Content = new StringContent(JsonConvert.SerializeObject(new { cloudId = _cloudId }), Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Token request failed: {response.StatusCode} - {content}");

            var tokenResponse = JsonConvert.DeserializeObject<DotyposAuthResponse>(content);
            return tokenResponse?.AccessToken ?? throw new Exception("Access token not found in response.");
        }

        // 👥 Fetch customers
        public async Task<List<DTOCustomer>> GetCustomersAsync()
        {
            string token = await GetAccessTokenAsync();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/clouds/{_cloudId}/customers");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Customers request failed: {response.StatusCode} - {content}");

            var customersResponse = JsonConvert.DeserializeObject<DTOCustomersResponse>(content);
            return customersResponse?.Data ?? new List<DTOCustomer>();
        }

        // 🧾 Manual fetch for quick testing
        public async Task<object> GetOrdersAsync()
        {
            string token = await GetAccessTokenAsync();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/clouds/{_cloudId}/orders?page=1&perPage=5");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Orders request failed: {response.StatusCode} - {json}");

            Console.WriteLine("===== DOTYPOS ORDER SAMPLE =====");
            Console.WriteLine(json.Substring(0, Math.Min(json.Length, 1000)));
            Console.WriteLine("================================");

            return JsonConvert.DeserializeObject(json);
        }

        // 💰 Import sales into Incomes (REAL
        // 💰 Import sales into Incomes (REAL)


// 💰 Import sales into Incomes (REAL)
public async Task ImportSalesAsIncomeAsync()
{
    Console.WriteLine("🚀 Starting POS sales import from Dotypos...");

    try
    {
        string token = await GetAccessTokenAsync();
        var ordersUrl = $"{_baseUrl}/clouds/{_cloudId}/orders?page=1&perPage=100";

        var request = new HttpRequestMessage(HttpMethod.Get, ordersUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"❌ POS sync error: Orders request failed: {response.StatusCode}");
            return;
        }

        var content = await response.Content.ReadAsStringAsync();
        var orders = JsonConvert.DeserializeObject<dynamic>(content)?["data"];

        if (orders == null || orders.Count == 0)
        {
            Console.WriteLine("⚠️ No orders found.");
            return;
        }

        foreach (var order in orders)
        {
            try
            {
                string orderId = order["id"]?.ToString();
                decimal amount = Convert.ToDecimal(order["totalValueRounded"] ?? 0);
                DateTime created = DateTime.Parse(order["created"]?.ToString() ?? DateTime.UtcNow.ToString());
                string category = "Sales";
                string source = "POS";
                string paymentMethod = "Unknown";

                // 🧠 Fetch payment method
                try
                {
                    var paymentUrl = $"{_baseUrl}/clouds/{_cloudId}/orders/{orderId}/payments";
                    var payReq = new HttpRequestMessage(HttpMethod.Get, paymentUrl);
                    payReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var payRes = await _httpClient.SendAsync(payReq);
                    if (payRes.IsSuccessStatusCode)
                    {
                        var payJson = await payRes.Content.ReadAsStringAsync();
                        var payData = JsonConvert.DeserializeObject<dynamic>(payJson)?["data"];
                        if (payData != null && payData.Count > 0)
                        {
                            paymentMethod =
                                payData[0]?["type"]?.ToString() ??
                                payData[0]?["paymentType"]?.ToString() ??
                                payData[0]?["method"]?.ToString() ??
                                "Unknown";
                        }
                    }
                }
                catch (Exception payEx)
                {
                    Console.WriteLine($"⚠️ Payment fetch failed for order {orderId}: {payEx.Message}");
                }

                // ✅ Default fallbacks
                if (paymentMethod == "Unknown" || string.IsNullOrWhiteSpace(paymentMethod))
                {
                    string? orderType = order["type"]?.ToString()?.ToLower();
                    if (orderType?.Contains("cash") == true) paymentMethod = "Cash";
                    else if (orderType?.Contains("card") == true || orderType?.Contains("bank") == true)
                        paymentMethod = "Card";
                    else paymentMethod = "Cash";
                }

                // ✅ Save POS order
                var existingPos = await _context.PosOrders.FirstOrDefaultAsync(x => x.OrderId == orderId);
                if (existingPos == null)
                {
                    _context.PosOrders.Add(new PosOrder
                    {
                        OrderId = orderId,
                        Total = amount,
                        Created = created,
                        PaymentMethod = paymentMethod
                    });
                }
                else
                {
                    existingPos.PaymentMethod = paymentMethod;
                    existingPos.Total = amount;
                    existingPos.Created = created;
                }

                // ✅ Create income if not exists
                bool exists = await _context.Incomes.AnyAsync(x => x.ReferenceNumber == orderId);
                if (!exists)
                {
                    _context.Incomes.Add(new Income
                    {
                        ReferenceNumber = orderId,
                        Amount = amount,
                        Category = category,
                        PaymentMethod = paymentMethod,
                        Source = source,
                        DateReceived = created,
                        CreatedAt = DateTime.UtcNow
                    });

                    Console.WriteLine($"✅ Added order {orderId} ({paymentMethod}) - {amount}€");
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error processing order: {ex.Message}");
            }
        }

        Console.WriteLine("🎉 POS sales import completed successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ POS sync failed: {ex.Message}");
    }
}


        // 🧩 Sync Order Items
        public async Task SyncPosOrderItemsAsync()
        {
            string token = await GetAccessTokenAsync();
            int page = 1;
            int importedCount = 0;

            while (true)
            {
                var url = $"{_baseUrl}/clouds/{_cloudId}/orders?page={page}&perPage=100";
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Orders request failed: {response.StatusCode} - {content}");

                var jsonData = JsonConvert.DeserializeObject<dynamic>(content);
                var data = jsonData?["data"];
                if (data == null || data.Count == 0)
                {
                    Console.WriteLine($"✅ No more orders found (page {page})");
                    break;
                }

                foreach (var order in data)
                {
                    string orderId = order["id"]?.ToString();
                    var items = order["items"];
                    if (string.IsNullOrEmpty(orderId) || items == null) continue;

                    foreach (var item in items)
                    {
                        string name = item["name"]?.ToString() ?? "Unknown";
                        decimal price = Convert.ToDecimal(item["pricePerUnit"] ?? 0);
                        int qty = Convert.ToInt32(item["quantity"] ?? 0);
                        decimal total = Convert.ToDecimal(item["totalValue"] ?? (price * qty));

                        bool exists = await _context.PosOrderItems.AnyAsync(x => x.OrderId == orderId && x.ProductName == name);
                        if (exists) continue;

                        _context.PosOrderItems.Add(new PosOrderItem
                        {
                            OrderId = orderId,
                            ProductName = name,
                            Quantity = qty,
                            UnitPrice = price,
                            TotalPrice = total
                        });

                        importedCount++;
                    }
                }

                await _context.SaveChangesAsync();
                Console.WriteLine($"💾 Saved items from page {page} ({importedCount} total).");

                bool hasMore = jsonData?["nextPage"] != null;
                if (!hasMore) break;

                page++;
                await Task.Delay(300);
            }

            Console.WriteLine($"🎉 SyncPosOrderItemsAsync completed. Imported {importedCount} items total.");
        }
    }

    public class SalesResponse
    {
        public List<SaleData> Data { get; set; } = new();
    }

    public class SaleData
    {
        public long Id { get; set; }
        public string? Type { get; set; }
        public decimal? Total { get; set; }
        public DateTime? Created { get; set; }
    }
}
