using MediatR;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Queries
{
    // Query
    public record GetAvailableColorsForSizeQuery(int SizeId, int RegionId)
     : IRequest<List<int>>;

    // Handler
    public class GetAvailableColorsForSizeHandler
     : IRequestHandler<GetAvailableColorsForSizeQuery, List<int>>
    {
        private readonly IUnitOfWork _uow;
        public GetAvailableColorsForSizeHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<int>> Handle(GetAvailableColorsForSizeQuery req, CancellationToken ct)
        {
            var all = await _uow.OptionInventoryRepository.ListAllAsync(req.RegionId, ct);
            return all.Where(x => x.SizeId == req.SizeId && x.StockQty > 0)
                      .Select(x => x.ColorId)
                      .Distinct()
                      .ToList();
        }
    }


}
