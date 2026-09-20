using MediatR;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Commands
{
    public record DecreaseStockByKeysCommand(int SizeId, int ColorId, int LidId, int regionId, int Quantity)
      : IRequest<VariantCustmizationStockDto>;

    public class DecreaseStockByKeysHandler
        : IRequestHandler<DecreaseStockByKeysCommand, VariantCustmizationStockDto>
    {
        private readonly IUnitOfWork _uow;
        public DecreaseStockByKeysHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantCustmizationStockDto> Handle(DecreaseStockByKeysCommand r, CancellationToken ct)
        {
            if (r.Quantity <= 0) throw new BadRequestException("Quantity must be > 0.");

            // Ensure bottle mapping exists (also refresh BottleId if needed)
            var bottle = await _uow.bottleImgRepository.GetFilteredBottleImgAsync(r.SizeId, r.LidId, r.ColorId);
            if (bottle == null) throw new NotFoundException("No bottle mapping for this (size, color, lid).");

            // Ensure inventory row exists (create at 0 if missing)
            var inv = await _uow.CustomizeInventoryRepository.GetByKeysAsync(r.SizeId, r.ColorId, r.LidId, r.regionId, ct);
            if (inv == null)
            {
                inv = await _uow.CustomizeInventoryRepository.UpsertAsync(new OceanaAura.Domain.Entities.CustomizeInventory
                {
                    SizeId = r.SizeId,
                    ColorId = r.ColorId,
                    LidId = r.LidId,
                    BottleId = bottle.Id,
                    StockQty = 0
                }, ct);
            }
            else if (inv.BottleId != bottle.Id)
            {
                inv.BottleId = bottle.Id;
                await _uow.CustomizeInventoryRepository.UpsertAsync(inv, ct);
            }

            // delta = -Quantity for purchase
            var affected = await _uow.CustomizeInventoryRepository
                .AdjustStockByKeysAsync(r.SizeId, r.ColorId, r.LidId, -r.Quantity, expectedRowVersion: null, ct);

            if (affected == 0)
                throw new BadRequestException("Not enough stock or variant missing.");

            var after = await _uow.CustomizeInventoryRepository.GetByIdAsync(inv.Id, ct);
            return new VariantCustmizationStockDto(after!.Id, (int)after.SizeId, (int)after.ColorId, (int)after.LidId, (int)after.RegionId, (int)after.BottleId, (int)after.StockQty);
        }
    }
}
