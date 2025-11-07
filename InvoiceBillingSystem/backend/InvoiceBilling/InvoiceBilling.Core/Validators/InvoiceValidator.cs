using FluentValidation;
using InvoiceBilling.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Validators
{
    public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceDto>
    {
        public CreateInvoiceValidator()
        {
            RuleFor(x => x.ClientId)
                .GreaterThan(0).WithMessage("Client select करणे आवश्यक आहे");

            RuleFor(x => x.InvoiceDate)
                .NotEmpty().WithMessage("Invoice date आवश्यक आहे");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("Due date आवश्यक आहे")
                .GreaterThanOrEqualTo(x => x.InvoiceDate)
                .WithMessage("Due date invoice date च्या नंतरची असणे आवश्यक आहे");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("किमान एक item आवश्यक आहे")
                .Must(items => items.Count > 0).WithMessage("Invoice मध्ये किमान एक item असणे आवश्यक आहे");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId)
                    .GreaterThan(0).WithMessage("Product select करणे आवश्यक आहे");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0).WithMessage("Quantity 0 पेक्षा जास्त असणे आवश्यक आहे");

                item.RuleFor(x => x.UnitPrice)
                    .GreaterThan(0).WithMessage("Unit price 0 पेक्षा जास्त असणे आवश्यक आहे");
            });
        }
    }
}
