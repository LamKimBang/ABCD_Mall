using ABCDMall.Models;
using Microsoft.EntityFrameworkCore;

namespace ABCDMall.Services
{
    public class BookedSeatServiceImplement : BookedSeatService
    {
        private DatabaseContext DatabaseContext;

        public BookedSeatServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public bool Create(BookedSeat bookedSeat)
        {
            try
            {
                DatabaseContext.BookedSeats.Add(bookedSeat);
                return DatabaseContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<BookedSeat> findAll()
        {
            return DatabaseContext.BookedSeats.ToList();
        }

        public List<BookedSeat> findByScreeningId(int screeningId)
        {
            return DatabaseContext.BookedSeats.Where(bs => bs.ScreeningId == screeningId).ToList();
        }

        public List<BookedSeat> findByAccountIdExtend(int accountId)
        {
            return DatabaseContext.BookedSeats
                .Include(bs => bs.Seat)
                .Include(bs => bs.Screening).ThenInclude(s => s.Movie)
                .Include(bs => bs.Screening).ThenInclude(s => s.Room)
                .Include(bs => bs.Booking)
                .Where(bs => bs.Booking.AccountId == accountId)
                .ToList();
        }
    }
}
