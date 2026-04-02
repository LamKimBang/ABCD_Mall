using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class BrandType
{
    public int BrandTypeId { get; set; }

    public string? BrandTypeName { get; set; }

    public virtual ICollection<Brand> Brands { get; set; } = new List<Brand>();
}
