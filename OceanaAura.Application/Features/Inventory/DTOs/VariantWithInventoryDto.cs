using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.Inventory.DTOs
{
    // OceanaAura.Application.Features.Inventory.DTOs
    public class VariantWithInventoryDto
    {
        public int CustomizeInventoryId { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public int LidId { get; set; }
        public int RegionId { get; set; }  // NEW
        public int BottleId { get; set; }
        public int StockQty { get; set; }
        public string? ImgUrlFront { get; set; }
        public string? ImgUrlBack { get; set; }
    }

    public record VariantCustmizationStockDto(
        int CustomizeInventoryId,
        int SizeId,
        int ColorId,
        int LidId,
        int RegionId,     // NEW
        int BottleId,
        int StockQty
    );

}
