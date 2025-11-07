namespace InvoiceBilling.API.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateInvoicePdfAsync(int invoiceId);
    }
}
