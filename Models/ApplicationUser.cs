using Microsoft.AspNetCore.Identity;

namespace ComplaintTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
