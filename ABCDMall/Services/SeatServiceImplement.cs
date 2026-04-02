using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class SeatServiceImplement : SeatService
    {
        private DatabaseContext DatabaseContext;

        public SeatServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public Seat findById(int seatId)
        {
            return DatabaseContext.Seats.Find(seatId);
        }

        public List<Seat> findByRoomId(int roomId)
        {
            return DatabaseContext.Seats
                .Where(s => s.RoomId == roomId)
                .OrderBy(s => s.SeatNumber)
                .ToList();
        }
    }
}
