using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ABCDMall.Areas.Customer.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme", Roles = "2")]
    [Area("customer")]
    [Route("customer/account")]
    public class AccountCustomerController : Controller
    {
        private AccountService accountService;
        private BookingService bookingService;
        private BookedSeatService bookedSeatService;

        public AccountCustomerController(
            AccountService _accountService,
            BookingService _bookingService,
            BookedSeatService _bookedSeatService
        )
        {
            accountService = _accountService;
            bookingService = _bookingService;
            bookedSeatService = _bookedSeatService;
        }

        [Route("booking-history")]
        public IActionResult BookingHistory()
        {
            var account = accountService.findByEmail(User.FindFirst(ClaimTypes.Email).Value);
            var bookedSeats = bookedSeatService.findByAccountIdExtend(account.AccountId);

            var bookingDtos = bookedSeats
                .GroupBy(bs => bs.Booking.BookingId)
                .Select(g => new BookingHistoryDto
                {
                    BookingId = g.Key,
                    MovieName = g.First().Screening.Movie.MovieName,
                    RoomNumber = g.First().Screening.Room.RoomNumber,
                    BookedSeats = g.Select(bs => bs.Seat.SeatRow + bs.Seat.SeatNumber).ToList(),
                    ScreeningTime = g.First().Screening.ScreeningTime,
                    BookingTime = g.First().Booking.BookingDate,
                    TotalPrice = g.First().Booking.BookingTotalPrice
                })
                .OrderByDescending(dto => dto.BookingTime)
                .ToList();

            ViewBag.BookingHistory = bookingDtos;

            return View("BookingHistory");
        }

        [Route("change-password")]
        public IActionResult ChangePassword()
        {
            return View("ChangePassword");
        }

        [HttpPost]
        [Route("change-password")]
        public IActionResult ChangePassword(Account tempAccount)
        {
            if (!ModelState.IsValid)
            {
                return View("ChangePassword");
            }
            else
            {
                var account = accountService.findByEmail(User.FindFirst(ClaimTypes.Email).Value);
                account.AccountPassword = BCrypt.Net.BCrypt.HashPassword(tempAccount.AccountPassword);
                if (accountService.Update(account))
                {
                    TempData["ChangePasswordSuccessMsg"] = "Change password successfully.";
                    return View("ChangePassword");
                }
                else
                {
                    TempData["ChangePasswordFailMsg"] = "Failed to change password.";
                    return View("ChangePassword");
                }
            }
        }

        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CustomerScheme");
            return RedirectToAction("login", "authentication");
        }
    }
}
