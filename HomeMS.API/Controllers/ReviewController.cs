using Microsoft.AspNetCore.Mvc;
using HomeMS.Application.Services;
using System.Security.Claims;

namespace HomeMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IPropertyReviewService _reviewService;

        public ReviewsController(IPropertyReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // 1. GET: api/reviews/property/{propertyId}
        [HttpGet("property/{propertyId}")]
        public async Task<IActionResult> GetReviews(int propertyId) // Changed to int
        {
            var reviews = await _reviewService.GetPropertyReviewsAsync(propertyId);
            return Ok(reviews);
        }

        // 2. POST: api/reviews
        [HttpPost]
        public async Task<IActionResult> PostReview([FromBody] SubmitReviewRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim)) 
                    return Unauthorized("Please sign in to submit a review.");

                Guid tenantId = Guid.Parse(userIdClaim);

                var review = await _reviewService.SubmitReviewAsync(
                    tenantId, 
                    request.PropertyId, 
                    request.Rating, 
                    request.Comment
                );

                return Ok(review);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class SubmitReviewRequest
    {
        public int PropertyId { get; set; } // Changed to int
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}