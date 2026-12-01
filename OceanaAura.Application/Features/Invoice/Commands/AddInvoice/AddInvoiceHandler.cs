using AutoMapper;
using MediatR;
using OceanaAura.Application.Contracts;
using OceanaAura.Application.Contracts.Email;
using OceanaAura.Application.Contracts.Logging;
using OceanaAura.Application.Contracts.RenderView;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using OceanaAura.Application.Features.Order.Commands.DeleteOrder;
using OceanaAura.Application.Features.Order.Queries.GetAllOrder;
using OceanaAura.Application.Models.Email;
using OceanaAura.Application.Persistence;
using OceanaAura.Domain.Entities;
using PuppeteerSharp.Media;
using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MimeKit;

using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace OceanaAura.Application.Features.Invoice.Commands.AddInvoice
{
    public class AddInvoiceHandler : IRequestHandler<InvoiceCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppLogger<AddInvoiceHandler> _appLogger;
        private readonly IViewRenderService _viewRenderService;
        private readonly CalculateOrder _calculateOrder;
        private readonly IEmailService _emailService;



        public AddInvoiceHandler(CalculateOrder calculateOrder, IEmailService emailService, IViewRenderService viewRenderService, IMapper mapper, IUnitOfWork unitOfWork, IAppLogger<AddInvoiceHandler> appLogger)
        {
            _calculateOrder = calculateOrder;
            _emailService = emailService;
            _viewRenderService = viewRenderService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _appLogger = appLogger;
        }


        public async Task<int> Handle(InvoiceCommand request, CancellationToken cancellationToken)
        {
            var OrderRepository = _unitOfWork.GenericRepository<Domain.Entities.Order>();
            var order = await OrderRepository.GetByIdAsync(request.OrderId);
            var carts = await _unitOfWork.cartRepository.GetCartsWithOrderId(order.OrderId);
            var ordersDto = new GetOrdersDto();
            if (order.carts == null)
            {
                ordersDto = new GetOrdersDto
                {
                    Id = order.OrderId,
                    Email = order.Email,
                    Region = order.Region,
                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    PhoneNumber = order.PhoneNumber,
                    RegionId = order.RegionId,
                    BlackFridayDiscount = order.BlackFridayDiscount,
                    Address = order.Address,
                    City = order.City,
                    PostalCode = order.PostalCode,
                    Apartment = order.Apartment,
                    StatusId = order.StatusId,
                    Carts = carts.Select(cart => new CartDto
                    {
                        CartId = cart.CartId,
                        OrderId = cart.OrderId,
                        ProductId = cart.ProductId,
                        PaymentId = cart.PaymentId,
                        Quantity = cart.Quantity,
                        SizeId = cart.SizeId,
                        ColorId = cart.ColorId,
                        ProductPrice = cart.ProductPrice,
                        Shipping = cart.Shipping,
                        TotalPrice = cart.TotalPrice,
                        LidId = (int)cart.LidId,
                        LidName = cart.LidName,
                        LidPrice = cart.LidPrice,
                        Text = cart.Text,
                        CustomizationFees = cart.CustomizationFees,
                        IsCustomize = cart.IsCustomize,
                        FontFamily = cart.FontFamily,
                    }).ToList()
                };
            }
            else
            {
                ordersDto = new GetOrdersDto
                {
                    Id = order.OrderId,
                    Email = order.Email,
                    Region = order.Region,
                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    PhoneNumber = order.PhoneNumber,
                    RegionId = order.RegionId,
                    BlackFridayDiscount = order.BlackFridayDiscount,
                    Address = order.Address,
                    City = order.City,
                    PostalCode = order.PostalCode,
                    Apartment = order.Apartment,
                    StatusId = order.StatusId,
                    Carts = carts.Select(cart => new CartDto
                    {
                        CartId = cart.CartId,
                        OrderId = cart.OrderId,
                        ProductId = cart.ProductId,
                        PaymentId = cart.PaymentId,
                        Quantity = cart.Quantity,
                        SizeId = cart.SizeId,
                        ColorId = cart.ColorId,
                        ProductPrice = cart.ProductPrice,
                        Shipping = cart.Shipping,
                        TotalPrice = cart.TotalPrice,
                        LidId = (int)cart.LidId,
                        LidName = cart.LidName,
                        LidPrice = cart.LidPrice,
                        Text = cart.Text,
                        CustomizationFees = cart.CustomizationFees,
                        IsCustomize = cart.IsCustomize,
                        FontFamily = cart.FontFamily,
                    }).ToList()
                };
            }
            var Invoice = new OceanaAura.Domain.Entities.Invoice
            {
                OrderId = order.OrderId,
                Order = order
            };
            await _unitOfWork.GenericRepository<OceanaAura.Domain.Entities.Invoice>().AddAsync(Invoice);
            await _unitOfWork.CompleteSaveAppDbAsync();
            var InvoiceDetails = await _calculateOrder.InvoiceResult(ordersDto);
            InvoiceDetails.CreateOn = Invoice.CreateOn.ToString("dd/MM/yyyy hh:mm tt");
            var emailBody = await _viewRenderService.RenderToStringAsync("_OrderEmail", InvoiceDetails);
            var emailBodyAdmin = await _viewRenderService.RenderToStringAsync("_OrderEmailAdmin", InvoiceDetails);

            // Convert HTML to PDF using PuppeteerSharp
            //var pdfBytes = await ConvertHtmlToPdfAsync(emailBody);
            //var pdfBytesAdmin = await ConvertHtmlToPdfAsync(emailBodyAdmin);

            // Create email message
            var emailMessage = new EmailMessage
            {
                To = order.Email,
                Subject = "Request an Invoice",
                Body = emailBody,
                //Attachments = new List<EmailAttachment>
                //{
                //    new EmailAttachment
                //    {
                //        FileName = $"Invoice_{Invoice.InvoiceId}.pdf",
                //        ContentType = "application/pdf",
                //        Content = pdfBytes
                //    }

                //}
            };
            var emailMessageAdmin = new EmailMessage
            {
                To = "info@oceanaaura.com",
                Subject = "Request an Invoice",
                Body = emailBodyAdmin,
                //Attachments = new List<EmailAttachment>
                //{
                //    new EmailAttachment
                //    {
                //        FileName = $"Invoice_{Invoice.InvoiceId}.pdf",
                //        ContentType = "application/pdf",
                //        Content = pdfBytesAdmin
                //    }

                //}
            };
            SendInvoiceEmail(emailMessage, Invoice.InvoiceId, "customer");
            SendInvoiceEmail(emailMessageAdmin, Invoice.InvoiceId, "admin");
            return Invoice.InvoiceId;
        }

        private void SendInvoiceEmail(EmailMessage message, int invoiceId, string recipientType)
        {
            try
            {
                _emailService.SendEmail(message);
            }
            catch (SmtpException exception)
            {
                // The order and invoice are already saved. Do not invite a duplicate order
                // by reporting checkout failure for an email transport failure.
                _appLogger.LogWarning(
                    "Invoice {InvoiceId} was saved, but its {RecipientType} email failed. Manual resend required. SMTP status: {StatusCode}. Error: {Error}",
                    invoiceId, recipientType, exception.StatusCode, exception.Message);
            }
        }

        private async Task<byte[]> ConvertHtmlToPdfAsync(string htmlContent)
        {
            // Download the Chromium browser if not already installed
            await new BrowserFetcher().DownloadAsync();

            // Launch a headless browser instance
            using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });
            using var page = await browser.NewPageAsync();

            // Set the HTML content of the page
            await page.SetContentAsync(htmlContent);

            // Generate PDF from the page
            var pdfBytes = await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A3,
                MarginOptions = new MarginOptions
                {
                    Top = "10px",
                    Right = "10px",
                    Bottom = "10px",
                    Left = "10px"
                }
            });

            return pdfBytes;
        }
    }
}
