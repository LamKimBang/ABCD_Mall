using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface SeatService
    {
        public Seat findById(int seatId);

        public List<Seat> findByRoomId(int roomId);
    }
}
