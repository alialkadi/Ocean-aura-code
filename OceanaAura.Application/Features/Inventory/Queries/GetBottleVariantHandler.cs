using MediatR;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Queries
{
    // Application/Features/Inventory/Queries/GetBottleVariantQuery.cs
    public record GetBottleVariantQuery(int SizeId, int ColorId, int LidId)
        : IRequest<BottleVariantDto?>;

    public class BottleVariantDto
    {
        public int BottleId { get; set; }
        public string? ImgUrlFront { get; set; }
        public string? ImgUrlBack { get; set; }
    }

    public class GetBottleVariantHandler
        : IRequestHandler<GetBottleVariantQuery, BottleVariantDto?>
    {
        private readonly IUnitOfWork _uow;
        public GetBottleVariantHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<BottleVariantDto?> Handle(GetBottleVariantQuery r, CancellationToken ct)
        {
            var bottle = await _uow.bottleImgRepository.GetFilteredBottleImgAsync(r.SizeId, r.LidId, r.ColorId);
            if (bottle == null) return null;

            return new BottleVariantDto
            {
                BottleId = bottle.Id,
                ImgUrlFront = bottle.ImgUrlFront,
                ImgUrlBack = bottle.ImgUrlBack
            };
        }
    }

}
