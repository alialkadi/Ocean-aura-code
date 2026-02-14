using OceanaAura.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Domain.Entities
{
    public class CustomizeInventory : BaseEntity
    {

        // Variant dimensions (no external “bottle” id required by the caller)
        [Required] public int? SizeId { get; set; }
        [Required] public int? ColorId { get; set; }
        [Required] public int? LidId { get; set; }
        [Required] public int? RegionId { get; set; }

        // Resolved mapping to BottleImg (internal usage)
        [Required] public int? BottleId { get; set; } // FK -> BottleImg.Id

        [Range(0, int.MaxValue)]
        public int ?StockQty { get; set; }

        [Timestamp] public byte[]? RowVersion { get; set; }
    }
}
