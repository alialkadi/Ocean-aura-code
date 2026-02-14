using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.DTOs
{
    // DTOs
    public record OptionStockDto(int Id, int ColorId, int SizeId, int RegionId, int StockQty);
    public record ColorSizeDto(int SizeId, string SizeName, int StockQty);
    public record CheckStockResult(int AvailableQty, bool Ok);


}
