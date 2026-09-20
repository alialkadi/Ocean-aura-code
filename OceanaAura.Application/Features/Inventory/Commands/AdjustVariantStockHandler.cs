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
    public record AdjustVariantStockCommand(int VariantId, int Delta) : IRequest<VariantStockDto>;

    public class AdjustVariantStockHandler : IRequestHandler<AdjustVariantStockCommand, VariantStockDto>
    {
        private readonly IUnitOfWork _uow;
        public AdjustVariantStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<VariantStockDto> Handle(AdjustVariantStockCommand r, CancellationToken ct)
        {
            var existed = await _uow.ProductInventoryRepository.GetByIdAsync(r.VariantId, ct);
            if (existed == null) throw new NotFoundException("Variant not found.");

            var affected = await _uow.ProductInventoryRepository.AdjustStockAsync(r.VariantId, r.Delta, ct);
            if (affected == 0) throw new BadRequestException("Not enough stock or variant missing.");

            var after = await _uow.ProductInventoryRepository.GetByIdAsync(r.VariantId, ct);
            return new VariantStockDto(after!.Id, after.BottleId, after.LidId, after.ColorId, after.SizeId, after.StockQty);
        }
    }
}
