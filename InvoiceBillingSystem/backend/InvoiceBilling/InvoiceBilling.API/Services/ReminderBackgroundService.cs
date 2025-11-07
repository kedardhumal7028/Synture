using InvoiceBilling.Core.Entities;
using InvoiceBilling.Infrastructure.Data;
using InvoiceBilling.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InvoiceBilling.API.Services
{


    // Background service - दररोज overdue invoices साठी reminder emails पाठवते
    public class ReminderBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        private readonly ILogger<ReminderBackgroundService> _logger;
        private readonly TimeSpan _period = TimeSpan.FromHours(24); // दररोज एकदा चालवा

        public ReminderBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<ReminderBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Reminder Background Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessRemindersAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in Reminder Background Service");
                }

                // पुढच्या execution पर्यंत wait करा
                await Task.Delay(_period, stoppingToken);
            }
        }

        private async Task ProcessRemindersAsync()
        {
            _logger.LogInformation("Processing overdue invoice reminders...");

            using var scope = _serviceProvider.CreateScope();
            var invoiceRepository = scope.ServiceProvider.GetRequiredService<IInvoiceRepository>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Overdue invoices मिळवा
            var overdueInvoices = await invoiceRepository.GetOverdueInvoicesAsync();

            foreach (var invoice in overdueInvoices)
            {
                try
                {
                    // शेवटचा reminder कधी पाठवला ते check करा
                    var lastReminder = await context.Reminders
                        .Where(r => r.InvoiceId == invoice.Id && r.IsSent)
                        .OrderByDescending(r => r.SentAt)
                        .FirstOrDefaultAsync();

                    // जर शेवटचा reminder 7 days पूर्वीचा असेल तर नवीन reminder पाठवा
                    bool shouldSendReminder = lastReminder == null ||
                        (DateTime.UtcNow - lastReminder.SentAt).TotalDays >= 7;

                    if (shouldSendReminder)
                    {
                        var emailSent = await emailService.SendReminderEmailAsync(
                            invoice.Id,
                            invoice.Client.Email,
                            invoice.Client.Name);

                        // Reminder log करा
                        var reminder = new Reminder
                        {
                            InvoiceId = invoice.Id,
                            Subject = $"Payment Reminder - Invoice {invoice.InvoiceNumber}",
                            Message = $"Reminder sent for overdue invoice {invoice.InvoiceNumber}",
                            IsSent = emailSent,
                            ErrorMessage = emailSent ? null : "Failed to send email"
                        };

                        await context.Reminders.AddAsync(reminder);
                        await context.SaveChangesAsync();

                        _logger.LogInformation($"Reminder sent for invoice {invoice.InvoiceNumber}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending reminder for invoice {invoice.Id}");
                }
            }

            _logger.LogInformation($"Processed {overdueInvoices.Count()} overdue invoices");
        }
    }
}
