using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface ScreeningService
    {
        public Screening findById(int screeningId);

        public List<Screening> findAvailableByMovieId(int movieId);

        public List<Screening> findByKeyword(string keyword);

        public List<Screening> findAll();

        public bool Created(Screening screening);
        public bool Delete(int id);
        public bool Update(Screening Screening);
        public List<Screening> FindByRoomId(int roomId);

    }
}
