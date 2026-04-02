using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class RoomServiceImplement : RoomService
    {
        private DatabaseContext DatabaseContext;

        public RoomServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public List<Room> findAll()
        {
            return DatabaseContext.Rooms.ToList();
        }

        public Room findById(int roomId)
        {
            return DatabaseContext.Rooms.Find(roomId);
        }
    }
}
