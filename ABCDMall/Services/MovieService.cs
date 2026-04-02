using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface MovieService
    {
        public List<Movie> findAll();

        public Movie findByMovieId(int movieId);

        public List<Movie> findByGenreId(int genreId);
        public bool Created(Movie movie);
        public bool Delete(int id);
        public bool Update(Movie movie);
        public List<Movie> findByKeyword(string keyword);
    }
}
