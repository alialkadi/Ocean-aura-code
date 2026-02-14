using MediatR;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Persistence;
using OceanaAura.Domain.Entities;

namespace OceanaAura.Application.Features.Inventory.Commands
{
    // Set absolute stock
    public record SetVariantCustomStockCommand(
        int SizeId, int ColorId, int LidId, int RegionId,   // NEW
        int StockQty, byte[]? RowVersion = null
    ) : IRequest<VariantCustmizationStockDto>;

    public class SetVariantCustomizationStockHandler
        : IRequestHandler<SetVariantCustomStockCommand, VariantCustmizationStockDto>
    {
        private readonly IUnitOfWork _uow;
        public SetVariantCustomizationStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantCustmizationStockDto> Handle(SetVariantCustomStockCommand r, CancellationToken ct)
        {
            if (r.StockQty < 0) throw new BadRequestException("StockQty cannot be negative.");

            var bottle = await _uow.bottleImgRepository.GetFilteredBottleImgAsync(r.SizeId, r.LidId, r.ColorId);
            if (bottle == null) throw new NotFoundException("No bottle image found for this Size/Color/Lid.");

            var existing = await _uow.CustomizeInventoryRepository
                .GetByKeysAsync(r.SizeId, r.ColorId, r.LidId, r.RegionId, ct);

            if (existing == null)
            {
                var created = await _uow.CustomizeInventoryRepository.UpsertAsync(new CustomizeInventory
                {
                    SizeId = r.SizeId,
                    ColorId = r.ColorId,
                    LidId = r.LidId,
                    RegionId = r.RegionId,   // NEW
                    BottleId = bottle.Id,
                    StockQty = r.StockQty
                }, ct);

                return new VariantCustmizationStockDto(
                    created.Id, r.SizeId, r.ColorId, r.LidId, r.RegionId, created.BottleId!.Value, created.StockQty ?? 0
                );
            }
            else
            {
                if (r.RowVersion != null && existing.RowVersion != null &&
                    !existing.RowVersion.SequenceEqual(r.RowVersion))
                    throw new BadRequestException("Inventory changed. Please refresh and retry.");

                var affected = await _uow.CustomizeInventoryRepository.SetStockAsync(existing.Id, r.StockQty, r.RowVersion, ct);
                if (affected == -1) throw new BadRequestException("Concurrency conflict.");
                if (affected == 0) throw new NotFoundException("Variant not found.");

                var after = await _uow.CustomizeInventoryRepository.GetByIdAsync(existing.Id, ct)!;

                return new VariantCustmizationStockDto(
                    after.Id, r.SizeId, r.ColorId, r.LidId, r.RegionId, after.BottleId!.Value, after.StockQty ?? 0
                );
            }
        }
    }

}

