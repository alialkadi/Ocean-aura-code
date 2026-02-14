using MediatR;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Persistence;
using OceanaAura.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Queries
{
    // OceanaAura.Application.Features.Inventory.Queries
    public record GetVariantByKeysAndRegionQuery(int SizeId, int ColorId, int LidId, int RegionId)
        : IRequest<VariantWithInventoryDto?>;

    public class GetVariantByKeysAndRegionHandler
        : IRequestHandler<GetVariantByKeysAndRegionQuery, VariantWithInventoryDto?>
    {
        private readonly IUnitOfWork _uow;
        public GetVariantByKeysAndRegionHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantWithInventoryDto?> Handle(GetVariantByKeysAndRegionQuery r, CancellationToken ct)
        {
            // Bottle depends ONLY on (size, lid, color)
            var bottle = await _uow.bottleImgRepository.GetFilteredBottleImgAsync(r.SizeId, r.LidId, r.ColorId);
            if (bottle == null) return null;

            // Inventory depends on the same triple + Region
            var inv = await _uow.CustomizeInventoryRepository
                .GetByKeysAsync(r.SizeId, r.ColorId, r.LidId, r.RegionId, ct);

            if (inv == null)
            {
                inv = await _uow.CustomizeInventoryRepository.UpsertAsync(new CustomizeInventory
                {
                    SizeId = r.SizeId,
                    ColorId = r.ColorId,
                    LidId = r.LidId,
                    RegionId = r.RegionId,     // NEW
                    BottleId = bottle.Id,
                    StockQty = 0
                }, ct);
            }
            else if (inv.BottleId != bottle.Id)
            {
                inv.BottleId = bottle.Id;
                await _uow.CustomizeInventoryRepository.UpsertAsync(inv, ct);
            }

            return new VariantWithInventoryDto
            {
                CustomizeInventoryId = inv.Id,
                SizeId = (int)inv.SizeId!,
                ColorId = (int)inv.ColorId!,
                LidId = (int)inv.LidId!,
                RegionId = (int)inv.RegionId!,    // NEW
                BottleId = (int)inv.BottleId!,
                StockQty = inv.StockQty ?? 0,
                ImgUrlFront = bottle.ImgUrlFront,
                ImgUrlBack = bottle.ImgUrlBack
            };
        }
    }

}
