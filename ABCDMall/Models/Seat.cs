using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Seat
{
    public int SeatId { get; set; }

    public int SeatNumber { get; set; }

    public string SeatRow { get; set; } = null!;

    public int RoomId { get; set; }

    public virtual ICollection<BookedSeat> BookedSeats { get; set; } = new List<BookedSeat>();

    public virtual Room Room { get; set; } = null!;
}
