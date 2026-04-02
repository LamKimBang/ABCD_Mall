using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class GenreServiceImplement : GenreService
    {
        private DatabaseContext DatabaseContext;

        public GenreServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public List<Genre> findAll()
        {
            return DatabaseContext.Genres.ToList();
        }
    }
}
