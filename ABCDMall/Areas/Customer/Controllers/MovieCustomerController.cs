using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ABCDMall.Areas.Customer.Controllers
{
    [Area("customer")]
    [Route("customer/movie")]
    public class MovieCustomerController : Controller
    {
        private MovieService movieService;
        private GenreService genreService;
        private RoomService roomService;
        private ScreeningService screeningService;

        public MovieCustomerController(
            MovieService _movieService,
            GenreService _genreService,
            RoomService _roomService,
            ScreeningService _screeningService
        )
        {
            movieService = _movieService;
            genreService = _genreService;
            roomService = _roomService;
            screeningService = _screeningService;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.movies = movieService.findAll();
            ViewBag.genres = genreService.findAll();
            return View("Index");
        }

        [Route("details")]
        public IActionResult Details(int movieId)
        {
            ViewBag.movie = movieService.findByMovieId(movieId);
            ViewBag.rooms = roomService.findAll();
            ViewBag.screenings = screeningService.findAvailableByMovieId(movieId);
            return View("Details");
        }

        [Route("find-by-genre")]
        public IActionResult FindByGenre(int genreId)
        {
            List<MovieDto> movies = new List<MovieDto>();
            if(genreId == -1)
            {
                foreach (var movie in movieService.findAll())
                {
                    var movieDto = new MovieDto
                    {
                        MovieId = movie.MovieId,
                        MovieName  = movie.MovieName,
                        GenreId = movie.GenreId,
                        MoviePremise = movie.MoviePremise,
                        MovieDuration = movie.MovieDuration,
                        MoviePoster = movie.MoviePoster
                    };
                    movies.Add(movieDto);
                }
                return new JsonResult(movies);
            }
            else
            {
                foreach (var movie in movieService.findByGenreId(genreId))
                {
                    var movieDto = new MovieDto
                    {
                        MovieId = movie.MovieId,
                        MovieName = movie.MovieName,
                        GenreId = movie.GenreId,
                        MoviePremise = movie.MoviePremise,
                        MovieDuration = movie.MovieDuration,
                        MoviePoster = movie.MoviePoster
                    };
                    movies.Add(movieDto);
                }
                return new JsonResult(movies);
            }
        }
    }
}
