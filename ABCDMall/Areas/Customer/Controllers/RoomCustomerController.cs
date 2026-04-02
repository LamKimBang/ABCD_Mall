using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Security.Claims;

namespace ABCDMall.Areas.Customer.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme", Roles = "2")]
    [Area("customer")]
    [Route("customer/room")]
    public class RoomCustomerController : Controller
    {
        private SeatService seatService;
        private ScreeningService screeningService;
        private RoomService roomService;
        private BookedSeatService bookedSeatService;
        private AccountService accountService;
        private BookingService bookingService;
        private IConfiguration configuration;

        public RoomCustomerController(
            SeatService _seatService,
            ScreeningService _screeningService,
            RoomService _roomService,
            BookedSeatService _bookedSeatService,
            AccountService _accountService,
            BookingService _bookingService,
            IConfiguration _configuration
        )
        {
            seatService = _seatService;
            screeningService = _screeningService;
            roomService = _roomService;
            bookedSeatService = _bookedSeatService;
            accountService = _accountService;
            bookingService = _bookingService;
            configuration = _configuration;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index(int screeningId, int roomId)
        {
            HttpContext.Session.Remove("selectedSeats");

            ViewBag.seats = seatService.findByRoomId(roomId);
            ViewBag.room = roomService.findById(roomId);
            ViewBag.screening = screeningService.findById(screeningId);
            ViewBag.rows = seatService.findByRoomId(roomId).Select(s => s.SeatRow).Distinct().OrderBy(r => r).ToList();
            ViewBag.bookedSeatIds = new List<int>();

            foreach (var bookedSeat in bookedSeatService.findByScreeningId(screeningId))
            {
                ViewBag.bookedSeatIds.Add(bookedSeat.SeatId);
            }

            return View("Index");
        }

        private static readonly object _sessionLock = new();

        [Route("select-seat")]
        public IActionResult SelectSeat(int seatId, bool select)
        {
            lock (_sessionLock)
            {
                if (select)
                {
                    var seat = seatService.findById(seatId);
                    var seatDto = new SeatDto
                    {
                        SeatId = seat.SeatId,
                        SeatNumber = seat.SeatNumber,
                        SeatRow = seat.SeatRow,
                        RoomId = seat.RoomId
                    };
                    if (HttpContext.Session.GetString("selectedSeats") == null)
                    {
                        var selectedSeats = new List<SeatDto>();
                        selectedSeats.Add(seatDto);
                        HttpContext.Session.SetString("selectedSeats", JsonConvert.SerializeObject(selectedSeats));
                    }
                    else
                    {
                        List<SeatDto> selectedSeats = JsonConvert.DeserializeObject<List<SeatDto>>(HttpContext.Session.GetString("selectedSeats"));
                        selectedSeats.Add(seatDto);
                        HttpContext.Session.SetString("selectedSeats", JsonConvert.SerializeObject(selectedSeats));
                    }
                }
                else
                {
                    List<SeatDto> selectedSeats = JsonConvert.DeserializeObject<List<SeatDto>>(HttpContext.Session.GetString("selectedSeats"));
                    selectedSeats.RemoveAll(s => s.SeatId == seatId);
                    if (selectedSeats.Count > 0)
                    {
                        HttpContext.Session.SetString("selectedSeats", JsonConvert.SerializeObject(selectedSeats));
                    }
                    else
                    {
                        HttpContext.Session.Remove("selectedSeats");
                    }
                }
                return Json(new { success = true });
            }
        }

        [Route("checkout")]
        public IActionResult Checkout(int screeningId, int roomId)
        {
            ViewBag.room = roomService.findById(roomId);
            ViewBag.screening = screeningService.findById(screeningId);

            //var selectedSeatsJson = HttpContext.Session.GetString("selectedSeats");

            var sessionValue = HttpContext.Session.GetString("selectedSeats");

            if (sessionValue != null)
            {
                Console.WriteLine("selectedSeats raw session value: " + sessionValue);
            }

            if (HttpContext.Session.GetString("selectedSeats") != null)
            {
                List<SeatDto> selectedSeats = JsonConvert.DeserializeObject<List<SeatDto>>(HttpContext.Session.GetString("selectedSeats"));
                ViewBag.selectedSeats = selectedSeats;

                List<int> selectedSeatIds = new List<int>();

                foreach (var selectedSeat in selectedSeats)
                {
                    selectedSeatIds.Add(selectedSeat.SeatId);
                }
                ViewBag.selectedSeatIds = selectedSeatIds;

                var screeningPrice = ViewBag.screening.ScreeningPrice;
                ViewBag.totalPrice = screeningPrice * selectedSeats.Count;
                ViewBag.PostUrl = configuration["Paypal:PostUrl"].ToString();
                ViewBag.ReturnUrl = configuration["Paypal:ReturnUrl"].ToString();
                ViewBag.Business = configuration["Paypal:Business"].ToString();

                //List<SeatDto> selectedSeats;
                //try
                //{
                //    selectedSeats = JsonConvert.DeserializeObject<List<SeatDto>>(selectedSeatsJson);
                //}
                //catch
                //{
                //    selectedSeats = null;
                //}

                //if (selectedSeats != null && selectedSeats.Any())
                //{
                //    ViewBag.selectedSeats = selectedSeats;
                //    ViewBag.selectedSeatIds = selectedSeats.Select(s => s.SeatId).ToList();
                //    ViewBag.totalPrice = ViewBag.screening.ScreeningPrice * selectedSeats.Count;
                //    ViewBag.PostUrl = configuration["Paypal:PostUrl"].ToString();
                //    ViewBag.ReturnUrl = configuration["Paypal:ReturnUrl"].ToString();
                //    ViewBag.Business = configuration["Paypal:Business"].ToString();
                //}
                //else
                //{
                //    ViewBag.totalPrice = 0;
                //}
            }
            else
            {
                ViewBag.totalPrice = 0;
            }
            return View("Checkout");
        }

        [HttpGet("paypal-success")]
        public IActionResult PayPalReturn(string custom)
        {
            if (string.IsNullOrWhiteSpace(custom))
            {
                return BadRequest("Missing custom data.");
            }

            var parts = custom.Split('|');
            if (parts.Length != 2)
            {
                return BadRequest("Invalid custom format.");
            }

            if (!int.TryParse(parts[0], out int screeningId))
            {
                return BadRequest("Invalid screening ID.");
            }

            var seatIds = parts[1]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s =>
                {
                    if (int.TryParse(s, out int id)) return id;
                    return -1;
                })
                .Where(id => id > 0)
                .ToList();

            if (!seatIds.Any())
            {
                return BadRequest("No valid seats.");
            }

            var account = accountService.findByEmail(User.FindFirst(ClaimTypes.Email).Value);
            var screening = screeningService.findById(screeningId);
            var booking = new Booking
            {
                BookingTotalPrice = seatIds.Count * screening.ScreeningPrice,
                BookingDate = DateTime.Now,
                AccountId = account.AccountId
            };
            var newBooking = bookingService.CreateAndReturn(booking);
            if (newBooking == null) return StatusCode(500, "Failed to save booking.");

            foreach (var seatId in seatIds)
            {
                var bookedSeat = new BookedSeat
                {
                    SeatId = seatId,
                    ScreeningId = screeningId,
                    BookingId = newBooking.BookingId
                };
                if (!bookedSeatService.Create(bookedSeat)) return StatusCode(500, "Failed to save booking.");
            }

            return View("PaypalSuccess");
        }
    }
}
