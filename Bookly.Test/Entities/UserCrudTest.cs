using System.Net;

using Bookly.Entity.DTOs;
using Bookly.Entity.Enums;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Bookly.Test.Entities
{
    public class UserCrudTest : GenericCrudTest<UserDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private UserDto? user;

        private const string endpoint = "/odata/User";

        public UserCrudTest(WebApplicationFactory<Program> factory) : base(factory) { }

        public override async Task Create()
        {
            // Arrange
            var payload = new UserDto
            {
                FirstName   = "Test",
                LastName    = "User",
                Email       = $"test.{DateTime.UtcNow.Ticks}@example.com",
                Password    = "TestPassword123!",
                PhoneNumber = "555-0100",
                Role        = EnumUserRole.Client,
                BranchId    = null,
                CreatedAt   = DateTime.UtcNow
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            user = await ApiTestHelper.Deserialize<UserDto>(response);
            Assert.Equal(payload.FirstName, user.FirstName);
            Assert.Equal(payload.Email, user.Email);
            Assert.True(user.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(user);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({user.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<UserDto>(response);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.Email, result.Email);
            Assert.Null(result.Password);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(user);
            var payload = new UserDto
            {
                Id          = user.Id,
                FirstName   = "Updated",
                LastName    = "User",
                Email       = user.Email,
                PhoneNumber = "555-0200",
                Role        = user.Role,
                BranchId    = user.BranchId,
                CreatedAt   = user.CreatedAt
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({user.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            user = await ApiTestHelper.Deserialize<UserDto>(response);
            Assert.Equal(payload.FirstName, user.FirstName);
            Assert.Equal(payload.PhoneNumber, user.PhoneNumber);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(user);
            var id = user.Id;

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,  getResponse.StatusCode);
        }
    }
}
