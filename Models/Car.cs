using System.ComponentModel.DataAnnotations;

namespace DriveHub.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required]
        public string Make { get; set; } = string.Empty;

        [Required]
        public string Model { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Color { get; set; } = string.Empty;

        public string Transmission { get; set; } = string.Empty;

        public string FuelType { get; set; } = string.Empty;

        public int Mileage { get; set; }

        public string? ImageUrl { get; set; }

        public string? Description { get; set; }

        public string Status { get; set; } = "Available";
        public string? EngineSize { get; set; } // e.g., "990cc", "1.8L"
        public int? EngineCapacity { get; set; } // e.g., 990, 1800
        public string? Drivetrain { get; set; }
        public string? Condition { get; set; }
        public string? BodyType { get; set; }
        public string? Location { get; set; }
        public string? Features { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
        public virtual ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
    }
}



