using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Screening
{
    public int ScreeningId { get; set; }

    public DateTime ScreeningTime { get; set; }

    public double ScreeningPrice { get; set; }

    public int MovieId { get; set; }

    public int RoomId { get; set; }

    public virtual ICollection<BookedSeat> BookedSeats { get; set; } = new List<BookedSeat>();

    public virtual Movie Movie { get; set; } = null!;

    public virtual Room Room { get; set; } = null!;
}
