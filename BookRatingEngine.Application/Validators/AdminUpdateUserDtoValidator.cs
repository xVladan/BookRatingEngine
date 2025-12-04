using BookRatingEngine.Application.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRatingEngine.Application.Validators
{
    public class AdminUpdateUserDtoValidator : AbstractValidator<AdminUpdateUserDto>
    {
        public AdminUpdateUserDtoValidator()
        {
            RuleFor(x => x.DisplayName)
               .NotEmpty().WithMessage("DisplayName is required.")
               .Must(val => val.ToLower() != "string")
               .WithMessage("DisplayName cannot be 'string'.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Must(val => val.ToLower() != "string")
                .WithMessage("Email cannot be 'string'.");

            RuleForEach(x => x.Roles)
                .Must(role => new[] { "Admin", "Moderator", "User" }.Contains(role))
                .WithMessage("Invalid role.");

        }
    }

}
