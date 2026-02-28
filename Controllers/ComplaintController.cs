using ComplaintTracker.Models;
using ComplaintTracker.Services;
using ComplaintTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ComplaintTracker.Controllers
{
    [Authorize]
    public class ComplaintController : Controller
    {
        private readonly ComplaintService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public ComplaintController(ComplaintService service, UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? search, ComplaintStatus? status, ComplaintCategory? category, ComplaintPriority? priority)
        {
            var userId = _userManager.GetUserId(User);
            var complaints = await _service.GetComplaintsAsync(search, status, category, priority, userId);

            var vm = new ComplaintFilterViewModel
            {
                SearchTerm = search,
                StatusFilter = status,
                CategoryFilter = category,
                PriorityFilter = priority,
                Complaints = complaints
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateComplaintViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User)!;
            var complaint = new Complaint
            {
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                Priority = model.Priority,
                UserId = userId,
                Status = ComplaintStatus.Open,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _service.CreateComplaintAsync(complaint);
            TempData["Success"] = "Complaint submitted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var complaint = await _service.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && complaint.UserId != userId)
                return Forbid();

            var vm = new ComplaintDetailsViewModel { Complaint = complaint };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int complaintId, string content)
        {
            var userId = _userManager.GetUserId(User)!;
            var isAdmin = User.IsInRole("Admin");

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Comment cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = complaintId });
            }

            await _service.AddCommentAsync(complaintId, userId, content, isAdmin);
            TempData["Success"] = "Comment added.";
            return RedirectToAction(nameof(Details), new { id = complaintId });
        }
    }
}
