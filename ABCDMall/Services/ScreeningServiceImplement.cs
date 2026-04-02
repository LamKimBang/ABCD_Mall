using ABCDMall.Models;
using Microsoft.EntityFrameworkCore;

namespace ABCDMall.Services
{
    public class ScreeningServiceImplement : ScreeningService
    {
        private DatabaseContext DatabaseContext;

        public ScreeningServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public Screening findById(int screeningId)
        {
            return DatabaseContext.Screenings.Find(screeningId);
        }

        public List<Screening> findAvailableByMovieId(int movieId)
        {
            return DatabaseContext.Screenings
                .Where(s => s.MovieId == movieId && s.ScreeningTime > DateTime.Now)
                .OrderBy(s => s.ScreeningTime)
                .ToList();
        }

        public List<Screening> findByKeyword(string keyword)
        {
            return DatabaseContext.Screenings.Where(p => p.Movie.MovieName.Contains(keyword)).ToList();
        }

        public List<Screening> findAll()
        {
            return DatabaseContext.Screenings.ToList();
        }

        public bool Created(Screening screening)
        {
            try
            {
                DatabaseContext.Screenings.Add(screening);
                return DatabaseContext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                DatabaseContext.Screenings.Remove(DatabaseContext.Screenings.Find(id));
                return DatabaseContext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }
        public bool Update(Screening screening)
        {
            try
            {
                DatabaseContext.Entry(screening).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return DatabaseContext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Truy xuất danh sách các suất chiếu theo phòng chiếu (RoomId)
        /// và bao gồm thông tin của phim.
        /// </summary>
        /// <param name="roomId">Mã phòng chiếu cần tìm</param>
        /// <returns>Danh sách các suất chiếu có cùng RoomId</returns>
        public List<Screening> FindByRoomId(int roomId)
        {
            return DatabaseContext.Screenings
                           .Include(s => s.Movie) // Đảm bảo thuộc tính Movie (bao gồm MovieDuration) được load
                           .Where(s => s.RoomId == roomId)
                           .ToList();
        }


    }
}
