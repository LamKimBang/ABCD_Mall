using ABCDMall.Models;
using Microsoft.EntityFrameworkCore;

namespace ABCDMall.Services
{
    public class BookingServiceImplement : BookingService
    {
        private DatabaseContext DatabaseContext;

        public BookingServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public bool Create(Booking booking)
        {
            try
            {
                DatabaseContext.Bookings.Add(booking);
                return DatabaseContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Booking CreateAndReturn(Booking booking)
        {
            try
            {
                DatabaseContext.Bookings.Add(booking);
                DatabaseContext.SaveChanges();
                return booking;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Booking> findByAccountId(int accountId)
        {
            return DatabaseContext.Bookings.Where(b => b.AccountId == accountId).ToList();
        }
    }
}
