using BookRatingEngine.Application.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Application.Validators
{
    public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserDtoValidator()
        {
            RuleFor(x => x.DisplayName)
              .NotEmpty().WithMessage("DisplayName is required.")
              .Must(val => val.ToLower() != "string")
              .WithMessage("DisplayName cannot be 'string'.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Must(val => val.ToLower() != "string")
                .WithMessage("Email cannot be 'string'.");
        }
    }

}
