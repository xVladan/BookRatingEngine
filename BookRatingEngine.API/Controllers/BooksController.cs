using BookRatingEngine.Application.DTOs;
using BookRatingEngine.Domain.Entities;
using BookRatingEngine.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.RegularExpressions;

namespace BookRatingEngine.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/books/top
        [HttpGet("top")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTopBooks()
        {
            var topBooks = await _context.Books
                .Select(b => new
                {
                    b.ID,
                    b.Title,
                    b.Description,
                    ReleaseDate = b.ReleaseDate.ToString("dd.MM.yyyy"),
                    b.CoverImageUrl,
                    b.Type,
                    b.MainActors,
                    AverageRating = b.Ratings.Any() ? b.Ratings.Average(r => r.Stars) : 0
                })
                .OrderByDescending(b => b.AverageRating)
                .Take(10)
                .ToListAsync();

            return Ok(topBooks);
        }

        // GET /api/books
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetBooks([FromQuery] BookQueryDto query)
        {
            var books = _context.Books.Include(b => b.Ratings).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Type))
            {
                string type = query.Type.Trim().ToLower();
                books = books.Where(b => b.Type.ToLower() == type);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var searchLower = query.Search.ToLower();

                var afterYearMatch = Regex.Match(searchLower, @"after (\d{4})");
                var olderThanMatch = Regex.Match(searchLower, @"older than (\d+)");
                var starMatch = Regex.Match(searchLower, @"(\d+) stars?");

                bool matchedNaturalLanguage = false;

                if (afterYearMatch.Success && int.TryParse(afterYearMatch.Groups[1].Value, out int afterYear))
                {
                    books = books.Where(b => b.ReleaseDate.Year > afterYear);
                    matchedNaturalLanguage = true;
                }

                if (olderThanMatch.Success && int.TryParse(olderThanMatch.Groups[1].Value, out int years))
                {
                    var cutoff = DateTime.Now.AddYears(-years);
                    books = books.Where(b => b.ReleaseDate < cutoff);
                    matchedNaturalLanguage = true;
                }

                if (starMatch.Success && int.TryParse(starMatch.Groups[1].Value, out int stars))
                {
                    books = books.Where(b => b.Ratings.Any() &&
                        Math.Round(b.Ratings.Average(r => r.Stars)) == stars);
                    matchedNaturalLanguage = true;
                }

                if (!matchedNaturalLanguage)
                {
                    books = books.Where(b =>
                        b.Title.ToLower().Contains(searchLower) ||
                        b.Description.ToLower().Contains(searchLower) ||
                        b.MainActors.ToLower().Contains(searchLower));
                }
            }

            if (query.Page > 0 && query.PageSize > 0)
            {
                books = books
                    .Skip((query.Page - 1) * query.PageSize)
                    .Take(query.PageSize);
            }

            var result = await books.ToListAsync();
            return Ok(result);
        }

        // GET /api/books/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Ratings)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (book == null) return NotFound();

            var avg = book.Ratings.Any() ? book.Ratings.Average(r => r.Stars) : 0;

            return Ok(new
            {
                book.ID,
                book.Title,
                book.Description,
                ReleaseDate = book.ReleaseDate.ToString("dd.MM.yyyy"),
                book.Type,
                book.CoverImageUrl,
                book.MainActors,
                AverageRating = avg,
                RatingCount = book.Ratings.Count
            });
        }

        // POST /api/books
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public async Task<IActionResult> CreateBook([FromForm] CreateBookWithImageDto dto)
        {
            string? imageUrl = null;

            if (dto.CoverImage != null && dto.CoverImage.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}_{dto.CoverImage.FileName}";
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using var stream = new FileStream(savePath, FileMode.Create);
                await dto.CoverImage.CopyToAsync(stream);

                imageUrl = $"/images/{fileName}";
            }

            var book = new Book
            {
                Title = dto.Title,
                Description = dto.Description,
                ReleaseDate = dto.ReleaseDate,
                Type = dto.Type.ToString(),
                MainActors = dto.MainActors,
                CoverImageUrl = imageUrl
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return Ok(book);
        }

        // PUT /api/books/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] CreateBookDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            book.Title = dto.Title;
            book.Description = dto.Description;
            book.ReleaseDate = dto.ReleaseDate;
            book.Type = dto.Type.ToString();
            book.CoverImageUrl = dto.CoverImageUrl;
            book.MainActors = dto.MainActors;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/books/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.Include(b => b.Ratings).FirstOrDefaultAsync(b => b.ID == id);
            if (book == null) return NotFound();

            _context.Ratings.RemoveRange(book.Ratings);
            _context.Books.Remove(book); 

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST /api/books/bulk-upload
        [HttpPost("bulk-upload")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> BulkUpload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty or missing");

            int successCount = 0;

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);

            await reader.ReadLineAsync();

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var cols = line.Split(',');

                if (cols.Length < 5)
                {
                    cols = ParseCsvLine(line);
                    if (cols.Length < 5) continue;
                }

                try
                {
                    var book = new Book
                    {
                        Title = cols[0].Trim(),
                        Description = cols[1].Trim(),
                        ReleaseDate = DateTime.Parse(cols[2].Trim('"', ' ', '\r', '\n')),
                        Type = cols[3].Trim(),
                        MainActors = cols[4].Trim()
                    };

                    _context.Books.Add(book);
                    successCount++;

                    if (successCount % 50000 == 0)
                        await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Greška pri obradi reda: {ex.Message}");
                    Console.WriteLine($"Red: {line}");
                    continue;
                }
            }

            await _context.SaveChangesAsync();
            return Ok($"{successCount} books imported successfully");
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in line)
            {
                if (c == '"')
                    inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                    sb.Append(c);
            }

            result.Add(sb.ToString());
            return result.ToArray();
        }
    }
}
