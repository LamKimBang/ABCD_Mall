using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Brand
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public string BrandImage { get; set; } = null!;

    public int FloorId { get; set; }

    public string BrandDescription { get; set; } = null!;

    public int BrandTypeId { get; set; }

    public string? BrandImageStore { get; set; }

    public virtual BrandType BrandType { get; set; } = null!;

    public virtual Floor Floor { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
