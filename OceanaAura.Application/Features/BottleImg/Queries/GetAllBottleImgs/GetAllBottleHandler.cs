using MediatR;
using Microsoft.EntityFrameworkCore;
using OceanaAura.Application.Contracts.Logging;
using OceanaAura.Application.Features.BottleImg.Queries.filteredBottleImg;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.BottleImg.Queries.GetAllBottleImgs
{
    public class GetAllBottleHandler : IRequestHandler<GetAllBottleImgQuery, List<GetAllBottleImg>>
    {
        private readonly IAppLogger<GetAllBottleHandler> _appLogger;
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBottleHandler(IAppLogger<GetAllBottleHandler> appLogger, IUnitOfWork unitOfWork)
        {
            _appLogger = appLogger;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetAllBottleImg>> Handle(GetAllBottleImgQuery request, CancellationToken cancellationToken)
        {
            _appLogger.LogInformation("Getting all bottle images");

            var bottleImgs = await _unitOfWork.GenericRepository<Domain.Entities.BottleImg>()
                .Query()
                .Select(b => new GetAllBottleImg
                {
                    Id = b.Id,
                    ImgUrlFront = b.ImgUrlFront,
                    ImgUrlBack = b.ImgUrlBack,
                    SizeId = b.SizeId,
                    ColorId = b.ColorId,
                    LidId = b.LidId
                })
                .ToListAsync(cancellationToken);

            _appLogger.LogInformation($"Retrieved {bottleImgs.Count} bottle images");

            return bottleImgs;
        }
    }

    public class GetAvailabilityMatrixHandler : IRequestHandler<GetAvailabilityMatrixQuery, List<AvailabilityItemDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IAppLogger<GetAvailabilityMatrixHandler> _logger;

        public GetAvailabilityMatrixHandler(IUnitOfWork uow, IAppLogger<GetAvailabilityMatrixHandler> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<List<AvailabilityItemDto>> Handle(GetAvailabilityMatrixQuery req, CancellationToken ct)
        {
            _logger.LogInformation("Building availability matrix for region {RegionId}", req.RegionId);

            // 1) get all bottle images (all possible triples)
            var bottleImgs = await _uow.GenericRepository<Domain.Entities.BottleImg>()
                .Query()
                .Select(b => new
                {
                    b.SizeId,
                    b.ColorId,
                    b.LidId,
                    b.ImgUrlFront,
                    b.ImgUrlBack
                })
                .ToListAsync(ct);

            // 2) get all inventory rows for the region (may be zero rows)
            var inventories = await _uow.GenericRepository<Domain.Entities.CustomizeInventory>()
                .Query()
                .Where(i => i.RegionId == req.RegionId)
                .Select(i => new
                {
                    i.SizeId,
                    i.ColorId,
                    i.LidId,
                    StockQty = i.StockQty ?? 0
                })
                .ToListAsync(ct);

            // 3) Build dictionary for quick lookup
            var invLookup = inventories.ToDictionary(
                k => (k.SizeId, k.ColorId, k.LidId),
                v => v.StockQty
            );

            // 4) Combine: for every bottleImg triple produce an availability row
            var result = bottleImgs
                .Select(b =>
                {
                    invLookup.TryGetValue((b.SizeId, b.ColorId, b.LidId), out var stock);
                    return new AvailabilityItemDto
                    {
                        SizeId = b.SizeId,
                        ColorId = b.ColorId,
                        LidId = b.LidId,
                        StockQty = stock,
                        ImgUrlFront = b.ImgUrlFront,
                        ImgUrlBack = b.ImgUrlBack
                    };
                })
                .ToList();

            // 5) There could be inventory rows that have no bottleImg (defensive) — include them too
            foreach (var inv in inventories)
            {
                if (!bottleImgs.Any(b => b.SizeId == inv.SizeId && b.ColorId == inv.ColorId && b.LidId == inv.LidId))
                {
                    result.Add(new AvailabilityItemDto
                    {
                        SizeId =(int) inv.SizeId,
                        ColorId = (int)inv.ColorId,
                        LidId = (int)inv.LidId,
                        StockQty = inv.StockQty,
                        ImgUrlFront = null,
                        ImgUrlBack = null
                    });
                }
            }

            _logger.LogInformation("Availability matrix rows: {Count}", result.Count);
            return result;
        }
    }

}
