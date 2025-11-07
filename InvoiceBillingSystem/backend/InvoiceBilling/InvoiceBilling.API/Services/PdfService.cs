using InvoiceBilling.Infrastructure.Repositories;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace InvoiceBilling.API.Services
{

    public class PdfService : IPdfService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ILogger<PdfService> _logger;

        public PdfService(IInvoiceRepository invoiceRepository, ILogger<PdfService> logger)
        {
            _invoiceRepository = invoiceRepository;
            _logger = logger;
        }

        
        public async Task<byte[]> GenerateInvoicePdfAsync(int invoiceId)
        {
            try
            {
                var invoice = await _invoiceRepository.GetByIdWithDetailsAsync(invoiceId);
                if (invoice == null)
                {
                    throw new Exception($"Invoice {invoiceId} not found");
                }

                using var memoryStream = new MemoryStream();

                
                var document = new Document(PageSize.A4, 50, 50, 50, 50);
                var writer = PdfWriter.GetInstance(document, memoryStream);

                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20, BaseColor.Black);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.Black);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.Black);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.Black);

                
                var titleParagraph = new Paragraph("INVOICE", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(titleParagraph);

                
                var infoTable = new PdfPTable(2) { WidthPercentage = 100 };
                infoTable.SetWidths(new float[] { 1, 1 });

                var leftCell = new PdfPCell();
                leftCell.Border = Rectangle.NO_BORDER;
                leftCell.AddElement(new Paragraph("Your Company Name", headerFont));
                leftCell.AddElement(new Paragraph("123 Business Street", normalFont));
                leftCell.AddElement(new Paragraph("Mumbai, Maharashtra 400001", normalFont));
                leftCell.AddElement(new Paragraph("GST: 27XXXXX1234X1ZX", normalFont));
                leftCell.AddElement(new Paragraph("Phone: +91-1234567890", normalFont));
                infoTable.AddCell(leftCell);

                var rightCell = new PdfPCell();
                rightCell.Border = Rectangle.NO_BORDER;
                rightCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                rightCell.AddElement(new Paragraph($"Invoice #: {invoice.InvoiceNumber}", boldFont));
                rightCell.AddElement(new Paragraph($"Date: {invoice.InvoiceDate:dd-MMM-yyyy}", normalFont));
                rightCell.AddElement(new Paragraph($"Due Date: {invoice.DueDate:dd-MMM-yyyy}", normalFont));
                rightCell.AddElement(new Paragraph($"Status: {invoice.Status}", normalFont));
                infoTable.AddCell(rightCell);

                document.Add(infoTable);
                document.Add(new Paragraph(" ") { SpacingAfter = 10 });

                var billToTable = new PdfPTable(1) { WidthPercentage = 100 };
                var billToCell = new PdfPCell();
                billToCell.Border = Rectangle.BOX;
                billToCell.Padding = 10;
                billToCell.AddElement(new Paragraph("Bill To:", headerFont));
                billToCell.AddElement(new Paragraph(invoice.Client.Name, boldFont));
                billToCell.AddElement(new Paragraph(invoice.Client.Address ?? "", normalFont));
                billToCell.AddElement(new Paragraph($"{invoice.Client.City}, {invoice.Client.State} {invoice.Client.PinCode}", normalFont));
                if (!string.IsNullOrEmpty(invoice.Client.GstNumber))
                {
                    billToCell.AddElement(new Paragraph($"GST: {invoice.Client.GstNumber}", normalFont));
                }
                billToCell.AddElement(new Paragraph($"Email: {invoice.Client.Email}", normalFont));
                if (!string.IsNullOrEmpty(invoice.Client.Phone))
                {
                    billToCell.AddElement(new Paragraph($"Phone: {invoice.Client.Phone}", normalFont));
                }
                billToTable.AddCell(billToCell);
                document.Add(billToTable);
                document.Add(new Paragraph(" ") { SpacingAfter = 15 });

                var itemsTable = new PdfPTable(6) { WidthPercentage = 100 };
                itemsTable.SetWidths(new float[] { 0.5f, 2.5f, 1f, 1f, 1f, 1.5f });

                var headerColor = new BaseColor(52, 73, 94);
                var headerCells = new[] { "#", "Description", "Qty", "Rate", "GST %", "Amount" };
                foreach (var header in headerCells)
                {
                    var cell = new PdfPCell(new Phrase(header, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White)))
                    {
                        BackgroundColor = headerColor,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 8
                    };
                    itemsTable.AddCell(cell);
                }

                int itemNumber = 1;
                foreach (var item in invoice.Items)
                {
                    itemsTable.AddCell(new PdfPCell(new Phrase(itemNumber.ToString(), normalFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                    itemsTable.AddCell(new PdfPCell(new Phrase(item.ProductName, normalFont)) { Padding = 5 });
                    itemsTable.AddCell(new PdfPCell(new Phrase(item.Quantity.ToString("N2"), normalFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                    itemsTable.AddCell(new PdfPCell(new Phrase($"₹{item.UnitPrice:N2}", normalFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                    itemsTable.AddCell(new PdfPCell(new Phrase($"{item.GstRate:N2}%", normalFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                    itemsTable.AddCell(new PdfPCell(new Phrase($"₹{item.LineTotal:N2}", normalFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                    itemNumber++;
                }

                document.Add(itemsTable);
                document.Add(new Paragraph(" ") { SpacingAfter = 10 });

                var totalsTable = new PdfPTable(2) { WidthPercentage = 40, HorizontalAlignment = Element.ALIGN_RIGHT };
                totalsTable.SetWidths(new float[] { 2, 1 });

                totalsTable.AddCell(new PdfPCell(new Phrase("Subtotal:", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                totalsTable.AddCell(new PdfPCell(new Phrase($"₹{invoice.SubTotal:N2}", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                if (invoice.GstType == Core.Enums.GstType.Intrastate)
                {
                    totalsTable.AddCell(new PdfPCell(new Phrase("CGST:", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    totalsTable.AddCell(new PdfPCell(new Phrase($"₹{invoice.CgstAmount:N2}", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    totalsTable.AddCell(new PdfPCell(new Phrase("SGST:", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    totalsTable.AddCell(new PdfPCell(new Phrase($"₹{invoice.SgstAmount:N2}", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                }
                else
                {
                    totalsTable.AddCell(new PdfPCell(new Phrase("IGST:", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    totalsTable.AddCell(new PdfPCell(new Phrase($"₹{invoice.IgstAmount:N2}", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                }

                var totalLabelCell = new PdfPCell(new Phrase("Total Amount:", boldFont)) { Border = Rectangle.TOP_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 };
                var totalAmountCell = new PdfPCell(new Phrase($"₹{invoice.TotalAmount:N2}", boldFont)) { Border = Rectangle.TOP_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 };
                totalsTable.AddCell(totalLabelCell);
                totalsTable.AddCell(totalAmountCell);

                if (invoice.PaidAmount > 0)
                {
                    totalsTable.AddCell(new PdfPCell(new Phrase("Amount Paid:", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    totalsTable.AddCell(new PdfPCell(new Phrase($"₹{invoice.PaidAmount:N2}", normalFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    var balanceLabelCell = new PdfPCell(new Phrase("Balance Due:", boldFont)) { Border = Rectangle.TOP_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5, BackgroundColor = new BaseColor(255, 248, 220) };
                    var balanceAmountCell = new PdfPCell(new Phrase($"₹{invoice.BalanceAmount:N2}", boldFont)) { Border = Rectangle.TOP_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5, BackgroundColor = new BaseColor(255, 248, 220) };
                    totalsTable.AddCell(balanceLabelCell);
                    totalsTable.AddCell(balanceAmountCell);
                }

                document.Add(totalsTable);

                if (!string.IsNullOrEmpty(invoice.Notes))
                {
                    document.Add(new Paragraph(" ") { SpacingAfter = 20 });
                    document.Add(new Paragraph("Notes:", headerFont));
                    document.Add(new Paragraph(invoice.Notes, normalFont));
                }

                document.Add(new Paragraph(" ") { SpacingAfter = 30 });
                var footerParagraph = new Paragraph("Thank you for your business!", normalFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(footerParagraph);

                document.Close();
                writer.Close();

                _logger.LogInformation($"PDF generated successfully for invoice {invoiceId}");

                return memoryStream.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error generating PDF for invoice {invoiceId}");
                throw;
            }
        }
    }

}
