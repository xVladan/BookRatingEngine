using FluentValidation;
using BookRatingEngine.Application.DTOs;
using BookRatingEngine.Domain.Entities;

namespace BookRatingEngine.Application.Validators
{
    public class CreateBookWithImageDtoValidator : AbstractValidator<CreateBookWithImageDto>
    {
        public CreateBookWithImageDtoValidator()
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
