using Bookly.Constants;
using Bookly.Entity.DTOs;

using FluentValidation;

namespace Bookly.Validations
{
    public class SlotValidator : AbstractValidator<SlotDto>
    {
        public SlotValidator()
        {
            RuleSet("Create", () =>
            {
                GeneralRules();
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Slot.IdRequired);

                GeneralRules();
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Slot.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.BranchId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Slot.BranchIdRequired);

            RuleFor(_ => _.ServiceId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Slot.ServiceIdRequired);

            RuleFor(_ => _.SlotDate)
                .NotEqual(default(DateOnly))
                .WithMessage(ValidationMessages.Slot.SlotDateRequired);

            RuleFor(_ => _.StartTime)
                .NotEqual(default(TimeOnly))
                .WithMessage(ValidationMessages.Slot.StartTimeRequired);

            RuleFor(_ => _.EndTime)
                .NotEqual(default(TimeOnly))
                .WithMessage(ValidationMessages.Slot.EndTimeRequired)
                .GreaterThan(_ => _.StartTime)
                .WithMessage(ValidationMessages.Slot.EndTimeAfterStartTime);
        }
    }
}
