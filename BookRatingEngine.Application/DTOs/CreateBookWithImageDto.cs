using BookRatingEngine.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BookRatingEngine.Application.DTOs
{
    public class CreateBookWithImageDto
    {
        public  string Title { get; set; }
        public  string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        public BookType Type { get; set; } // Book / Comic
        public  string MainActors { get; set; }
        public IFormFile? CoverImage { get; set; }
    }
}
