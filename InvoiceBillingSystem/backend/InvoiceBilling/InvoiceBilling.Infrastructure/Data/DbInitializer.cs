using InvoiceBilling.Core.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Infrastructure.Data
{
    public static class DbInitializer
    {
        // Database initialize करणे आणि sample data add करणे
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Pending migrations apply करा
            await context.Database.MigrateAsync();

            // जर database empty असेल तर sample data add करा
            if (!await context.Clients.AnyAsync())
            {
                await SeedDataAsync(context);
            }
        }

        private static async Task SeedDataAsync(ApplicationDbContext context)
        {
            // Sample Clients add करा
            var clients = new[]
            {
            new Client
            {
                Name = "Acme Corporation",
                Email = "accounts@acmecorp.com",
                Phone = "+91-9876543210",
                Address = "123 Business Park, Andheri",
                City = "Mumbai",
                State = "Maharashtra",
                PinCode = "400001",
                GstNumber = "27AABCU9603R1ZM"
            },
            new Client
            {
                Name = "Tech Solutions Pvt Ltd",
                Email = "billing@techsolutions.in",
                Phone = "+91-9876543211",
                Address = "456 IT Park, Hinjewadi",
                City = "Pune",
                State = "Maharashtra",
                PinCode = "411014",
                GstNumber = "27AABCU9603R1ZN"
            },
            new Client
            {
                Name = "Digital Services India",
                Email = "info@digitalservices.co.in",
                Phone = "+91-9876543212",
                Address = "789 Tech Tower, Whitefield",
                City = "Bangalore",
                State = "Karnataka",
                PinCode = "560066",
                GstNumber = "29AABCU9603R1ZO"
            }
        };
            await context.Clients.AddRangeAsync(clients);

            // Sample Products add करा
            var products = new[]
            {
            new Product
            {
                Name = "Web Development Service",
                Description = "Custom web application development",
                Code = "WEB-DEV-001",
                UnitPrice = 50000,
                GstRate = 18.00m,
                Unit = "Hour"
            },
            new Product
            {
                Name = "Mobile App Development",
                Description = "iOS and Android app development",
                Code = "MOB-DEV-001",
                UnitPrice = 75000,
                GstRate = 18.00m,
                Unit = "Hour"
            },
            new Product
            {
                Name = "IT Consulting Service",
                Description = "IT consulting and advisory services",
                Code = "CONS-001",
                UnitPrice = 25000,
                GstRate = 18.00m,
                Unit = "Hour"
            },
            new Product
            {
                Name = "Software License",
                Description = "Annual software license",
                Code = "LIC-001",
                UnitPrice = 100000,
                GstRate = 18.00m,
                Unit = "License"
            },
            new Product
            {
                Name = "Cloud Hosting Service",
                Description = "Monthly cloud hosting",
                Code = "HOST-001",
                UnitPrice = 15000,
                GstRate = 18.00m,
                Unit = "Month"
            }
        };
            await context.Products.AddRangeAsync(products);

            await context.SaveChangesAsync();
        }
    }
}
