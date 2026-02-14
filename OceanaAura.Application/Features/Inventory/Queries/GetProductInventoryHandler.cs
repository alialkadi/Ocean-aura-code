using MediatR;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Queries
{
    public record GetProductInventoryQuery(int BottleId) : IRequest<List<VariantStockDto>>;
    public class GetProductInventoryHandler : IRequestHandler<GetProductInventoryQuery, List<VariantStockDto>>
    {
        private readonly IUnitOfWork _uow;
        public GetProductInventoryHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<VariantStockDto>> Handle(GetProductInventoryQuery request, CancellationToken ct)
        {
            var list = await _uow.ProductInventoryRepository.GetByBottleAsync(request.BottleId, ct);
            return list.Select(v => new VariantStockDto(v.Id, v.BottleId, v.ColorId, v.SizeId, v.LidId, v.StockQty)).ToList();
        }
    }

}
