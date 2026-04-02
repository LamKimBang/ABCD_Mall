using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface BookingService
    {
        public bool Create(Booking booking);

        public Booking CreateAndReturn(Booking booking);

        public List<Booking> findByAccountId(int accountId);
    }
}
