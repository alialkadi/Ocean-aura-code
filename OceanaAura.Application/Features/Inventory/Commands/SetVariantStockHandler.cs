// OceanaAura.Application/Features/Inventory/Commands/SetVariantStockCommand.cs
using MediatR;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Persistence;
using OceanaAura.Domain.Entities;
using OceanaAura.Domain.Enums;
using System.Threading;

public record SetVariantStockCommand(
    int BottleId, int ColorId, int SizeId, int LidId, int StockQty, byte[]? RowVersion = null
) : IRequest<VariantStockDto>;

public class SetVariantStockHandler : IRequestHandler<SetVariantStockCommand, VariantStockDto>
{
    private readonly IUnitOfWork _uow;

    public SetVariantStockHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<VariantStockDto> Handle(SetVariantStockCommand r, CancellationToken ct)
    {
        if (r.StockQty < 0)
            throw new BadRequestException("StockQty cannot be negative.");

        // ✅ Validate lookups (adjust category codes to yours if different)
        var isColor = await _uow.lookUpRepository.ExistsInCategoryAsync(
            r.ColorId, LookUpEnums.CategoryCode.ProductColor);
        var isSize = await _uow.lookUpRepository.ExistsInCategoryAsync(
            r.SizeId, LookUpEnums.CategoryCode.ProductSize);
        //var isLid = await _uow.lookUpRepository.ExistsInCategoryAsync(
        //    r.LidId, LookUpEnums.CategoryCode.MagneticLid);

        if (!isColor || !isSize )
            throw new BadRequestException("Invalid ColorId, SizeId, or LidId.");

        // 🔑 Upsert by the full key: (BottleId, ColorId, SizeId, LidId)
        var existing = await _uow.ProductInventoryRepository
            .GetVariantAsync(r.BottleId, r.LidId ,r.ColorId, r.SizeId, ct);

        if (existing == null)
        {
            var created = await _uow.ProductInventoryRepository.UpsertAsync(new ProductVariantInventory
            {
                BottleId = r.BottleId,
                LidId = r.LidId,     // 👈 NEW
                ColorId = r.ColorId,
                SizeId = r.SizeId,
                StockQty = r.StockQty
            }, ct);

            return new VariantStockDto(created.Id, created.BottleId, created.ColorId, created.SizeId, created.LidId, created.StockQty);
        }
        else
        {
            // Concurrency check (optional)
            if (r.RowVersion != null && existing.RowVersion != null &&
                !existing.RowVersion.SequenceEqual(r.RowVersion))
                throw new BadRequestException("Inventory has changed. Please refresh and try again.");

            var affected = await _uow.ProductInventoryRepository
                .SetStockAsync(existing.Id, r.StockQty, r.RowVersion, ct);

            if (affected == -1) throw new BadRequestException("Concurrency conflict. Please refresh and retry.");
            if (affected == 0) throw new NotFoundException($"Variant not found for Bottle={r.BottleId}, Color={r.ColorId}, Size={r.SizeId}, Lid={r.LidId}.");

            var after = await _uow.ProductInventoryRepository.GetByIdAsync(existing.Id, ct);
            return new VariantStockDto(after!.Id, after.BottleId, after.ColorId, after.SizeId, after.LidId, after.StockQty);
        }
    }
}
