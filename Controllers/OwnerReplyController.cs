using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurantfinalupdated.Data;
using restaurantfinalupdated.Models;

namespace restaurantfinalupdated.Controllers
{
    public class OwnerReplyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OwnerReplyController> _logger;

        public OwnerReplyController(ApplicationDbContext context, ILogger<OwnerReplyController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // POST: OwnerReply/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int reviewId, string reply)
        {
            try
            {
                _logger.LogInformation($"Reply attempt - ReviewId: {reviewId}, Reply: {reply}");

                var ownerId = HttpContext.Session.GetString("UserId");
                var userType = HttpContext.Session.GetString("UserType");

                _logger.LogInformation($"Session - UserId: {ownerId}, UserType: {userType}");

                if (string.IsNullOrEmpty(ownerId) || userType != "Owner")
                {
                    _logger.LogWarning("Unauthorized reply attempt");
                    return Json(new { success = false, message = "You must be logged in as an owner to reply." });
                }

                if (string.IsNullOrWhiteSpace(reply))
                {
                    return Json(new { success = false, message = "Reply cannot be empty." });
                }

                var review = await _context.Reviews
                    .Include(r => r.Restaurant)
                    .FirstOrDefaultAsync(r => r.Id == reviewId);

                if (review == null)
                {
                    _logger.LogWarning($"Review not found: {reviewId}");
                    return Json(new { success = false, message = "Review not found." });
                }

                if (review.Restaurant == null)
                {
                    _logger.LogWarning($"Restaurant not found for review: {reviewId}");
                    return Json(new { success = false, message = "Restaurant not found." });
                }

                _logger.LogInformation($"Review found - Restaurant OwnerId: {review.Restaurant.OwnerId}, Current OwnerId: {ownerId}");

                // Check if this restaurant belongs to the owner
                if (review.Restaurant.OwnerId != int.Parse(ownerId))
                {
                    _logger.LogWarning("Owner mismatch - cannot reply to this review");
                    return Json(new { success = false, message = "You can only reply to reviews on your own restaurants." });
                }

                // Update the review with owner's reply
                review.OwnerReply = reply;
                review.ReplyDate = DateTime.Now;

                _context.Update(review);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Reply saved successfully for review: {reviewId}");

                return Json(new
                {
                    success = true,
                    reply = reply,
                    replyDate = DateTime.Now.ToString("MMM dd, yyyy")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving reply");
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        // POST: OwnerReply/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int reviewId)
        {
            try
            {
                var ownerId = HttpContext.Session.GetString("UserId");
                var userType = HttpContext.Session.GetString("UserType");

                if (string.IsNullOrEmpty(ownerId) || userType != "Owner")
                {
                    return Json(new { success = false, message = "You must be logged in as an owner." });
                }

                var review = await _context.Reviews
                    .Include(r => r.Restaurant)
                    .FirstOrDefaultAsync(r => r.Id == reviewId);

                if (review == null)
                {
                    return Json(new { success = false, message = "Review not found." });
                }

                if (review.Restaurant == null)
                {
                    return Json(new { success = false, message = "Restaurant not found." });
                }

                // Check if this restaurant belongs to the owner
                if (review.Restaurant.OwnerId != int.Parse(ownerId))
                {
                    return Json(new { success = false, message = "You can only delete replies on your own restaurants." });
                }

                review.OwnerReply = null;
                review.ReplyDate = null;

                _context.Update(review);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting reply");
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
    }
}