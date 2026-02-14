using MediatR;
using OceanaAura.Application.Features.Inventory.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.Commands
{
    // Commands
    public record SetOptionStockCommand(int ColorId, int SizeId, int RegionId, int StockQty, byte[]? RowVersion)
        : IRequest<OptionStockDto>;
    // Commands
    public record DecreaseOptionStockCommand(int ColorId, int SizeId, int RegionId, int Quantity)
        : IRequest<bool>;
}
