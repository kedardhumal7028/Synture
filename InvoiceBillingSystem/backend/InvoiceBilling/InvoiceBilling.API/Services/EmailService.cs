using InvoiceBilling.Infrastructure.Repositories;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace InvoiceBilling.API.Services
{

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration configuration,
            IInvoiceRepository invoiceRepository,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _invoiceRepository = invoiceRepository;
            _logger = logger;
        }

        public async Task<bool> SendInvoiceEmailAsync(int invoiceId, string toEmail, string toName, byte[] pdfAttachment)
        {
            try
            {
                var invoice = await _invoiceRepository.GetByIdWithDetailsAsync(invoiceId);
                if (invoice == null)
                {
                    _logger.LogError($"Invoice {invoiceId} not found");
                    return false;
                }

                var apiKey = _configuration["EmailSettings:SendGridApiKey"];
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@invoicesystem.com";
                var fromName = _configuration["EmailSettings:FromName"] ?? "Invoice System";

                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(fromEmail, fromName);
                var to = new EmailAddress(toEmail, toName);
                var subject = $"Invoice {invoice.InvoiceNumber} - ₹{invoice.TotalAmount:N2}";

                var plainTextContent = $@"
Dear {toName},

Please find attached invoice {invoice.InvoiceNumber}.

Invoice Details:
- Invoice Number: {invoice.InvoiceNumber}
- Invoice Date: {invoice.InvoiceDate:dd-MMM-yyyy}
- Due Date: {invoice.DueDate:dd-MMM-yyyy}
- Total Amount: ₹{invoice.TotalAmount:N2}
- Balance Due: ₹{invoice.BalanceAmount:N2}

Please make payment before the due date.

Thank you for your business!

Best Regards,
Invoice System
            ";

                var htmlContent = $@"
<html>
<body style='font-family: Arial, sans-serif;'>
    <h2>Invoice {invoice.InvoiceNumber}</h2>
    <p>Dear {toName},</p>
    <p>Please find attached invoice <strong>{invoice.InvoiceNumber}</strong>.</p>
    
    <table style='border-collapse: collapse; margin: 20px 0;'>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Invoice Number:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.InvoiceNumber}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Invoice Date:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.InvoiceDate:dd-MMM-yyyy}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Due Date:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.DueDate:dd-MMM-yyyy}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Total Amount:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>₹{invoice.TotalAmount:N2}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Balance Due:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>₹{invoice.BalanceAmount:N2}</td>
        </tr>
    </table>
    
    <p>Please make payment before the due date.</p>
    <p>Thank you for your business!</p>
    
    <p>Best Regards,<br/>Invoice System</p>
</body>
</html>
            ";

                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

                if (pdfAttachment != null && pdfAttachment.Length > 0)
                {
                    var base64Pdf = Convert.ToBase64String(pdfAttachment);
                    msg.AddAttachment($"Invoice-{invoice.InvoiceNumber}.pdf", base64Pdf);
                }

                var response = await client.SendEmailAsync(msg);

                if (response.StatusCode == System.Net.HttpStatusCode.Accepted ||
                    response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation($"Invoice email sent successfully to {toEmail}");
                    return true;
                }
                else
                {
                    _logger.LogError($"Failed to send email. Status: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending invoice email: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendReminderEmailAsync(int invoiceId, string toEmail, string toName)
        {
            try
            {
                var invoice = await _invoiceRepository.GetByIdWithDetailsAsync(invoiceId);
                if (invoice == null)
                {
                    _logger.LogError($"Invoice {invoiceId} not found");
                    return false;
                }

                var apiKey = _configuration["EmailSettings:SendGridApiKey"];
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@invoicesystem.com";
                var fromName = _configuration["EmailSettings:FromName"] ?? "Invoice System";

                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(fromEmail, fromName);
                var to = new EmailAddress(toEmail, toName);

                var daysPastDue = (DateTime.UtcNow.Date - invoice.DueDate.Date).Days;
                var subject = $"Payment Reminder - Invoice {invoice.InvoiceNumber} Overdue";

                var plainTextContent = $@"
Dear {toName},

This is a friendly reminder that payment for invoice {invoice.InvoiceNumber} is overdue by {daysPastDue} days.

Invoice Details:
- Invoice Number: {invoice.InvoiceNumber}
- Invoice Date: {invoice.InvoiceDate:dd-MMM-yyyy}
- Due Date: {invoice.DueDate:dd-MMM-yyyy}
- Total Amount: ₹{invoice.TotalAmount:N2}
- Amount Paid: ₹{invoice.PaidAmount:N2}
- Balance Due: ₹{invoice.BalanceAmount:N2}
- Days Past Due: {daysPastDue}

Please arrange payment at your earliest convenience.

If you have already made the payment, please ignore this reminder.

Thank you!

Best Regards,
Invoice System
            ";

                var htmlContent = $@"
<html>
<body style='font-family: Arial, sans-serif;'>
    <h2 style='color: #d9534f;'>Payment Reminder</h2>
    <p>Dear {toName},</p>
    <p>This is a friendly reminder that payment for invoice <strong>{invoice.InvoiceNumber}</strong> is <strong style='color: #d9534f;'>overdue by {daysPastDue} days</strong>.</p>
    
    <table style='border-collapse: collapse; margin: 20px 0;'>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Invoice Number:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.InvoiceNumber}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Invoice Date:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.InvoiceDate:dd-MMM-yyyy}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Due Date:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{invoice.DueDate:dd-MMM-yyyy}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Total Amount:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>₹{invoice.TotalAmount:N2}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Amount Paid:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd;'>₹{invoice.PaidAmount:N2}</td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Balance Due:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd; color: #d9534f;'><strong>₹{invoice.BalanceAmount:N2}</strong></td>
        </tr>
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'><strong>Days Past Due:</strong></td>
            <td style='padding: 8px; border: 1px solid #ddd; color: #d9534f;'><strong>{daysPastDue}</strong></td>
        </tr>
    </table>
    
    <p>Please arrange payment at your earliest convenience.</p>
    <p><em>If you have already made the payment, please ignore this reminder.</em></p>
    
    <p>Thank you!</p>
    <p>Best Regards,<br/>Invoice System</p>
</body>
</html>
            ";

                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var response = await client.SendEmailAsync(msg);

                if (response.StatusCode == System.Net.HttpStatusCode.Accepted ||
                    response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation($"Reminder email sent successfully to {toEmail}");
                    return true;
                }
                else
                {
                    _logger.LogError($"Failed to send reminder email. Status: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending reminder email: {ex.Message}");
                return false;
            }
        }
    }

}
