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
    // Application/Features/Inventory/Queries/GetVariantCustmizationStockQuery.cs
    public record GetVariantCustmizationStockQuery(int? RegionId, int SizeId, int ColorId, int LidId)
        : IRequest<VariantCustmizationStockDto>;

    public class GetVariantCustmizationStockHandler
        : IRequestHandler<GetVariantCustmizationStockQuery, VariantCustmizationStockDto>
    {
        private readonly IUnitOfWork _uow;
        public GetVariantCustmizationStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantCustmizationStockDto> Handle(GetVariantCustmizationStockQuery r, CancellationToken ct)
        {
            var bottle = await _uow.bottleImgRepository.GetFilteredBottleImgAsync(r.SizeId, r.LidId, r.ColorId);

            var inv = await _uow.CustomizeInventoryRepository
                .GetByKeysAsync( r.SizeId, r.ColorId, r.LidId, ct);

            if (inv == null)
            {
                inv = await _uow.CustomizeInventoryRepository.UpsertAsync(new CustomizeInventory
                {
                    SizeId = r.SizeId,
                    ColorId = r.ColorId,
                    LidId = r.LidId,
                    BottleId = bottle?.Id,
                    StockQty = 0
                }, ct);
            }

            return new VariantCustmizationStockDto(
                inv.Id,
                inv.SizeId ?? 0,
                inv.ColorId ?? 0,
                inv.LidId ?? 0,
                inv.RegionId ?? 0,
                inv.BottleId ?? 0,
                inv.StockQty ?? 0
            );
        }
    }

}
