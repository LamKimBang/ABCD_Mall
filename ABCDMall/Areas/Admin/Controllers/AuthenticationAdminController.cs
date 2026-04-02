using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/authentication")]
    public class AuthenticationAdminController : Controller
    {
        private AccountService accountService;
        private MailService mailService;
        private IConfiguration configuration;

        public AuthenticationAdminController(
            AccountService _accountService,
            MailService _mailService,
            IConfiguration _configuration
        )
        {
            accountService = _accountService;
            configuration = _configuration;
            mailService = _mailService;
        }

        [Route("")]
        [Route("login")]
        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(string accountEmail, string accountPassword)
        {
            var account = accountService.Login(accountEmail, accountPassword);
            if (account == null)
            {
                TempData["LoginMsg"] = "Failed to login.";
                return View("Login");
            }
            else
            {
                var claims = new List<Claim>();

                claims.Add(new Claim(ClaimTypes.Email, account.AccountEmail));
                claims.Add(new Claim(ClaimTypes.Role, account.AccountRole.ToString()));

                var claimsIdentity = new ClaimsIdentity(claims, "AdminScheme");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync("AdminScheme", claimsPrincipal);

                //return RedirectToAction("index", "brand");
                return RedirectToAction("index", "brand", new { area = "admin" });

            }
        }
    }
}
