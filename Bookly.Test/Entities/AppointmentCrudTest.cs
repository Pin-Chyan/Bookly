using System.Net;
using Bookly.Entity.DTOs;
using Bookly.Entity.Enums;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Bookly.Test.Entities
{
    // Prerequisites: a Slot with Id = 1 and a User (Client) with Id = 1 must exist.
    public class AppointmentCrudTest : GenericCrudTest<AppointmentDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private AppointmentDto? appointment;

        private const string endpoint = "/odata/Appointment";
        private const long   slotId   = 1;
        private const long   clientId = 1;

        public AppointmentCrudTest(WebApplicationFactory<Program> factory) : base(factory) { }

        public override async Task Create()
        {
            // Arrange
            var payload = new AppointmentDto
            {
                SlotId           = slotId,
                ClientId         = clientId,
                Status           = EnumAppointmentStatus.Booked,
                Notes            = "Test appointment",
                ConfirmationCode = "TEST-001",
                CreatedAt        = DateTime.UtcNow,
                UpdatedAt        = DateTime.UtcNow
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            appointment = await ApiTestHelper.Deserialize<AppointmentDto>(response);
            Assert.Equal(payload.Status, appointment.Status);
            Assert.Equal(payload.Notes, appointment.Notes);
            Assert.True(appointment.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(appointment);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({appointment.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<AppointmentDto>(response);
            Assert.Equal(appointment.Id, result.Id);
            Assert.Equal(appointment.Status, result.Status);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(appointment);
            var payload = new AppointmentDto
            {
                Id               = appointment.Id,
                SlotId           = appointment.SlotId,
                ClientId         = appointment.ClientId,
                Status           = EnumAppointmentStatus.Unavailable,
                Notes            = "Updated notes",
                ConfirmationCode = appointment.ConfirmationCode,
                CreatedAt        = appointment.CreatedAt,
                UpdatedAt        = DateTime.UtcNow
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({appointment.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            appointment = await ApiTestHelper.Deserialize<AppointmentDto>(response);
            Assert.Equal(payload.Status, appointment.Status);
            Assert.Equal(payload.Notes, appointment.Notes);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(appointment);
            var id = appointment.Id;

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,  getResponse.StatusCode);
        }
    }
}
