using AutoMapper;
using MediatR;
using OceanaAura.Application.Features.BottleImg.Queries.filteredBottleImgCustomize;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.BottleImg.Queries.GetBottlePreview
{
    public record GetBottlePreviewQuery(int? SizeId, int? ColorId, int? LidId)
    : IRequest<filteredBottleImgCustomizeDto?>;

    public class GetBottlePreviewHandler
        : IRequestHandler<GetBottlePreviewQuery, filteredBottleImgCustomizeDto?>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public GetBottlePreviewHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow; _mapper = mapper;
        }

        public async Task<filteredBottleImgCustomizeDto?> Handle(GetBottlePreviewQuery r, CancellationToken ct)
        {
            // If nothing selected at all, just return null and let client show default
            if (r.SizeId == null && r.ColorId == null && r.LidId == null)
                return null;

            var img = await _uow.bottleImgRepository
                                .GetFilteredBottleImgPreviewAsync(r.SizeId, r.LidId, r.ColorId, ct);
            return img == null ? null : _mapper.Map<filteredBottleImgCustomizeDto>(img);
        }
    }

}
