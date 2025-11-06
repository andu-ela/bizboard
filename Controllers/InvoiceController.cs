using Microsoft.AspNetCore.Mvc;
using Finlab.Models;
using Finlab.Services;
using Finlab.Data;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : ControllerBase
{
    private readonly InvoiceService _invoiceService;
    private readonly ApplicationDbContext _context; // ✅ Add DB context for Income table

    public InvoiceController(InvoiceService invoiceService, ApplicationDbContext context)
    {
        _invoiceService = invoiceService;
        _context = context;
    }

    // 🧾 GET /api/Invoice
    [HttpGet]
    public async Task<IActionResult> GetInvoices()
    {
        var invoices = await _invoiceService.GetInvoicesAsync();
        return Ok(new { ok = true, invoices });
    }

    // 📤 POST /api/Invoice/upload
    [HttpPost("upload")]
    public async Task<IActionResult> UploadInvoice(
        IFormFile file,
        [FromForm] string client,
        [FromForm] string contact,
        [FromForm] decimal amount,
        [FromForm] DateTime dueDate,
        [FromForm] string type = "Income",
        [FromForm] string status = "Pending")
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        // Save file
        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "invoices");
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(folderPath, fileName);
        await using (var stream = new FileStream(filePath, FileMode.Create))
            await file.CopyToAsync(stream);

        // Create invoice record
        var invoice = new Invoice
        {
            BusinessId = 1,
            Type = type,
            IssueDate = DateTime.UtcNow,
            DueDate = dueDate,
            Amount = amount,
            Status = status,
            FileLink = $"/invoices/{fileName}",
            UpdatedAt = DateTime.UtcNow
        };

        var newId = await _invoiceService.AddInvoiceAsync(invoice);

        // ✅ If marked as Paid, automatically create an Income record
        if (status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
        {
            var income = new Income
            {
                BusinessId = 1,
                Source = "Invoice",
                Amount = amount,
                PaymentMethod = "Bank",
                DateReceived = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            message = "Invoice saved successfully!",
            invoiceId = newId,
            fileUrl = invoice.FileLink
        });
    }

    // 🧾 POST /api/Invoice/create  (PDF from DTO)
    [HttpPost("create")]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto dto)
    {
        if (dto == null || dto.Amount <= 0)
            return BadRequest("Invalid invoice data");

        // Create invoice
        var invoice = new Invoice
        {
            BusinessId = 1,
            Type = dto.Type,
            IssueDate = DateTime.UtcNow,
            DueDate = dto.DueDate,
            Amount = dto.Amount,
            Status = dto.Status,
            UpdatedAt = DateTime.UtcNow,
            FileLink = "" // will be set after PDF saved
        };

        var newId = await _invoiceService.AddInvoiceAsync(invoice);

        // Generate PDF file
        var pdfService = new PdfInvoiceService();
        var pdfBytes = pdfService.GenerateInvoice(dto, newId);

        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "invoices");
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        var fileName = $"invoice_{newId}.pdf";
        var filePath = Path.Combine(folderPath, fileName);
        await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

        var fileUrl = $"/invoices/{fileName}";
        await _invoiceService.UpdateInvoiceFileAsync(newId, fileUrl);

        // ✅ Auto-add income if invoice is Paid
        if (dto.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
        {
            var income = new Income
            {
                BusinessId = 1,
                Source = "Invoice",
                Amount = dto.Amount,
                PaymentMethod = "Bank",
                DateReceived = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
        }

        return Ok(new { message = "Invoice created successfully", invoiceId = newId, fileUrl });
    }

    // 📅 GET /api/Invoice/calendar
    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendarEvents()
    {
        var invoices = await _invoiceService.GetInvoicesAsync();

        var events = invoices.Select(i => new CalendarEventDto
        {
            Title = $"Invoice #{i.InvoiceId} - {i.Status} ({i.Amount:C})",
            Start = i.DueDate.Date,
            Url = i.FileLink,
            Color = i.Status switch
            {
                "Paid" => "#28a745",
                "Overdue" => "#dc3545",
                _ => "#fd7e14"
            }
        });

        return Ok(events);
    }
}
