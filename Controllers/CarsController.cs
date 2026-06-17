using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DriveHub.Data;
using DriveHub.Models;

namespace DriveHub.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cars (Browse all available cars)
        public async Task<IActionResult> Index(string searchMake, string searchModel, string? fuelType, string? transmission, string? sortOrder)
        {
            var cars = _context.Cars.Where(c => c.Status == "Available").AsQueryable();

            // Get distinct makes for dropdown
            var makes = await _context.Cars
                .Where(c => c.Status == "Available")
                .Select(c => c.Make)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
            ViewBag.Makes = makes;

            // Get models for dropdown
            var models = await _context.Cars
                .Where(c => c.Status == "Available")
                .Select(c => c.Model)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
            ViewBag.Models = models;

            // Apply filters
            if (!string.IsNullOrEmpty(searchMake))
                cars = cars.Where(c => c.Make == searchMake);

            if (!string.IsNullOrEmpty(searchModel))
                cars = cars.Where(c => c.Model == searchModel);

            if (!string.IsNullOrEmpty(fuelType))
                cars = cars.Where(c => c.FuelType == fuelType);

            if (!string.IsNullOrEmpty(transmission))
                cars = cars.Where(c => c.Transmission == transmission);

            // Apply sorting
            sortOrder = sortOrder?.ToLower();
            switch (sortOrder)
            {
                case "price_asc":
                    cars = cars.OrderBy(c => c.Price);
                    break;
                case "price_desc":
                    cars = cars.OrderByDescending(c => c.Price);
                    break;
                case "year_asc":
                    cars = cars.OrderBy(c => c.Year);
                    break;
                case "year_desc":
                    cars = cars.OrderByDescending(c => c.Year);
                    break;
                default:
                    cars = cars.OrderByDescending(c => c.AddedDate);
                    break;
            }

            // Store filter values for view
            ViewBag.SearchMake = searchMake;
            ViewBag.SearchModel = searchModel;
            ViewBag.SelectedFuelType = fuelType;
            ViewBag.SelectedTransmission = transmission;
            ViewBag.CurrentSort = sortOrder;

            return View(await cars.ToListAsync());
        }

        // GET: Cars/GetModelsByMake
        [HttpGet]
        public async Task<JsonResult> GetModelsByMake(string make)
        {
            IQueryable<Car> query = _context.Cars.Where(c => c.Status == "Available");

            if (!string.IsNullOrEmpty(make))
            {
                query = query.Where(c => c.Make == make);
            }

            var models = await query
                .Select(c => c.Model)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            return Json(models);
        }

        // GET: Cars/GetAllModels
        [HttpGet]
        public async Task<JsonResult> GetAllModels()
        {
            var models = await _context.Cars
                .Where(c => c.Status == "Available")
                .Select(c => c.Model)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            return Json(models);
        }

        // GET: Cars/Details
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var car = await _context.Cars
                .Include(c => c.CarImages)  // ✅ Make sure this is here
                .FirstOrDefaultAsync(m => m.Id == id);

            if (car == null)
                return NotFound();

            var similarCars = await _context.Cars
                .Where(c => c.Status == "Available" && c.Id != id && c.Make == car.Make)
                .OrderByDescending(c => c.AddedDate)
                .Take(6)
                .ToListAsync();

            ViewBag.SimilarCars = similarCars;

            return View(car);
        }
    }
    
}