using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Floor
{
    public int FloorId { get; set; }

    public string FloorName { get; set; } = null!;

    public virtual ICollection<Brand> Brands { get; set; } = new List<Brand>();
}
