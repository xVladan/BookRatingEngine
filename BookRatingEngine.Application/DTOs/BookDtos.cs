using BookRatingEngine.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Application.DTOs
{
    public class BookQueryDto
    {
        public string? Type { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; }
    }

    public class CreateBookDto
    {

        public string Title { get; set; }
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        public string? CoverImageUrl { get; set; } 
        public BookType Type { get; set; } // Book / Comic
        public string MainActors { get; set; }
    }

}
