using Bookly.Constants;
using Bookly.Entity.DTOs;
using Bookly.Service.Interfaces;

using FluentValidation;

namespace Bookly.Validations
{
    public class UserValidator : AbstractValidator<UserDto>
    {
        private readonly IUserService userService;

        public UserValidator(IUserService userService)
        {
            this.userService = userService;

            RuleSet("Create", () =>
            {
                GeneralRules();

                RuleFor(_ => _.Email)
                    .MustAsync(async (email, ct) => await this.userService.GetByEmailAsync(email) == null)
                    .WithMessage(ValidationMessages.User.EmailAlreadyExists);

                RuleFor(_ => _.Password)
                    .NotEmpty()
                    .WithMessage(ValidationMessages.User.PasswordRequired)
                    .MinimumLength(8)
                    .WithMessage(ValidationMessages.User.PasswordMinLength)
                    .MaximumLength(100)
                    .WithMessage(ValidationMessages.User.PasswordMaxLength);
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.User.IdRequired);

                GeneralRules();

                RuleFor(_ => _.Email)
                    .MustAsync(async (dto, email, ct) =>
                    {
                        var existing = await this.userService.GetByEmailAsync(email);
                        return existing == null || existing.Id == dto.Id;
                    })
                    .WithMessage(ValidationMessages.User.EmailAlreadyExists);

                RuleFor(_ => _.Password)
                    .MinimumLength(8)
                    .WithMessage(ValidationMessages.User.PasswordMinLength)
                    .MaximumLength(100)
                    .WithMessage(ValidationMessages.User.PasswordMaxLength)
                    .When(_ => !string.IsNullOrEmpty(_.Password));
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.User.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.FirstName)
                .NotEmpty()
                .WithMessage(ValidationMessages.User.FirstNameRequired)
                .MaximumLength(100)
                .WithMessage(ValidationMessages.User.FirstNameMaxLength);

            RuleFor(_ => _.LastName)
                .NotEmpty()
                .WithMessage(ValidationMessages.User.LastNameRequired)
                .MaximumLength(100)
                .WithMessage(ValidationMessages.User.LastNameMaxLength);

            RuleFor(_ => _.Email)
                .NotEmpty()
                .WithMessage(ValidationMessages.User.EmailRequired)
                .EmailAddress()
                .WithMessage(ValidationMessages.User.EmailInvalidFormat)
                .MaximumLength(255)
                .WithMessage(ValidationMessages.User.EmailMaxLength);

            RuleFor(_ => _.PhoneNumber)
                .MaximumLength(20)
                .WithMessage(ValidationMessages.User.PhoneNumberMaxLength)
                .When(_ => !string.IsNullOrEmpty(_.PhoneNumber));

            RuleFor(_ => _.Role)
                .IsInEnum()
                .WithMessage(ValidationMessages.User.RoleInvalid);
        }
    }
}
