namespace ABCDMall.Models
{
    public class BrandDto
    {
        public int BrandId { get; set; }

        public string BrandName { get; set; } = null!;

        public string BrandImage { get; set; } = null!;

        public int FloorId { get; set; }

        public string BrandDescription { get; set; } = null!;

        public int BrandTypeId { get; set; }

        public string? BrandImageStore { get; set; }
    }
}