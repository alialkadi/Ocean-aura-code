using MediatR;
using OceanaAura.Application.Features.Inventory.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Queries
{
    public record GetOptionStockByColorQuery(int ColorId, int RegionId)
    : IRequest<List<OptionStockDto>>;

    // Queries
    public record GetAvailableQtyQuery(int ColorId, int SizeId, int RegionId)
        : IRequest<CheckStockResult>;

    

}
