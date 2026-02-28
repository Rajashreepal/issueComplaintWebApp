using ComplaintTracker.Data;
using ComplaintTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ComplaintTracker.Services
{
    public class ComplaintService
    {
        private readonly ApplicationDbContext _context;

        public ComplaintService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Valid status transitions
        private static readonly Dictionary<ComplaintStatus, List<ComplaintStatus>> _validTransitions = new()
        {
            { ComplaintStatus.Open, new List<ComplaintStatus> { ComplaintStatus.InProgress } },
            { ComplaintStatus.InProgress, new List<ComplaintStatus> { ComplaintStatus.Resolved, ComplaintStatus.Open } },
            { ComplaintStatus.Resolved, new List<ComplaintStatus>() }
        };

        public bool IsValidTransition(ComplaintStatus from, ComplaintStatus to)
        {
            return _validTransitions.ContainsKey(from) && _validTransitions[from].Contains(to);
        }

        public async Task<Complaint?> GetComplaintByIdAsync(int id)
        {
            return await _context.Complaints
                .Include(c => c.User)
                .Include(c => c.AssignedAdmin)
                .Include(c => c.Comments)
                    .ThenInclude(cm => cm.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Complaint>> GetComplaintsAsync(string? searchTerm, ComplaintStatus? status, ComplaintCategory? category, ComplaintPriority? priority, string? userId = null)
        {
            var query = _context.Complaints
                .Include(c => c.User)
                .Include(c => c.Comments)
                .AsQueryable();

            if (userId != null)
                query = query.Where(c => c.UserId == userId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            if (category.HasValue)
                query = query.Where(c => c.Category == category.Value);

            if (priority.HasValue)
                query = query.Where(c => c.Priority == priority.Value);

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<Complaint> CreateComplaintAsync(Complaint complaint)
        {
            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();
            return complaint;
        }

        public async Task<bool> UpdateStatusAsync(int complaintId, ComplaintStatus newStatus, string adminId, string? comment)
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null) return false;

            if (!IsValidTransition(complaint.Status, newStatus)) return false;

            var oldStatus = complaint.Status;
            complaint.Status = newStatus;
            complaint.UpdatedAt = DateTime.Now;
            complaint.AssignedAdminId = adminId;

            var historyComment = new ComplaintComment
            {
                ComplaintId = complaintId,
                UserId = adminId,
                Content = comment ?? $"Status changed from {oldStatus} to {newStatus}",
                IsAdminComment = true,
                StatusChangedTo = newStatus,
                CreatedAt = DateTime.Now
            };
            _context.ComplaintComments.Add(historyComment);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddCommentAsync(int complaintId, string userId, string content, bool isAdmin)
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null) return false;

            var comment = new ComplaintComment
            {
                ComplaintId = complaintId,
                UserId = userId,
                Content = content,
                IsAdminComment = isAdmin,
                CreatedAt = DateTime.Now
            };
            _context.ComplaintComments.Add(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(int total, int open, int inProgress, int resolved)> GetStatsAsync()
        {
            var total = await _context.Complaints.CountAsync();
            var open = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Open);
            var inProgress = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.InProgress);
            var resolved = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Resolved);
            return (total, open, inProgress, resolved);
        }
    }
}
