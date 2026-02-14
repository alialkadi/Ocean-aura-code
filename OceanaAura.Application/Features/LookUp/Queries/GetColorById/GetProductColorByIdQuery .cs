using MediatR;
using OceanaAura.Application.Features.ProductColor.Queries.GetAllProductColors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.LookUp.Queries.GetColorById
{
    public class GetProductColorByIdQuery : IRequest<ProductColorDto>
    {
        public int Id { get; }

        public GetProductColorByIdQuery(int id)
        {
            Id = id;
        }
    }
}
