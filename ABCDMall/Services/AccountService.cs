using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface AccountService
    {
        public bool Create(Account account);

        public bool Update(Account account);

        public Account findByEmail(string accountEmail);

        public Account Login(string accountEmail, string accountPassword);

        public List<Account> findAll();
    }
}
