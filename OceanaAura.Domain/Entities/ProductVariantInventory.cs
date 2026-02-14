using OceanaAura.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Domain.Entities
{
    public class ProductVariantInventory : BaseEntity
    {

        // Base product
        [Required] public int BottleId { get; set; } // FK -> Bottle

        // LookUpEntity keys
        [Required] public int ColorId { get; set; }  // LookUpEnums.CategoryCode.ProductColor
        [Required] public int SizeId { get; set; }  // LookUpEnums.CategoryCode.ProductSize
        [Required] public int LidId { get; set; }
        [Range(0, int.MaxValue)]
        public int StockQty { get; set; }

        [Timestamp] public byte[]? RowVersion { get; set; }
    }
}
