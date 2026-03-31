using System.Net;

using Bookly.Entity.DTOs;
using Bookly.Test.Crud;
using Bookly.Test.Helpers;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Bookly.Test.Entities
{
    public class BranchCrudTest : GenericCrudTest<BranchDto>, IClassFixture<WebApplicationFactory<Program>>
    {
        private BranchDto? branch;

        private const string endpoint = "/odata/Branch";

        public BranchCrudTest(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        public override async Task Create()
        {
            // Arrange
            var payload = new BranchDto
            {
                BranchName  = "Test Branch",
                Address     = "1 Test Avenue",
                Phone       = "555-0100",
                IsActive    = true,
                CreatedAt   = DateTime.UtcNow
            };

            // Act
            var response = await httpClient.PostAsync(endpoint, ApiTestHelper.Serialize(payload));
            await ApiTestHelper.EnsureSuccessAsync(response);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            branch = await ApiTestHelper.Deserialize<BranchDto>(response);
            Assert.Equal(payload.BranchName, branch.BranchName);
            Assert.Equal(payload.Address, branch.Address);
            Assert.True(branch.Id > 0);
        }

        public override async Task Read()
        {
            // Arrange
            Assert.NotNull(branch);

            // Act
            var response = await httpClient.GetAsync($"{endpoint}({branch.Id})");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await ApiTestHelper.Deserialize<BranchDto>(response);
            Assert.Equal(branch.Id, result.Id);
            Assert.Equal(branch.BranchName, result.BranchName);
        }

        public override async Task Update()
        {
            // Arrange
            Assert.NotNull(branch);
            var payload = new BranchDto
            {
                Id          = branch.Id,
                BranchName  = "Updated Branch",
                Address     = "2 Updated Road",
                Phone       = "555-0200",
                IsActive    = branch.IsActive,
                CreatedAt   = branch.CreatedAt
            };

            // Act
            var response = await httpClient.PutAsync($"{endpoint}({branch.Id})", ApiTestHelper.Serialize(payload));

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            branch = await ApiTestHelper.Deserialize<BranchDto>(response);
            Assert.Equal(payload.BranchName, branch.BranchName);
            Assert.Equal(payload.Address, branch.Address);
        }

        public override async Task Delete()
        {
            // Arrange
            Assert.NotNull(branch);
            var id = branch.Id;

            // Act
            var deleteResponse = await httpClient.DeleteAsync($"{endpoint}({id})");
            var getResponse    = await httpClient.GetAsync($"{endpoint}({id})");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,  getResponse.StatusCode);
        }
    }
}
