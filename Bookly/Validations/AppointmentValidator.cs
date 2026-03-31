using Bookly.Constants;
using Bookly.Entity.DTOs;

using FluentValidation;

namespace Bookly.Validations
{
    public class AppointmentValidator : AbstractValidator<AppointmentDto>
    {
        public AppointmentValidator()
        {
            RuleSet("Create", () =>
            {
                GeneralRules();

                RuleFor(_ => _.ClientId)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Appointment.ClientIdRequired);
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Appointment.IdRequired);

                GeneralRules();
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Appointment.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.SlotId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Appointment.SlotIdRequired);

            RuleFor(_ => _.Status)
                .IsInEnum()
                .WithMessage(ValidationMessages.Appointment.StatusInvalid);

            RuleFor(_ => _.Notes)
                .MaximumLength(1000)
                .WithMessage(ValidationMessages.Appointment.NotesMaxLength)
                .When(_ => !string.IsNullOrEmpty(_.Notes));
        }
    }
}
