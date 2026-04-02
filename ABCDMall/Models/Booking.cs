using System;
using System.Collections.Generic;

namespace ABCDMall.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public double BookingTotalPrice { get; set; }

    public DateTime BookingDate { get; set; }

    public int AccountId { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<BookedSeat> BookedSeats { get; set; } = new List<BookedSeat>();
}
