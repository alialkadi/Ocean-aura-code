namespace OceanaAura.Web.Models.Inventory
{
    public class BottleInventoryVM
    {
        public int BottleId { get; set; }
        public string? BottleName { get; set; }
        public string? BottleFront { get; set; }
        public string? BottleBack { get; set; }

        public List<LookupVM> Colors { get; set; } = new();
        public List<LookupVM> Lids { get; set; } = new();
        public List<LookupVM> Sizes { get; set; } = new();
        public List<VariantRowVM> Variants { get; set; } = new();
    }

    public class LookupVM
    {
        public int Id { get; set; }
        public int? SizeId { get; set; }
        public int? LidId { get; set; }
        public string NameEn { get; set; } = "";
        public string NameAr { get; set; } = "";
        public string? ImageURL { get; set; } // for colors if needed
    }

    public class VariantRowVM
    {
        public int VariantId { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; } = "";
        public string? ColorImage { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; } = "";
        public int LidId { get; set; }
        public string LidName { get; set; }
        public int StockQty { get; set; }
        public string? LidImage { get; set; }
    }
}
