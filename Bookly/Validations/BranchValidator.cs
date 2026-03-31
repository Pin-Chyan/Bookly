using Bookly.Constants;
using Bookly.Entity.DTOs;

using FluentValidation;

namespace Bookly.Validations
{
    public class BranchValidator : AbstractValidator<BranchDto>
    {
        public BranchValidator()
        {
            RuleSet("Create", () =>
            {
                GeneralRules();
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Branch.IdRequired);

                GeneralRules();
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Branch.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.BranchName)
                .NotEmpty()
                .WithMessage(ValidationMessages.Branch.NameRequired)
                .MaximumLength(200)
                .WithMessage(ValidationMessages.Branch.NameMaxLength);

            RuleFor(_ => _.Address)
                .NotEmpty()
                .WithMessage(ValidationMessages.Branch.AddressRequired)
                .MaximumLength(500)
                .WithMessage(ValidationMessages.Branch.AddressMaxLength);

            RuleFor(_ => _.Phone)
                .MaximumLength(20)
                .WithMessage(ValidationMessages.Branch.PhoneMaxLength)
                .When(_ => !string.IsNullOrEmpty(_.Phone));
        }
    }
}
