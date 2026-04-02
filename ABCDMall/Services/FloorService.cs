using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface FloorService
    {
        public List<Floor> findAll();
        public List<Floor> findByFloorId(int floorId);

    }
}
