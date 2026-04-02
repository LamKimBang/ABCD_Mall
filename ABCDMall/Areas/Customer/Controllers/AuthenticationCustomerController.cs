using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace ABCDMall.Areas.Customer.Controllers
{
    [Area("customer")]
    [Route("customer/authentication")]
    public class AuthenticationCustomerController : Controller
    {
        private AccountService accountService;
        private MailService mailService;
        private IConfiguration configuration;

        public AuthenticationCustomerController(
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

                var claimsIdentity = new ClaimsIdentity(claims, "CustomerScheme");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync("CustomerScheme", claimsPrincipal);

                return RedirectToAction("index", "movie");
            }
        }

        [Route("register")]
        public IActionResult Register()
        {
            return View("Register");
        }

        [HttpPost]
        [Route("register")]
        public IActionResult Register(Account account)
        {
            if (!ModelState.IsValid)
            {
                return View("Register");
            }
            else
            {
                account.AccountPassword = BCrypt.Net.BCrypt.HashPassword(account.AccountPassword);
                account.AccountRole = 2;
                if (accountService.Create(account))
                {
                    TempData["RegisterMsg"] = "Register successfully.";
                    return RedirectToAction("login");
                }
                else
                {
                    TempData["RegisterMsg"] = "Failed to register.";
                    return View("Register");
                }

            }
        }

        [Route("forget-password")]
        public IActionResult ForgetPassword()
        {
            return View("ForgetPassword");
        }

        [HttpPost]
        [Route("forget-password")]
        public IActionResult ForgetPassword(Account tempAccount)
        {
            if (!ModelState.IsValid)
            {
                return View("ForgetPassword");
            }
            else
            {
                var account = accountService.findByEmail(tempAccount.AccountEmail);
                if (account == null)
                {
                    TempData["ForgetPasswordFailMsg"] = "This email has not been registered yet.";
                    return View("ForgetPassword");
                }
                else
                {
                    account.AccountCode = Guid.NewGuid().ToString().Replace("-", "");
                    if (accountService.Update(account))
                    {
                        var baseUrl = configuration["BaseUrl"].ToString();
                        var href = baseUrl + "customer/authentication/reset-password?accountEmail=" + account.AccountEmail + "&accountCode=" + account.AccountCode;
                        var body = "Click <a href='" + href + "'>here</a> to reset password for your account";
                        var gmail = configuration["Gmail:Username"].ToString();
                        if (mailService.Send(gmail, account.AccountEmail, "Reset Password", body))
                        {
                            TempData["ForgetPasswordSuccessMsg"] = "A link has been sent to your email to reset your password.";
                        }
                        else
                        {
                            TempData["ForgetPasswordFailMsg"] = "Failed to send a link to your email.";
                        }
                        return View("ForgetPassword");
                    }
                    else
                    {
                        TempData["ForgetPasswordFailMsg"] = "Failed to update a new code.";
                        return View("ForgetPassword");
                    }
                }
            }
        }

        [Route("reset-password")]
        public IActionResult ResetPassword(string accountEmail, string accountCode)
        {
            var account = accountService.findByEmail(accountEmail);
            if (account == null)
            {
                TempData["ResetPasswordFailMsg"] = "Email does not exist";
                return View("ResetPassword");
            }
            else
            {
                if (account.AccountCode != accountCode)
                {
                    TempData["ResetPasswordFailMsg"] = "Security code is invalid";
                    return View("ResetPassword");
                }
                else
                {
                    ViewBag.accountEmail = accountEmail;
                    return View("ResetPassword");
                }
            }
        }

        [HttpPost]
        [Route("reset-password")]
        public IActionResult ResetPassword(Account tempAccount)
        {
            if (!ModelState.IsValid)
            {
                return View("ResetPassword");
            }
            else
            {
                var account = accountService.findByEmail(tempAccount.AccountEmail);
                account.AccountPassword = BCrypt.Net.BCrypt.HashPassword(tempAccount.AccountPassword);
                if (accountService.Update(account))
                {
                    TempData["ResetPasswordSuccessMsg"] = "Reset password successfully.";
                    return View("ResetPassword");
                }
                else
                {
                    TempData["ResetPasswordFailMsg"] = "Failed to reset password.";
                    return View("ResetPassword");
                }
            }
        }
    }
}
