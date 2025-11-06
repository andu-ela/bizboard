using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Finlab.Models;

namespace Finlab.Services
{
    public class PdfInvoiceService
    {
        public byte[] GenerateInvoice(CreateInvoiceDto dto, long invoiceId)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text($"Invoice #{invoiceId}").FontSize(20).SemiBold();

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().Text($"Client: {dto.Client}");
                        col.Item().Text($"Contact: {dto.Contact}");
                        col.Item().Text($"Date: {DateTime.UtcNow:d}");
                        col.Item().Text($"Due Date: {dto.DueDate:d}");

                        col.Item().PaddingTop(15).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Description").SemiBold();
                                header.Cell().Text("Qty").SemiBold();
                                header.Cell().Text("Price").SemiBold();
                            });

                            foreach (var item in dto.Items)
                            {
                                table.Cell().Text(item.Description);
                                table.Cell().Text(item.Quantity.ToString());
                                table.Cell().Text($"{item.UnitPrice:C}");
                            }
                        });

                        col.Item().PaddingTop(20).Text($"Total: {dto.Amount:C}").FontSize(14).Bold();
                    });

                    page.Footer().AlignCenter().Text("Thank you for your business!");
                });
            });

            return document.GeneratePdf();
        }
    }
}
