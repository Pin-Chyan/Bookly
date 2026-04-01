namespace Bookly.Constants
{
    public static class ValidationMessages
    {
        public static class User
        {
            public const string FirstNameRequired       = "First name is required.";
            public const string FirstNameMaxLength      = "First name must not exceed 100 characters.";

            public const string LastNameRequired        = "Last name is required.";
            public const string LastNameMaxLength       = "Last name must not exceed 100 characters.";

            public const string EmailRequired           = "Email is required.";
            public const string EmailInvalidFormat      = "Email must be a valid email address.";
            public const string EmailMaxLength          = "Email must not exceed 255 characters.";
            public const string EmailAlreadyExists      = "A user with this email address already exists.";

            public const string PasswordRequired        = "Password is required.";
            public const string PasswordMinLength       = "Password must be at least 8 characters.";
            public const string PasswordMaxLength       = "Password must not exceed 100 characters.";

            public const string PhoneNumberMaxLength    = "Phone number must not exceed 20 characters.";

            public const string RoleInvalid             = "Role must be Superuser, Operator or Client.";

            public const string IdRequired              = "A valid user ID is required.";
        }

        public static class Branch
        {
            public const string IdRequired              = "A valid branch ID is required.";

            public const string NameRequired            = "Branch name is required.";
            public const string NameMaxLength           = "Branch name must not exceed 200 characters.";

            public const string AddressRequired         = "Branch address is required.";
            public const string AddressMaxLength        = "Branch address must not exceed 500 characters.";

            public const string PhoneMaxLength          = "Phone number must not exceed 20 characters.";
        }

        public static class Appointment
        {
            public const string IdRequired              = "A valid appointment ID is required.";

            public const string SlotIdRequired          = "A valid slot ID is required.";
            public const string ClientIdRequired        = "A valid client ID is required.";

            public const string StatusInvalid           = "Appointment status is invalid.";

            public const string NotesMaxLength          = "Notes must not exceed 1000 characters.";
        }

        public static class Slot
        {
            public const string IdRequired              = "A valid slot ID is required.";

            public const string BranchIdRequired        = "A valid branch ID is required.";
            public const string ServiceIdRequired       = "A valid service ID is required.";

            public const string SlotDateRequired        = "Slot date is required.";

            public const string StartTimeRequired       = "Start time is required.";
            public const string EndTimeRequired         = "End time is required.";
            public const string EndTimeAfterStartTime   = "End time must be after start time.";
        }

        public static class BookableService
        {
            public const string IdRequired              = "A valid service ID is required.";

            public const string BranchIdRequired        = "A valid branch ID is required.";

            public const string NameRequired            = "Service name is required.";
            public const string NameMaxLength           = "Service name must not exceed 200 characters.";

            public const string DurationRequired        = "Session duration is required.";
            public const string DurationMinValue        = "Session duration must be at least 1 minute.";
            public const string DurationMaxValue        = "Session duration must not exceed 480 minutes.";
        }

        public static class Schedule
        {
            public const string IdRequired              = "A valid schedule ID is required.";

            public const string BranchIdRequired        = "A valid branch ID is required.";
            public const string ServiceIdRequired       = "A valid service ID is required.";

            public const string StartDateRequired       = "Start date is required.";
            public const string EndDateRequired         = "End date is required.";
            public const string EndDateAfterStartDate   = "End date must be after start date.";

            public const string DayStartTimeRequired    = "Day start time is required.";
            public const string DayEndTimeRequired      = "Day end time is required.";
            public const string DayEndTimeAfterStart    = "Day end time must be after day start time.";

            public const string SessionDurationRequired = "Session duration is required.";
            public const string SessionDurationMinValue = "Session duration must be at least 1 minute.";
            public const string SessionDurationMaxValue = "Session duration must not exceed 480 minutes.";

            public const string AtLeastOneDayRequired   = "At least one day of the week must be selected.";
        }
    }
}
