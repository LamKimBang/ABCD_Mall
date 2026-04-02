using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "1")]
    [Area("admin")]
    [Route("admin/account")]
    public class AccountAdminController : Controller
    {

        private AccountService accountService;
        private BookingService bookingService;

        public AccountAdminController(AccountService _accountService, BookingService _bookingService)
        {
            accountService = _accountService;
            bookingService = _bookingService;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.accounts = accountService.findAll();
            return View();
        }


        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminScheme");
            return RedirectToAction("login", "authentication");
        }
    }
}
