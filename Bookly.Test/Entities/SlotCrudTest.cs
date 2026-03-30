using System.Net;

using Bookly.Entity.DTOs;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Bookly.Test.Entities
{
    // Prerequisites: a Branch with Id = 1 and a BookableService with Id = 1 must exist.
    public class SlotCrudTest : GenericCrudTest<SlotDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private SlotDto? slot;

        private const string endpoint  = "/odata/Slot";
        private const long   branchId  = 1;
        private const long   serviceId = 1;

        public SlotCrudTest(WebApplicationFactory<Program> factory) : base(factory) { }

        public override async Task Create()
        {
            // Arrange
            var payload = new SlotDto
            {
                BranchId   = branchId,
                ServiceId  = serviceId,
                ScheduleId = null,
                SlotDate   = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                StartTime  = new TimeOnly(10, 0),
                EndTime    = new TimeOnly(11, 0),
                IsBlocked  = false
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            slot = await ApiTestHelper.Deserialize<SlotDto>(response);
            Assert.Equal(payload.SlotDate, slot.SlotDate);
            Assert.Equal(payload.StartTime, slot.StartTime);
            Assert.True(slot.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(slot);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({slot.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<SlotDto>(response);
            Assert.Equal(slot.Id, result.Id);
            Assert.Equal(slot.SlotDate, result.SlotDate);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(slot);
            var payload = new SlotDto
            {
                Id         = slot.Id,
                BranchId   = slot.BranchId,
                ServiceId  = slot.ServiceId,
                ScheduleId = slot.ScheduleId,
                SlotDate   = slot.SlotDate,
                StartTime  = new TimeOnly(14, 0),
                EndTime    = new TimeOnly(15, 0),
                IsBlocked  = true
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({slot.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            slot = await ApiTestHelper.Deserialize<SlotDto>(response);
            Assert.Equal(payload.StartTime, slot.StartTime);
            Assert.Equal(payload.IsBlocked, slot.IsBlocked);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(slot);
            var id = slot.Id;

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,  getResponse.StatusCode);
        }
    }
}
