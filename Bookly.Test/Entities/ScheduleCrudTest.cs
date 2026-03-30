using System.Net;
using Bookly.Entity.DTOs;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Bookly.Test.Entities
{
    public class ScheduleCrudTest : GenericCrudTest<ScheduleDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private ScheduleDto? schedule;

        private const string endpoint  = "/odata/Schedule";
        private const long   branchId  = 1;
        private const long   serviceId = 1;

        public ScheduleCrudTest(WebApplicationFactory<Program> factory) : base(factory) { }

        public override async Task Create()
        {
            // Arrange
            var payload = new ScheduleDto
            {
                BranchId            = branchId,
                ServiceId           = serviceId,
                StartDate           = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate             = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)),
                DayStartTime        = new TimeOnly(9, 0),
                DayEndTime          = new TimeOnly(17, 0),
                SessionDurationMins = 60,
                Monday              = true,
                Wednesday           = true,
                Friday              = true,
                CreatedAt           = DateTime.UtcNow
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            schedule = await ApiTestHelper.Deserialize<ScheduleDto>(response);
            Assert.Equal(payload.SessionDurationMins, schedule.SessionDurationMins);
            Assert.Equal(payload.Monday,    schedule.Monday);
            Assert.Equal(payload.Wednesday, schedule.Wednesday);
            Assert.Equal(payload.Friday,    schedule.Friday);
            Assert.True(schedule.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(schedule);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({schedule.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<ScheduleDto>(response);
            Assert.Equal(schedule.Id, result.Id);
            Assert.Equal(schedule.SessionDurationMins, result.SessionDurationMins);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(schedule);
            var payload = new ScheduleDto
            {
                Id                  = schedule.Id,
                BranchId            = schedule.BranchId,
                ServiceId           = schedule.ServiceId,
                StartDate           = schedule.StartDate,
                EndDate             = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(2)),
                DayStartTime        = schedule.DayStartTime,
                DayEndTime          = schedule.DayEndTime,
                SessionDurationMins = 90,
                Tuesday             = true,
                Thursday            = true,
                CreatedAt           = schedule.CreatedAt
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({schedule.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            schedule = await ApiTestHelper.Deserialize<ScheduleDto>(response);
            Assert.Equal(payload.SessionDurationMins, schedule.SessionDurationMins);
            Assert.Equal(payload.Tuesday,  schedule.Tuesday);
            Assert.Equal(payload.Thursday, schedule.Thursday);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(schedule);
            var id = schedule.Id;

            // The ScheduleService auto-creates Slots for the schedule's date range.
            // Those Slots hold a FK to the Schedule, so they must be deleted first.
            var slotsResponse = await httpClient.GetAsync($"/odata/Slot?$filter=ScheduleId eq {id}");
            if (slotsResponse.IsSuccessStatusCode)
            {
                var body    = await slotsResponse.Content.ReadAsStringAsync();
                var wrapper = System.Text.Json.JsonSerializer.Deserialize<ODataList<SlotDto>>(body, ApiTestHelper.JsonOptions);
                if (wrapper?.Value != null)
                    foreach (var slot in wrapper.Value)
                        await httpClient.DeleteAsync($"/odata/Slot({slot.Id})");
            }

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        private sealed class ODataList<T>
        {
            [System.Text.Json.Serialization.JsonPropertyName("value")]
            public List<T>? Value { get; set; }
        }
    }
}
