using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "1")]
    [Area("admin")]
    [Route("admin/movie")]
    public class MovieAdminController : Controller
    {
        private MovieService movieService;
        private GenreService genreService;
        private IWebHostEnvironment webHostEnvironment;

        public MovieAdminController(MovieService _movieService, IWebHostEnvironment _webHostEnvironment, GenreService _genreService)
        {
            movieService = _movieService;
            webHostEnvironment = _webHostEnvironment;
            genreService = _genreService;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.movies = movieService.findAll();
            return View();
        }

        [HttpGet]
        [Route("add")]
        public IActionResult Add()//HttpGet load danh muc
        {
            var movie = new Movie();
            ViewBag.genres = genreService.findAll();
            return View("Add", movie);
        }

        [Route("add")]
        public IActionResult Add(Movie movie, IFormFile file)
        {
            ViewBag.genres = genreService.findAll();
            Console.WriteLine(ViewBag.genres = genreService.findAll());
            if (file == null)
            {
                movie.MoviePoster = "images.png";
            }
            else
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "images/movie/poster", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                movie.MoviePoster = fileName;

            }
            if (movieService.Created(movie))
            {
                TempData["Msg"] = "Success";
                return RedirectToAction("index");
            }
            else
            {
                TempData["Msg"] = "Failed";
                return RedirectToAction("add");
            }
        }

        [HttpGet]
        [Route("delete")]
        public IActionResult Delete(int id)
        {
            if (movieService.Delete(id))
            {
                TempData["Msg"] = "Success";
            }
            else
            {
                TempData["Msg"] = "Failed";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("edit")]
        public IActionResult Edit(int id)
        {
            ViewBag.genres = genreService.findAll();
            var movie = movieService.findByMovieId(id);
            return View("Edit", movie);
        }
        [HttpPost]
        [Route("edit")]
        public IActionResult Edit(int id, Movie movie, IFormFile file)
        {
            if (file != null)
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "images/movie/poster", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                movie.MoviePoster = fileName;

            }
            if (movieService.Update(movie))
            {
                TempData["Msg"] = "Success";
                return RedirectToAction("index");
            }
            else
            {
                TempData["Msg"] = "Failed";
                return RedirectToAction("edit", "movie", new { Id = id });
            }
        }

        [Route("Searchbykeyword")]
        public IActionResult SearchByKeyword(string keyword)
        {
            ViewBag.movies = movieService.findByKeyword(keyword);
            ViewBag.keyword = keyword;
            return View("Index");
        }

        /*[Route("details")]
        public IActionResult Details(int id)
        {
            //ViewBag.products = brandService.findByBrandId(id);
            ViewBag.brands = brandService.findById(id);
            return View("Details");
        }*/

        /*[Route("details")]
        public IActionResult Details(int id)
        {
            ViewBag.products = productService.findAll();
            ViewBag.brand = brandService.findById(id);
            return View("Details");
        }*/
    }
}

