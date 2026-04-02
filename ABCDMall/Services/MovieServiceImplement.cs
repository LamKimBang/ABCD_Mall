using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class MovieServiceImplement : MovieService
    {
        private DatabaseContext DatabaseContext;

        public MovieServiceImplement(DatabaseContext _DatabaseContext)
        {
            DatabaseContext = _DatabaseContext;
        }

        public List<Movie> findAll()
        {
            return DatabaseContext.Movies.ToList();
        }

        public Movie findByMovieId(int movieId)
        {
            return DatabaseContext.Movies.Find(movieId);
        }

        public List<Movie> findByGenreId(int genreId)
        {
            return DatabaseContext.Movies.Where(m => m.GenreId == genreId).ToList();
        }

        public bool Created(Movie movie)
        {
            try
            {
                DatabaseContext.Movies.Add(movie);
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
                DatabaseContext.Movies.Remove(DatabaseContext.Movies.Find(id));
                return DatabaseContext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }
        public bool Update(Movie movie)
        {
            try
            {
                DatabaseContext.Entry(movie).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return DatabaseContext.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        public List<Movie> findByKeyword(string keyword)
        {
            return DatabaseContext.Movies.Where(p => p.MovieName.Contains(keyword)).ToList();
        }
    }
}
