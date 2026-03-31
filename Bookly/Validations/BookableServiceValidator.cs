using Bookly.Constants;
using Bookly.Entity.DTOs;

using FluentValidation;

namespace Bookly.Validations
{
    public class BookableServiceValidator : AbstractValidator<BookableServiceDto>
    {
        public BookableServiceValidator()
        {
            RuleSet("Create", () =>
            {
                GeneralRules();
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.BookableService.IdRequired);

                GeneralRules();
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.BookableService.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.BranchId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.BookableService.BranchIdRequired);

            RuleFor(_ => _.ServiceName)
                .NotEmpty()
                .WithMessage(ValidationMessages.BookableService.NameRequired)
                .MaximumLength(200)
                .WithMessage(ValidationMessages.BookableService.NameMaxLength);

            RuleFor(_ => _.DurationMins)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.BookableService.DurationMinValue)
                .LessThanOrEqualTo(480)
                .WithMessage(ValidationMessages.BookableService.DurationMaxValue);
        }
    }
}
