namespace InvoiceBilling.API.Services
{
    public interface IEmailService
    {
        Task<bool> SendInvoiceEmailAsync(int invoiceId, string toEmail, string toName, byte[] pdfAttachment);
        Task<bool> SendReminderEmailAsync(int invoiceId, string toEmail, string toName);
    }

}
