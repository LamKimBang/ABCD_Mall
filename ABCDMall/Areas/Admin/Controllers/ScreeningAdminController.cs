using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Castle.Core.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "1")]
    [Area("admin")]
    [Route("admin/screening")]
    public class ScreeningAdminController : Controller
    {
        private MovieService movieService;
        private ScreeningService screeningService;
        private IWebHostEnvironment webHostEnvironment;
        private RoomService roomService;

        public ScreeningAdminController(MovieService _movieService, IWebHostEnvironment _webHostEnvironment, ScreeningService _screeningService, RoomService _roomService)
        {
            movieService = _movieService;
            webHostEnvironment = _webHostEnvironment;
            screeningService = _screeningService;
            roomService = _roomService;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.screenings = screeningService.findAll();
            return View();
        }

        [HttpGet]
        [Route("add")]
        public IActionResult Add()//HttpGet load danh muc
        {
            var screening = new Screening();
            ViewBag.movies = movieService.findAll();
            ViewBag.rooms = roomService.findAll();
            return View("Add", screening);
        }

        [Route("add")]
        public IActionResult Add(Screening screening)
        {
            if(screening == null)
            {
                TempData["Msg"] = "Failed1";
                return RedirectToAction("add");
            }
            List<Screening> tempScreenings = screeningService.FindByRoomId(screening.RoomId);
            if (tempScreenings == null)
            {
                if (screeningService.Created(screening))
                {
                    TempData["Msg"] = "Success";
                    return RedirectToAction("index");
                }
            }
            else
            {
                var movie = movieService.findByMovieId(screening.MovieId);
                foreach (var tempScreening in tempScreenings)
                {
                    TimeSpan newDurationSpan = movie.MovieDuration.ToTimeSpan();
                    TimeSpan existingDurationSpan = tempScreening.Movie.MovieDuration.ToTimeSpan();

                    // Calculate end times
                    DateTime newEndTime = screening.ScreeningTime + existingDurationSpan;
                    DateTime existingEndTime = tempScreening.ScreeningTime + newDurationSpan;

                    bool isOverlapping =
                    screening.ScreeningTime < existingEndTime &&
                    tempScreening.ScreeningTime < newEndTime;

                    if (isOverlapping)
                    {
                        TempData["Msg"] = "Failed2";
                        return RedirectToAction("add");
                    }

                }
                if (screeningService.Created(screening))
                {
                    TempData["Msg"] = "Success";
                    return RedirectToAction("index");
                }
                else
                {
                    TempData["Msg"] = $"Time: {screening.ScreeningTime}, Price: {screening.ScreeningPrice}, movie: {screening.MovieId}, room: {screening.RoomId}";
                    return RedirectToAction("add");
                }
            }
            TempData["Msg"] = "Failed4";
            return RedirectToAction("add");

        }


        [HttpGet]
        [Route("edit")]
        public IActionResult Edit(int id)
        {
            ViewBag.movies = movieService.findAll();
            ViewBag.rooms = roomService.findAll();
            var screening = screeningService.findById(id);
            return View("Edit", screening);
        }
        [HttpPost]
        [Route("edit")]
        public IActionResult Edit(int id, Screening screening)
        {
            if (screening == null)
            {
                TempData["Msg"] = "Failed1";
                return RedirectToAction("edit");
            }
            List<Screening> tempScreenings = screeningService.FindByRoomId(screening.RoomId);
            if (tempScreenings == null)
            {
                if (screeningService.Update(screening))
                {
                    TempData["Msg"] = "Success";
                    return RedirectToAction("index");
                }
            }
            else
            {
                var movie = movieService.findByMovieId(screening.MovieId);
                foreach (var tempScreening in tempScreenings)
                {
                    TimeSpan newDurationSpan = movie.MovieDuration.ToTimeSpan();
                    TimeSpan existingDurationSpan = tempScreening.Movie.MovieDuration.ToTimeSpan();

                    // Calculate end times
                    DateTime newEndTime = screening.ScreeningTime + existingDurationSpan;
                    DateTime existingEndTime = tempScreening.ScreeningTime + newDurationSpan;

                    bool isOverlapping =
                    screening.ScreeningTime < existingEndTime &&
                    tempScreening.ScreeningTime < newEndTime;

                    if (isOverlapping)
                    {
                        TempData["Msg"] = "Failed2";
                        return RedirectToAction("edit");
                    }

                }
                if (screeningService.Update(screening))
                {
                    TempData["Msg"] = "Success";
                    return RedirectToAction("index");
                }
                else
                {
                    TempData["Msg"] = "Failed";
                    return RedirectToAction("edit", "screening", new { Id = id });
                }
            }
            TempData["Msg"] = "Failed4";
            return RedirectToAction("edit");

            
        }

        [Route("Searchbykeyword")]
        public IActionResult SearchByKeyword(string keyword)
        {
            ViewBag.screenings = screeningService.findByKeyword(keyword);
            ViewBag.keyword = keyword;
            return View("Index");
        }

        [HttpGet]
        [Route("delete")]
        public IActionResult Delete(int id)
        {
            if (screeningService.Delete(id))
            {
                TempData["Msg"] = "Success";
            }
            else
            {
                TempData["Msg"] = "Failed";
            }
            return RedirectToAction("Index");
        }

    }
}

