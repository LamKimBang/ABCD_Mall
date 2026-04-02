using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface BookedSeatService
    {
        public bool Create(BookedSeat bookedSeat);

        public List<BookedSeat> findAll();

        public List<BookedSeat> findByScreeningId(int screeningId);

        public List<BookedSeat> findByAccountIdExtend(int accountId);
    }
}
