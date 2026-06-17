using System.ComponentModel.DataAnnotations;

namespace DriveHub.Models
{
    public class AdminSetting
    {
        public int Id { get; set; }

        [Required]
        public string SettingKey { get; set; } = string.Empty;

        [Required]
        public string SettingValue { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}