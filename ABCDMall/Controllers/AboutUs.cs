using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Controllers
{
    [Route("about_us")]
    public class AboutUsController : Controller
    {

        [Route("index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
