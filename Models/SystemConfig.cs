using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class SystemConfig
    {
        public int Id { get; set; }

        [Required]
        public string ConfigKey { get; set; } = "";

        [Required]
        public string ConfigValue { get; set; } = "";
    }
}