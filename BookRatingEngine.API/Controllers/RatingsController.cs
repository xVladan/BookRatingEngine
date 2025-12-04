using BookRatingEngine.Application.DTOs;
using BookRatingEngine.Domain.Entities;
using BookRatingEngine.Infrastructure;
using BookRatingEngine.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookRatingEngine.API.Controllers
{
    [ApiController]
    [Route("api/books/{bookId}/[controller]")]
    public class RatingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RatingsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST /api/books/{bookId}/rate
        [HttpPost]
        [Authorize(Roles = "User,Admin,Moderator")]
        public async Task<IActionResult> RateBook(int bookId, [FromBody] RatingDto dto)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound("Book not found");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var existingRating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.BookID == bookId && r.UserID == user.Id);

            if (existingRating != null)
            {
                existingRating.Stars = dto.Stars;
            }
            else
            {
                var rating = new Rating
                {
                    BookID = bookId,
                    UserID = user.Id,
                    Stars = dto.Stars
                };
                _context.Ratings.Add(rating);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET /api/books/{bookId}/rating
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetRating(int bookId)
        {
            var ratings = await _context.Ratings.Where(r => r.BookID == bookId).ToListAsync();

            if (!ratings.Any())
                return Ok(new { Average = 0, Count = 0 });

            double avg = ratings.Average(r => r.Stars);
            return Ok(new { Average = avg, Count = ratings.Count });
        }
    }
}
