using Bookly.Entity.DTOs;

using Microsoft.OData.ModelBuilder;
using Microsoft.OData.Edm;

namespace Bookly.Configurations
{
    public static class ODataModelBuilderExtensions
    {
        public static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();

            builder.EntitySet<UserDto>("User");
            builder.EntitySet<BranchDto>("Branch");
            builder.EntitySet<BookableServiceDto>("Service");
            builder.EntitySet<SlotDto>("Slot");
            builder.EntitySet<AppointmentDto>("Appointment");
            builder.EntitySet<ScheduleDto>("Schedule");

            return builder.GetEdmModel();
        }
    }
}