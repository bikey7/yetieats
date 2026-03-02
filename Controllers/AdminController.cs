using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurantfinalupdated.Data;
using restaurantfinalupdated.Models;

namespace restaurantfinalupdated.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper method to check if user is admin
        private bool IsAdmin()
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userType))
                return false;

            return userType == "Admin";
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Admin only area.";
                return RedirectToAction("Login", "Account");
            }

            // Get statistics
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalOwners = await _context.Users.CountAsync(u => u.UserType == "Owner");
            ViewBag.TotalCustomers = await _context.Users.CountAsync(u => u.UserType == "User");
            ViewBag.TotalRestaurants = await _context.Restaurants.CountAsync();
            ViewBag.PendingRestaurants = await _context.Restaurants.CountAsync(r => !r.IsApproved);
            ViewBag.ApprovedRestaurants = await _context.Restaurants.CountAsync(r => r.IsApproved);
            ViewBag.TotalReviews = await _context.Reviews.CountAsync();

            return View();
        }

        // GET: Admin/PendingRestaurants - THIS IS WHAT YOU NEED
        public async Task<IActionResult> PendingRestaurants()
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Admin only area.";
                return RedirectToAction("Login", "Account");
            }

            var pendingRestaurants = await _context.Restaurants
                .Include(r => r.Owner)
                .Where(r => !r.IsApproved)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            return View(pendingRestaurants);
        }

        // POST: Admin/ApproveRestaurant/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRestaurant(int id)
        {
            if (!IsAdmin())
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant != null)
            {
                restaurant.IsApproved = true;
                _context.Update(restaurant);
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Restaurant '{restaurant.Name}' approved successfully! It is now visible to users.";
            }

            return RedirectToAction(nameof(PendingRestaurants));
        }

        // POST: Admin/RejectRestaurant/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRestaurant(int id)
        {
            if (!IsAdmin())
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant != null)
            {
                var restaurantName = restaurant.Name;
                _context.Restaurants.Remove(restaurant);
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Restaurant '{restaurantName}' has been rejected and removed.";
            }

            return RedirectToAction(nameof(PendingRestaurants));
        }

        // GET: Admin/ApprovedRestaurants
        public async Task<IActionResult> ApprovedRestaurants()
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Admin only area.";
                return RedirectToAction("Login", "Account");
            }

            var approvedRestaurants = await _context.Restaurants
                .Include(r => r.Owner)
                .Include(r => r.Reviews)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            return View(approvedRestaurants);
        }

        // GET: Admin/ManageUsers
        public async Task<IActionResult> ManageUsers()
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Admin only area.";
                return RedirectToAction("Login", "Account");
            }

            var users = await _context.Users
                .Include(u => u.OwnedRestaurants)
                .Include(u => u.Reviews)
                .OrderBy(u => u.UserType)
                .ThenBy(u => u.Name)
                .ToListAsync();

            return View(users);
        }

        // POST: Admin/ToggleUserStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            if (!IsAdmin())
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                _context.Update(user);
                await _context.SaveChangesAsync();

                var status = user.IsActive ? "activated" : "deactivated";
                TempData["Message"] = $"User '{user.Name}' {status} successfully!";
            }

            return RedirectToAction(nameof(ManageUsers));
        }

        // GET: Admin/RestaurantDetails/5
        public async Task<IActionResult> RestaurantDetails(int? id)
        {
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Admin only area.";
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var restaurant = await _context.Restaurants
                .Include(r => r.Owner)
                .Include(r => r.Reviews)
                    .ThenInclude(r => r.User!)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (restaurant == null)
            {
                return NotFound();
            }

            return View(restaurant);
        }
    }
}