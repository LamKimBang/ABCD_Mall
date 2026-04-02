namespace ABCDMall.Models
{
    public class BookingHistoryDto
    {
        public int BookingId { get; set; }

        public string MovieName { get; set; } = null!;

        public int RoomNumber { get; set; }

        public List<string> BookedSeats { get; set; } = new();

        public DateTime ScreeningTime { get; set; }

        public DateTime BookingTime { get; set; }

        public double TotalPrice { get; set; }
    }
}
