using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Contracts.PaymentService
{
    public interface IHyperPayService
    {
        Task<Dictionary<string, dynamic>> RequestCheckoutIdAsync(decimal amount, OrderDto order, int orderId);
        Task<Dictionary<string, dynamic>> RequestPaymentResultAsync(string resourcePath);
    }
}
