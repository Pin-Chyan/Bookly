using Bookly.Constants;
using Bookly.Entity.DTOs;

using FluentValidation;

namespace Bookly.Validations
{
    public class ScheduleValidator : AbstractValidator<ScheduleDto>
    {
        public ScheduleValidator()
        {
            RuleSet("Create", () =>
            {
                GeneralRules();
            });

            RuleSet("Update", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Schedule.IdRequired);

                GeneralRules();
            });

            RuleSet("Delete", () =>
            {
                RuleFor(_ => _.Id)
                    .GreaterThan(0)
                    .WithMessage(ValidationMessages.Schedule.IdRequired);
            });
        }

        private void GeneralRules()
        {
            RuleFor(_ => _.BranchId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Schedule.BranchIdRequired);

            RuleFor(_ => _.ServiceId)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Schedule.ServiceIdRequired);

            RuleFor(_ => _.StartDate)
                .NotEqual(default(DateOnly))
                .WithMessage(ValidationMessages.Schedule.StartDateRequired);

            RuleFor(_ => _.EndDate)
                .NotEqual(default(DateOnly))
                .WithMessage(ValidationMessages.Schedule.EndDateRequired)
                .GreaterThan(_ => _.StartDate)
                .WithMessage(ValidationMessages.Schedule.EndDateAfterStartDate);

            RuleFor(_ => _.DayStartTime)
                .NotEqual(default(TimeOnly))
                .WithMessage(ValidationMessages.Schedule.DayStartTimeRequired);

            RuleFor(_ => _.DayEndTime)
                .NotEqual(default(TimeOnly))
                .WithMessage(ValidationMessages.Schedule.DayEndTimeRequired)
                .GreaterThan(_ => _.DayStartTime)
                .WithMessage(ValidationMessages.Schedule.DayEndTimeAfterStart);

            RuleFor(_ => _.SessionDurationMins)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.Schedule.SessionDurationMinValue)
                .LessThanOrEqualTo(480)
                .WithMessage(ValidationMessages.Schedule.SessionDurationMaxValue);

            RuleFor(_ => _)
                .Must(_ => _.Monday || _.Tuesday || _.Wednesday || _.Thursday || _.Friday || _.Saturday || _.Sunday)
                .WithMessage(ValidationMessages.Schedule.AtLeastOneDayRequired);
        }
    }
}
