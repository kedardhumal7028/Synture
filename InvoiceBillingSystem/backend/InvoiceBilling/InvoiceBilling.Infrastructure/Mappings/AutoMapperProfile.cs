using AutoMapper;
using InvoiceBilling.Core.DTOs;
using InvoiceBilling.Core.Entities;

namespace InvoiceBilling.Infrastructure.Mappings;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
  
        CreateMap<Client, ClientDto>();
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>();

        CreateMap<Product, ProductDto>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        
        CreateMap<Invoice, InvoiceDto>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name));

        CreateMap<InvoiceItem, InvoiceItemDto>();

        CreateMap<CreateInvoiceDto, Invoice>();
        CreateMap<CreateInvoiceItemDto, InvoiceItem>();

        CreateMap<Payment, PaymentDto>()
            .ForMember(dest => dest.InvoiceNumber, opt => opt.MapFrom(src => src.Invoice.InvoiceNumber));

        CreateMap<CreatePaymentDto, Payment>();

        // Report mappings
        CreateMap<Invoice, InvoiceSummaryDto>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Invoice, OverdueInvoiceDto>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
            .ForMember(dest => dest.ClientEmail, opt => opt.MapFrom(src => src.Client.Email))
            .ForMember(dest => dest.DaysPastDue, opt => opt.MapFrom(src =>
                (DateTime.UtcNow.Date - src.DueDate.Date).Days));
    }
}
