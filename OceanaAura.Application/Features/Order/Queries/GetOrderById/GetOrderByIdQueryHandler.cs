using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Persistence;
using OceanaAura.Application.Features.Order.Queries.GetOrderById;
using OceanaAura.Domain.Entities;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using OceanaAura.Application.Contracts.Logging;
using OceanaAura.Application.Features.Order.Commands.UpdateOrder;

public class GetOrderByIdQueryHandler
    : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IAppLogger<UpdateOrderHandler> _appLogger;
    private readonly IUnitOfWork _unitOfWork;

    public GetOrderByIdQueryHandler(IAppLogger<UpdateOrderHandler> appLogger, IUnitOfWork unitOfWork)
    {
        this._appLogger = appLogger;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        // 1) Load order
        var order = await _unitOfWork
            .GenericRepository<Order>()
            .GetByIdAsync(request.Id);
        if (order == null)
        {
            _appLogger.LogWarning("Validation errors in Delete request {0} - {1}", nameof(order), request.Id);
            throw new NotFoundException("Invalid to  Delete Size Product Message, Delete Size Product is Not Found!");
        }
        var carts = await _unitOfWork
    .cartRepository
    .GetCartsWithOrderId(request.Id);

        var cartsList = new List<cartCommand>();
        if (carts != null && carts.Any())
        {
            foreach (var cart in carts)
            {
                cartsList.Add(new cartCommand
                {
                    PaymentId = cart.PaymentId,
                    Quantity = cart.Quantity,
                    SizeId = cart.SizeId,
                    ColorId = cart.ColorId,
                    ProductId = cart.ProductId,
                    LidId = cart.LidId ?? 0,
                    LidName = cart.LidName,
                    LidPrice = cart.LidPrice,
                    ProductPrice = cart.ProductPrice,
                    Shipping = cart.Shipping,
                    TotalPrice = cart.TotalPrice,
                    IsCustomize = cart.IsCustomize,
                    FontFamily = cart.FontFamily,
                    Text = cart.Text,
                    CustomizationFees = cart.CustomizationFees
                });
            }
        }


        // 4) Build and return your OrderDto
        return new OrderDto
        {

            Email = order.Email,
            Region = order.Region,
            FirstName = order.FirstName,
            LastName = order.LastName,
            PhoneNumber = order.PhoneNumber,
            Address = order.Address,
            City = order.City,
            PostalCode = order.PostalCode,
            Apartment = order.Apartment,
            RegionId = order.RegionId,
            ProductId = cartsList.FirstOrDefault()?.ProductId ?? 0,
            carts = cartsList
        };
    }
}
