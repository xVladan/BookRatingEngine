using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Domain.Entities
{
    public class Book
    {
        public int ID { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? CoverImageUrl { get; set; }
        public required string Type { get; set; }
        public required string MainActors { get; set; }

        public List<Rating> Ratings { get; set; } = new();
    }
}
