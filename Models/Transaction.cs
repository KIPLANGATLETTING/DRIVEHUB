using System.ComponentModel.DataAnnotations;

namespace DriveHub.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        [Required]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        public decimal TotalAmount { get; set; }
    }
}