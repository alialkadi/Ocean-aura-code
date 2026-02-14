using MediatR;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Features.Inventory.Queries;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Commands
{
    public class GetAvailableQtyHandler
     : IRequestHandler<GetAvailableQtyQuery, CheckStockResult>
    {
        private readonly IUnitOfWork _uow;
        public GetAvailableQtyHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<CheckStockResult> Handle(GetAvailableQtyQuery r, CancellationToken ct)
        {
            var qty = await _uow.OptionInventoryRepository
                .GetAvailableQtyAsync(r.ColorId, r.SizeId, r.RegionId, ct);
            return new CheckStockResult(qty, qty > 0);
        }
    }

    public class DecreaseOptionStockHandler
        : IRequestHandler<DecreaseOptionStockCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public DecreaseOptionStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> Handle(DecreaseOptionStockCommand r, CancellationToken ct)
        {
            // Single-step, race-safe decrement
            var ok = await _uow.OptionInventoryRepository
                .TryDecreaseAsync(r.ColorId, r.SizeId, r.RegionId, r.Quantity, ct);

            return ok;
        }
    }

}
