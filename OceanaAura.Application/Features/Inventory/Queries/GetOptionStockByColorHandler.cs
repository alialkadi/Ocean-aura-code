using MediatR;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Features.Inventory.Commands;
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
    public class GetOptionStockByColorHandler
     : IRequestHandler<GetOptionStockByColorQuery, List<OptionStockDto>>
    {
        private readonly IUnitOfWork _uow;
        public GetOptionStockByColorHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<OptionStockDto>> Handle(GetOptionStockByColorQuery req, CancellationToken ct)
        {
            var list = await _uow.OptionInventoryRepository.ListByColorAsync(req.ColorId, req.RegionId, ct);
            return list.Select(x => new OptionStockDto(x.Id, x.ColorId, x.SizeId, x.RegionId, x.StockQty)).ToList();
        }
    }

    public class SetOptionStockHandler
        : IRequestHandler<SetOptionStockCommand, OptionStockDto>
    {
        private readonly IUnitOfWork _uow;
        public SetOptionStockHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<OptionStockDto> Handle(SetOptionStockCommand r, CancellationToken ct)
        {
            // (Optional) validate that RegionId exists via LookUp/RegionQuery
            var existing = await _uow.OptionInventoryRepository.GetAsync(r.ColorId, r.SizeId, r.RegionId, ct);
            if (existing == null)
            {
                var created = await _uow.OptionInventoryRepository.UpsertAsync(
                    new OptionInventory { ColorId = r.ColorId, SizeId = r.SizeId, RegionId = r.RegionId, StockQty = Math.Max(0, r.StockQty) }, ct);
                return new OptionStockDto(created.Id, created.ColorId, created.SizeId, created.RegionId, created.StockQty);
            }

            if (r.RowVersion != null && existing.RowVersion != null &&
                !existing.RowVersion.SequenceEqual(r.RowVersion))
                throw new BadRequestException("Inventory changed. Refresh and try again.");

            var affected = await _uow.OptionInventoryRepository.SetStockAsync(existing.Id, Math.Max(0, r.StockQty), r.RowVersion, ct);
            if (affected == -1) throw new BadRequestException("Concurrency conflict. Refresh and try again.");
            if (affected <= 0) throw new BadRequestException("Failed to update stock.");

            var after = await _uow.OptionInventoryRepository.GetByIdAsync(existing.Id, ct)
                       ?? throw new BadRequestException("Failed to re-read stock.");
            return new OptionStockDto(after.Id, after.ColorId, after.SizeId, after.RegionId, after.StockQty);
        }
    }


}
