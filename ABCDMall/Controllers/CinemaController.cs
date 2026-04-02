using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Controllers
{
    [Route("cinema")]
    public class CinemaController : Controller
    {

        [Route("index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
