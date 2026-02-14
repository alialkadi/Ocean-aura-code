using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OceanaAura.Application.Exceptions;
using OceanaAura.Application.Features.BottleImg.Queries.filteredBottleImg;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.BottleImg.Queries.GetBottleImgById
{
    public class GetBottleImgByIdHandler : IRequestHandler<GetBottleImgByIdQuery, BottleImgDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetBottleImgByIdHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<BottleImgDto> Handle(GetBottleImgByIdQuery request, CancellationToken ct)
        {
            var repo = _uow.GenericRepository<Domain.Entities.BottleImg>();

            // Efficient single-row fetch
            var entity = await repo.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity is null)
                throw new NotFoundException($"Bottle image with id {request.Id} was not found.");

            return _mapper.Map<BottleImgDto>(entity);
        }
    }
}
