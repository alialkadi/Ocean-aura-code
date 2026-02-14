using MediatR;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Order.Queries.GetOrderById
{
    public class GetOrderByIdQuery : IRequest<OrderDto>
    {
        public int Id { get; }
        public GetOrderByIdQuery(int id) => Id = id;
    }
}
