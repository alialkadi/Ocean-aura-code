using OceanaAura.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Domain.Entities
{
    // Domain
    public class OptionInventory : BaseEntity
    {
        public int RegionId { get; set; }
        public int ColorId { get; set; }   // LookUpEnums.CategoryCode.ProductColor
        public int SizeId { get; set; }   // LookUpEnums.CategoryCode.ProductSize
        public int StockQty { get; set; }  // 0 => sold out
        [Timestamp] public byte[]? RowVersion { get; set; }
    }

}
