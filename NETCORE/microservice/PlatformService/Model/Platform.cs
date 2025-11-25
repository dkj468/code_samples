using System.ComponentModel.DataAnnotations;

namespace PlatformService.Model
{
    public class Platform
    {
        [Key]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Publisher  { get; set; }

        public decimal  Cost { get; set; }
    }
}
