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
    public record AdjustVariantCustomizationStockCommand(int CustomizeInventoryId, int Delta) : IRequest<VariantStockDto>;

    public class AdjustVariantCustomizationStockHandler
    {
        private readonly IUnitOfWork _uow;
        public AdjustVariantCustomizationStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantCustmizationStockDto> Handle(AdjustVariantCustomizationStockCommand r, CancellationToken ct)
        {
            var existed = await _uow.CustomizeInventoryRepository.GetByIdAsync(r.CustomizeInventoryId, ct);
            if (existed == null) throw new NotFoundException("Variant not found.");

            var affected = await _uow.CustomizeInventoryRepository.AdjustStockAsync(r.CustomizeInventoryId, r.Delta, ct);
            if (affected == 0) throw new BadRequestException("Not enough stock or row missing.");

            var after = await _uow.CustomizeInventoryRepository.GetByIdAsync(r.CustomizeInventoryId, ct)!;
            return new VariantCustmizationStockDto(after.Id, (int)after.SizeId, (int)after.ColorId, (int)after.LidId, (int)after.RegionId, (int)after.BottleId, (int)after.StockQty);
        }
    }
}
