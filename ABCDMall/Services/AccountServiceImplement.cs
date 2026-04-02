using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class AccountServiceImplement : AccountService
    {
        private DatabaseContext DatabaseContext;

        public AccountServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public bool Create(Account account)
        {
            try
            {
                DatabaseContext.Accounts.Add(account);
                return DatabaseContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Update(Account account)
        {
            try
            {
                DatabaseContext.Entry(account).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return DatabaseContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Account findByEmail(string accountEmail)
        {
            return DatabaseContext.Accounts.SingleOrDefault(a => a.AccountEmail == accountEmail);
        }

        public Account Login(string accountEmail, string accountPassword)
        {
            var account = findByEmail(accountEmail);
            if (account != null)
            {
                if(BCrypt.Net.BCrypt.Verify(accountPassword, account.AccountPassword))
                {
                    return account;
                }
            }
            return null;
        }

        public List<Account> findAll()
        {
            return DatabaseContext.Accounts.ToList();
        }
    }
}
