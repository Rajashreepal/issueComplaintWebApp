using System.ComponentModel.DataAnnotations;
using ComplaintTracker.Models;

namespace ComplaintTracker.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string? Department { get; set; }

        [Display(Name = "Register as Admin")]
        public bool IsAdmin { get; set; }

        [Display(Name = "Admin Registration Key")]
        public string? AdminKey { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    public class CreateComplaintViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public ComplaintCategory Category { get; set; }
        public ComplaintPriority Priority { get; set; }
    }

    public class ComplaintDetailsViewModel
    {
        public Complaint Complaint { get; set; } = null!;
        public string NewComment { get; set; } = string.Empty;
    }

    public class AdminUpdateViewModel
    {
        public int ComplaintId { get; set; }
        public ComplaintStatus Status { get; set; }
        public string? Comment { get; set; }
    }

    public class ComplaintFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public ComplaintStatus? StatusFilter { get; set; }
        public ComplaintCategory? CategoryFilter { get; set; }
        public ComplaintPriority? PriorityFilter { get; set; }
        public List<Complaint> Complaints { get; set; } = new();
    }

    public class AdminDashboardViewModel
    {
        public int TotalComplaints { get; set; }
        public int OpenComplaints { get; set; }
        public int InProgressComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public List<Complaint> RecentComplaints { get; set; } = new();
        public ComplaintFilterViewModel FilterModel { get; set; } = new();
    }
}
