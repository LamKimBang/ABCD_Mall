using ABCDMall.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Controllers
{
    [Route("floor")]
    public class FloorController : Controller
    {

        private FloorService floorService;

        public FloorController(FloorService _floorService)
        {
            floorService = _floorService;
        }
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.Floors = floorService.findAll();
            return View();
        }
    }
}
