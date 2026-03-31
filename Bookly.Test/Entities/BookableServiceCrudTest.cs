using System.Net;

using Bookly.Entity.DTOs;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Bookly.Test.Entities
{
    public class BookableServiceCrudTest : GenericCrudTest<BookableServiceDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private BookableServiceDto? service;

        private const string endpoint = "/odata/Service";
        private const long   branchId = 1;

        public BookableServiceCrudTest(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        public override async Task Create()
        {
            // Arrange
            var payload = new BookableServiceDto
            {
                BranchId     = branchId,
                ServiceName  = "Test Service",
                DurationMins = 60,
                IsActive     = true
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            service = await ApiTestHelper.Deserialize<BookableServiceDto>(response);
            Assert.Equal(payload.ServiceName, service.ServiceName);
            Assert.Equal(payload.DurationMins, service.DurationMins);
            Assert.True(service.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(service);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({service.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<BookableServiceDto>(response);
            Assert.Equal(service.Id, result.Id);
            Assert.Equal(service.ServiceName, result.ServiceName);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(service);
            var payload = new BookableServiceDto
            {
                Id           = service.Id,
                BranchId     = service.BranchId,
                ServiceName  = "Updated Service",
                DurationMins = 90,
                IsActive     = service.IsActive
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({service.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            service = await ApiTestHelper.Deserialize<BookableServiceDto>(response);
            Assert.Equal(payload.ServiceName, service.ServiceName);
            Assert.Equal(payload.DurationMins, service.DurationMins);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(service);
            var id = service.Id;

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,  getResponse.StatusCode);
        }
    }
}
