namespace Finlab.Models
{
    public class CreateInvoiceDto
    {
        public string Client { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Type { get; set; } = "Income";
        public string Status { get; set; } = "Pending";
        public string InvoiceNumber { get; set; }
public string Currency { get; set; } = "EUR";
public string CompanyName { get; set; } = "Your Business";
public string CompanyAddress { get; set; } = "Street, City";
public string VatNumber { get; set; } = "FI1234567";

        public List<InvoiceItemDto> Items { get; set; } = new();

    }

    public class InvoiceItemDto
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
