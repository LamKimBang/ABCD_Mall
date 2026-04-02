namespace ABCDMall.Models
{
    public class SeatDto
    {
        public int SeatId { get; set; }

        public int SeatNumber { get; set; }

        public string SeatRow { get; set; } = null!;

        public int RoomId { get; set; }
    }
}
