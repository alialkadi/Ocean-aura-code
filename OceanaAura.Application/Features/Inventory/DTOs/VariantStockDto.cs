using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.DTOs
{
    public record VariantStockDto(int VariantId, int BottleId, int ColorId, int SizeId, int LidId, int StockQty);
    public record AddVariantDto(int BottleId, int ColorId, int SizeId, int LidId, int StockQty);

}
