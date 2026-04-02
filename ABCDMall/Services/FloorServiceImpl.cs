using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class FloorServiceImpl : FloorService
    {
        private DatabaseContext db;

        public FloorServiceImpl(DatabaseContext _db)
        {
            db = _db;
        }
        public List<Floor> findAll()
        {
            return db.Floors.ToList();
        }
        public List<Floor> findByFloorId(int floorId)
        {
            return db.Floors.Where(f => f.FloorId == floorId).ToList();
        }

    }
}
