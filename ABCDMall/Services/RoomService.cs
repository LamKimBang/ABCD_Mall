using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface RoomService
    {
        public List<Room> findAll();

        public Room findById(int roomId);
    }
}
