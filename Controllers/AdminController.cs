using DriveHub.Data;
using DriveHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("AdminLoggedIn") == "true";
        }

        [HttpGet]
        public IActionResult Access()
        {
            if (IsAdminLoggedIn())
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Access(string secretCode)
        {
            var adminSetting = await _context.AdminSettings
                .FirstOrDefaultAsync(s => s.SettingKey == "AdminSecretCode");

            if (adminSetting == null || secretCode != adminSetting.SettingValue)
            {
                ViewBag.Error = "Invalid secret code!";
                return View();
            }

            HttpContext.Session.SetString("AdminLoggedIn", "true");
            HttpContext.Session.SetString("AdminAccessTime", DateTime.Now.ToString());

            return RedirectToAction("Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Access");
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var totalCars = await _context.Cars.CountAsync();
            var availableCars = await _context.Cars.CountAsync(c => c.Status == "Available");
            var soldCars = await _context.Cars.CountAsync(c => c.Status == "Sold");
            var totalCustomers = await _context.Customers.CountAsync();
            var totalSalesCount = await _context.Transactions.CountAsync();
            var totalSales = await _context.Transactions.SumAsync(t => t.TotalAmount);
            var recentTransactions = await _context.Transactions
                .Include(t => t.Car)
                .Include(t => t.Customer)
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalCars = totalCars;
            ViewBag.AvailableCars = availableCars;
            ViewBag.SoldCars = soldCars;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.TotalSales = totalSales;
            ViewBag.RecentTransactions = recentTransactions;
            ViewBag.TotalSalesCount = totalSalesCount;

            return View();
        }

        public async Task<IActionResult> ManageCars()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var cars = await _context.Cars.OrderByDescending(c => c.AddedDate).ToListAsync();
            return View(cars);
        }

        public IActionResult AddCar()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCar(Car car, List<IFormFile> carImages, string[] Features)
        {
            if (ModelState.IsValid)
            {
                // Handle features
                if (Features != null && Features.Any())
                {
                    car.Features = string.Join(",", Features);
                }

                // Save car first to get ID
                car.AddedDate = DateTime.Now;
                car.Status = "Available";
                _context.Cars.Add(car);
                await _context.SaveChangesAsync();

                int carId = car.Id;

                // Save images if any
                if (carImages != null && carImages.Any())
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/cars");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    bool isFirstImage = true;

                    for (int i = 0; i < carImages.Count; i++)
                    {
                        var file = carImages[i];
                        if (file != null && file.Length > 0)
                        {
                            var fileName = $"{carId}_{DateTime.Now:yyyyMMddHHmmss}_{i}_{file.FileName}";
                            var filePath = Path.Combine(uploadsFolder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var imageUrl = "/images/cars/" + fileName;

                            if (isFirstImage)
                            {
                                car.ImageUrl = imageUrl;
                                _context.Cars.Update(car);
                                isFirstImage = false;
                            }

                            _context.CarImages.Add(new CarImage
                            {
                                CarId = carId,
                                ImageUrl = imageUrl,
                                DisplayOrder = i,
                                IsPrimary = (i == 0),
                                UploadedAt = DateTime.Now
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = $"Car added successfully with {(carImages != null ? carImages.Count : 0)} images!";
                return RedirectToAction("ManageCars");
            }
            return View(car);
        }

        public async Task<IActionResult> EditCar(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Access");

            var car = await _context.Cars
                .Include(c => c.CarImages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (car == null)
                return NotFound();

            ViewBag.ExistingImages = car.CarImages.OrderBy(i => i.DisplayOrder).ToList();

            if (!string.IsNullOrEmpty(car.Features))
            {
                ViewBag.SelectedFeatures = car.Features.Split(',').ToList();
            }
            else
            {
                ViewBag.SelectedFeatures = new List<string>();
            }

            return View(car);
        }

        [HttpPost]
        public async Task<IActionResult> EditCar(Car car, List<IFormFile> carImages, string[] Features)
        {
            if (ModelState.IsValid)
            {
                var existingCar = await _context.Cars
                    .Include(c => c.CarImages)
                    .FirstOrDefaultAsync(c => c.Id == car.Id);

                if (existingCar == null)
                    return NotFound();

                // Update basic info
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.Price = car.Price;
                existingCar.Color = car.Color;
                existingCar.Transmission = car.Transmission;
                existingCar.FuelType = car.FuelType;
                existingCar.Mileage = car.Mileage;
                existingCar.Description = car.Description;
                existingCar.Status = car.Status;
                existingCar.EngineSize = car.EngineSize;
                existingCar.Drivetrain = car.Drivetrain;
                existingCar.Condition = car.Condition;
                existingCar.BodyType = car.BodyType;
                existingCar.Location = car.Location;

                // Handle features
                if (Features != null && Features.Any())
                {
                    existingCar.Features = string.Join(",", Features);
                }
                else
                {
                    existingCar.Features = null;
                }

                // Add new images
                if (carImages != null && carImages.Any())
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/cars");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    int maxOrder = existingCar.CarImages.Any() ? existingCar.CarImages.Max(i => i.DisplayOrder) + 1 : 1;

                    foreach (var file in carImages)
                    {
                        if (file != null && file.Length > 0)
                        {
                            var fileName = $"{existingCar.Id}_{DateTime.Now:yyyyMMddHHmmss}_{maxOrder}_{file.FileName}";
                            var filePath = Path.Combine(uploadsFolder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            _context.CarImages.Add(new CarImage
                            {
                                CarId = existingCar.Id,
                                ImageUrl = "/images/cars/" + fileName,
                                DisplayOrder = maxOrder++,
                                IsPrimary = false,
                                UploadedAt = DateTime.Now
                            });
                        }
                    }
                }

                // Set main image to the first image in order
                var firstImage = existingCar.CarImages.OrderBy(i => i.DisplayOrder).FirstOrDefault();
                if (firstImage != null)
                {
                    existingCar.ImageUrl = firstImage.ImageUrl;
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Car updated successfully!";
                return RedirectToAction("ManageCars");
            }
            return View(car);
        }

        public async Task<IActionResult> DeleteCar(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var car = await _context.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            return View(car);
        }

        [HttpPost, ActionName("DeleteCar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                var carImages = await _context.CarImages.Where(i => i.CarId == id).ToListAsync();
                foreach (var img in carImages)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                _context.CarImages.RemoveRange(carImages);
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Car deleted successfully!";
            }

            return RedirectToAction("ManageCars");
        }

        public async Task<IActionResult> MarkAvailable(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var car = await _context.Cars.FindAsync(id);
            if (car != null && car.Status == "Sold")
            {
                car.Status = "Available";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Car marked as available!";
            }

            return RedirectToAction("ManageCars");
        }

        public async Task<IActionResult> ViewCustomers()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var customers = await _context.Customers.OrderByDescending(c => c.RegisteredDate).ToListAsync();
            return View(customers);
        }

        public async Task<IActionResult> ViewSales()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction("Access");
            }

            var sales = await _context.Transactions
                .Include(t => t.Car)
                .Include(t => t.Customer)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            ViewBag.TotalSales = sales.Sum(s => s.TotalAmount);
            ViewBag.TotalTransactions = sales.Count;

            return View(sales);
        }
    }
}