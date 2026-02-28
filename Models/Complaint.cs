using System.ComponentModel.DataAnnotations;

namespace ComplaintTracker.Models
{
    public enum ComplaintStatus
    {
        Open,
        InProgress,
        Resolved
    }

    public enum ComplaintPriority
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum ComplaintCategory
    {
        Infrastructure,
        IT,
        HR,
        Facilities,
        Safety,
        Other
    }

    public class Complaint
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public ComplaintCategory Category { get; set; }
        public ComplaintPriority Priority { get; set; }
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public string? AssignedAdminId { get; set; }
        public virtual ApplicationUser? AssignedAdmin { get; set; }

        public virtual ICollection<ComplaintComment> Comments { get; set; } = new List<ComplaintComment>();
    }

    public class ComplaintComment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int ComplaintId { get; set; }
        public virtual Complaint? Complaint { get; set; }

        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public bool IsAdminComment { get; set; }
        public ComplaintStatus? StatusChangedTo { get; set; }
    }
}
