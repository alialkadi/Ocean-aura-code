using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Features.BottleImg.Queries.GetAllBottleImgs
{
    public class GetAllBottleImg
    {
        public int Id { get; set; }
        public string ImgUrlFront { get; set; }
        public string ImgUrlBack { get; set; }

        public int SizeId { get; set; }
        public int ColorId { get; set; }

        public int LidId { get; set; }
    }
    public class AvailabilityItemDto
    {
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public int LidId { get; set; }

        // Stock for this region (0 if not present)
        public int StockQty { get; set; }

        // Preview images from BottleImg (may be null)
        public string? ImgUrlFront { get; set; }
        public string? ImgUrlBack { get; set; }
    }

}
