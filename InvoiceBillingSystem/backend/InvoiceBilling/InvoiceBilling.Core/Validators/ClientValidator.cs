using FluentValidation;
using InvoiceBilling.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Validators
{

    public class CreateClientValidator : AbstractValidator<CreateClientDto>
    {
        public CreateClientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Client name आवश्यक आहे")
                .MaximumLength(200).WithMessage("Name 200 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email आवश्यक आहे")
                .EmailAddress().WithMessage("Email चा format चुकीचा आहे")
                .MaximumLength(100).WithMessage("Email 100 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Phone 20 characters पेक्षा जास्त असू शकत नाही")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.GstNumber)
                .Matches(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$")
                .WithMessage("GST number चा format चुकीचा आहे")
                .When(x => !string.IsNullOrEmpty(x.GstNumber));
        }
    }

    public class UpdateClientValidator : AbstractValidator<UpdateClientDto>
    {
        public UpdateClientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Client name आवश्यक आहे")
                .MaximumLength(200).WithMessage("Name 200 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email आवश्यक आहे")
                .EmailAddress().WithMessage("Email चा format चुकीचा आहे")
                .MaximumLength(100).WithMessage("Email 100 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Phone 20 characters पेक्षा जास्त असू शकत नाही")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.GstNumber)
                .Matches(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$")
                .WithMessage("GST number चा format चुकीचा आहे")
                .When(x => !string.IsNullOrEmpty(x.GstNumber));
        }
    }

}
