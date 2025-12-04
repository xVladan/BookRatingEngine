using BookRatingEngine.Application.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Application.Validators
{
    public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
    {
        public CreateBookDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .Must(val => val.ToLower() != "string")
                .WithMessage("Title cannot be 'string'.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .Must(val => val.ToLower() != "string")
                .WithMessage("Description cannot be 'string'.");

            RuleFor(x => x.MainActors)
                .NotEmpty().WithMessage("MainActors is required.")
                .Must(val => val.ToLower() != "string")
                .WithMessage("MainActors cannot be 'string'.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Type must be either 'Book' or 'Comic'.");
        }
    }
}
