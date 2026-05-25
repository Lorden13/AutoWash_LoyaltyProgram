using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoWashProMVC.Models;

namespace AutoWashProMVC.Controllers
{
    public class HomeController : Controller
    {
        // Pre-populated hardcoded Services catalog
        private static readonly List<ServiceItem> ServicesCatalog = new List<ServiceItem>
        {
            new ServiceItem { Id = 1, Name = "Rửa xe phổ thông", Description = "Rửa vỏ xe, xịt gầm sạch bụi cơ bản và xịt khô áp lực trung bình. Phù hợp cho xe đi hàng ngày.", Price = 35000, ImageUrl = "https://images.unsplash.com/photo-1520340356584-f9917d1eea6f?q=80&w=600", Duration = "15 phút" },
            new ServiceItem { Id = 2, Name = "Combo Cao cấp", Description = "Rửa vỏ tuyết bọt khí nén siêu mịn, xịt gầm Hydro áp lực cao, tẩy ố phanh và làm sạch dưỡng xích/sên chuyên sâu.", Price = 85000, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?q=80&w=600", Duration = "30 phút" },
            new ServiceItem { Id = 3, Name = "Chăm sóc VIP", Description = "Toàn bộ combo cao cấp + phủ bóng giáp nhựa cao cấp, sấy khí nóng khí nén và đặc quyền ưu tiên xếp hàng đợi VIP siêu tốc.", Price = 150000, ImageUrl = "https://images.unsplash.com/photo-1552930294-6b595f4c2974?q=80&w=600", Duration = "45 phút" }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Service()
        {
            return View(ServicesCatalog);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                return RedirectToAction("Index");
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Simple prototype credential bypass - accepts any valid length phone/password
            if (string.IsNullOrEmpty(model.Phone) || string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("", "Số điện thoại hoặc Mật khẩu không hợp lệ!");
                return View(model);
            }

            // Initialize Session
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("UserDisplayName", "Khách Hàng Demo");
            HttpContext.Session.SetString("UserPhone", model.Phone);
            HttpContext.Session.SetString("UserTier", "Platinum Member");
            HttpContext.Session.SetString("UserPoints", "350");

            // Seed user vehicles list in session
            var vehicles = new List<string> { "51G - 123.45 (Honda Vision)", "51A - 999.99 (SH Mode)" };
            HttpContext.Session.SetString("UserVehicles", JsonSerializer.Serialize(vehicles));

            TempData["SuccessMessage"] = "Đăng nhập hệ thống AutoWash Pro thành công!";
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Đăng xuất tài khoản thành công!";
            return RedirectToAction("Index");
        }

        public IActionResult MyBooking()
        {
            // Protect My Booking with authorization check
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                TempData["ErrorMessage"] = "Bạn vui lòng đăng nhập trước khi truy cập trang Lịch trình!";
                return RedirectToAction("Login");
            }

            // Load bookings from session or seed empty state for prototype
            var bookingsStr = HttpContext.Session.GetString("UserBookings");
            List<BookingViewModel> bookings;

            if (!string.IsNullOrEmpty(bookingsStr))
            {
                bookings = JsonSerializer.Deserialize<List<BookingViewModel>>(bookingsStr) ?? new List<BookingViewModel>();
            }
            else
            {
                // Seed a default booking for high-fidelity presentation
                bookings = new List<BookingViewModel>
                {
                    new BookingViewModel
                    {
                        PlateNumber = "51G - 123.45",
                        VehicleType = "Honda Vision",
                        ServiceId = 2,
                        ServiceName = "Combo Cao cấp",
                        Price = 85000,
                        TimeSlot = "09:00 AM",
                        BookingDate = DateTime.Now.ToString("dd/MM/yyyy"),
                        Status = "In Progress"
                    }
                };
                HttpContext.Session.SetString("UserBookings", JsonSerializer.Serialize(bookings));
            }

            return View(bookings);
        }

        [HttpPost]
        public IActionResult Book(int serviceId, string plateNumber, string vehicleType, string timeSlot, string bookingDate)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                TempData["ErrorMessage"] = "Bạn vui lòng đăng nhập trước khi thực hiện đặt lịch!";
                return RedirectToAction("Login");
            }

            var service = ServicesCatalog.FirstOrDefault(s => s.Id == serviceId);
            if (service == null)
            {
                TempData["ErrorMessage"] = "Gói dịch vụ không hợp lệ!";
                return RedirectToAction("Service");
            }

            var bookingsStr = HttpContext.Session.GetString("UserBookings");
            List<BookingViewModel> bookings = !string.IsNullOrEmpty(bookingsStr) 
                ? JsonSerializer.Deserialize<List<BookingViewModel>>(bookingsStr) ?? new List<BookingViewModel>()
                : new List<BookingViewModel>();

            var newBooking = new BookingViewModel
            {
                PlateNumber = string.IsNullOrEmpty(plateNumber) ? "51G - 123.45" : plateNumber,
                VehicleType = string.IsNullOrEmpty(vehicleType) ? "Honda Vision" : vehicleType,
                ServiceId = serviceId,
                ServiceName = service.Name,
                Price = service.Price,
                TimeSlot = string.IsNullOrEmpty(timeSlot) ? "08:00 AM" : timeSlot,
                BookingDate = string.IsNullOrEmpty(bookingDate) ? DateTime.Now.ToString("dd/MM/yyyy") : bookingDate,
                Status = "Pending"
            };

            bookings.Add(newBooking);
            HttpContext.Session.SetString("UserBookings", JsonSerializer.Serialize(bookings));

            TempData["SuccessMessage"] = $"Đặt lịch '{service.Name}' thành công cho xe {newBooking.PlateNumber}!";
            return RedirectToAction("MyBooking");
        }

        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                TempData["ErrorMessage"] = "Bạn vui lòng đăng nhập để xem thông tin hồ sơ!";
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult AddVehicle(string newPlate, string newType)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(newPlate) || string.IsNullOrEmpty(newType))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin phương tiện!";
                return RedirectToAction("Profile");
            }

            var vehiclesStr = HttpContext.Session.GetString("UserVehicles");
            List<string> vehicles = !string.IsNullOrEmpty(vehiclesStr)
                ? JsonSerializer.Deserialize<List<string>>(vehiclesStr) ?? new List<string>()
                : new List<string>();

            vehicles.Add($"{newPlate.ToUpper().Trim()} ({newType.Trim()})");
            HttpContext.Session.SetString("UserVehicles", JsonSerializer.Serialize(vehicles));

            TempData["SuccessMessage"] = $"Đăng ký xe mới {newPlate.ToUpper()} thành công!";
            return RedirectToAction("Profile");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
