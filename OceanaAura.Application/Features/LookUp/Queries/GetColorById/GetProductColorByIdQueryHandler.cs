using AutoMapper;
using MediatR;
using OceanaAura.Application.Contracts.Logging;
using OceanaAura.Application.Features.ProductColor.Queries.GetAllProductColors;
using OceanaAura.Application.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.LookUp.Queries.GetColorById
{
    public class GetProductColorByIdQueryHandler
      : IRequestHandler<GetProductColorByIdQuery, ProductColorDto>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppLogger<GetProductColorByIdQueryHandler> _logger;

        public GetProductColorByIdQueryHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IAppLogger<GetProductColorByIdQueryHandler> logger)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductColorDto> Handle(
            GetProductColorByIdQuery request,
            CancellationToken cancellationToken)
        {
            if (request == null)
            {
                return null;
            }
            var color = await _unitOfWork
                .productColorRepository
                .GetByIdAsync(request.Id);

            if (color == null)
            {
                _logger.LogWarning($"ProductColor with ID {request.Id} was not found.");
                return null; // or throw NotFoundException if you use one
            }

            _logger.LogInformation($"ProductColor with ID {request.Id} retrieved successfully.");

            return _mapper.Map<ProductColorDto>(color);
        }
    }
}
