using ComplaintTracker.Models;
using ComplaintTracker.Services;
using ComplaintTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ComplaintTracker.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ComplaintService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ComplaintService service, UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard(string? search, ComplaintStatus? status, ComplaintCategory? category, ComplaintPriority? priority)
        {
            var (total, open, inProgress, resolved) = await _service.GetStatsAsync();
            var complaints = await _service.GetComplaintsAsync(search, status, category, priority);

            var vm = new AdminDashboardViewModel
            {
                TotalComplaints = total,
                OpenComplaints = open,
                InProgressComplaints = inProgress,
                ResolvedComplaints = resolved,
                RecentComplaints = complaints.Take(5).ToList(),
                FilterModel = new ComplaintFilterViewModel
                {
                    SearchTerm = search,
                    StatusFilter = status,
                    CategoryFilter = category,
                    PriorityFilter = priority,
                    Complaints = complaints
                }
            };
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var complaint = await _service.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound();
            var vm = new ComplaintDetailsViewModel { Complaint = complaint };
            return View("~/Views/Complaint/Details.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(AdminUpdateViewModel model)
        {
            var adminId = _userManager.GetUserId(User)!;
            var success = await _service.UpdateStatusAsync(model.ComplaintId, model.Status, adminId, model.Comment);

            if (!success)
                TempData["Error"] = "Invalid status transition or complaint not found.";
            else
                TempData["Success"] = $"Status updated to {model.Status}.";

            return RedirectToAction(nameof(Details), new { id = model.ComplaintId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int complaintId, string content)
        {
            var adminId = _userManager.GetUserId(User)!;
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Comment cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = complaintId });
            }
            await _service.AddCommentAsync(complaintId, adminId, content, isAdmin: true);
            TempData["Success"] = "Comment added.";
            return RedirectToAction(nameof(Details), new { id = complaintId });
        }

        // API endpoint for testing
        [HttpGet]
        public async Task<IActionResult> GetComplaintApi(int id)
        {
            var complaint = await _service.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound(new { message = "Complaint not found" });
            return Json(new
            {
                complaint.Id,
                complaint.Title,
                complaint.Description,
                Category = complaint.Category.ToString(),
                Priority = complaint.Priority.ToString(),
                Status = complaint.Status.ToString(),
                complaint.CreatedAt,
                complaint.UpdatedAt,
                User = complaint.User?.FullName,
                CommentCount = complaint.Comments.Count
            });
        }
    }
}
