using FluentValidation;
using InvoiceBilling.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name आवश्यक आहे")
                .MaximumLength(200).WithMessage("Name 200 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Product code आवश्यक आहे")
                .MaximumLength(50).WithMessage("Code 50 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price 0 पेक्षा जास्त असणे आवश्यक आहे");

            RuleFor(x => x.GstRate)
                .GreaterThanOrEqualTo(0).WithMessage("GST rate 0 किंवा त्यापेक्षा जास्त असणे आवश्यक आहे")
                .LessThanOrEqualTo(100).WithMessage("GST rate 100% पेक्षा जास्त असू शकत नाही");
        }
    }

    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name आवश्यक आहे")
                .MaximumLength(200).WithMessage("Name 200 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Product code आवश्यक आहे")
                .MaximumLength(50).WithMessage("Code 50 characters पेक्षा जास्त असू शकत नाही");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price 0 पेक्षा जास्त असणे आवश्यक आहे");

            RuleFor(x => x.GstRate)
                .GreaterThanOrEqualTo(0).WithMessage("GST rate 0 किंवा त्यापेक्षा जास्त असणे आवश्यक आहे")
                .LessThanOrEqualTo(100).WithMessage("GST rate 100% पेक्षा जास्त असू शकत नाही");
        }
    }

}
