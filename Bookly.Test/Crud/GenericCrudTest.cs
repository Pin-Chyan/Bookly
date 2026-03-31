using Bookly.Test.Helpers;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Bookly.Test.Crud
{
    public abstract class GenericCrudTest<TDto> : ICrudTest
    {
        protected readonly HttpClient httpClient;

        protected GenericCrudTest(WebApplicationFactory<Program> factory)
        {
            httpClient = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = true
            });

            httpClient.DefaultRequestHeaders.Add("Prefer", "return=representation");
        }

        protected virtual Task AuthenticateAsync()
        {
            return ApiTestHelper.AuthenticateAsync(httpClient, "alice.nkosi@bookly.com", "TestPassword123!");
        }

        [Fact]
        public async Task CrudTest()
        {
            await AuthenticateAsync();
            await Create();
            await Read();
            await Update();
            await Delete();
        }

        public abstract Task Create();

        public abstract Task Read();

        public abstract Task Update();

        public abstract Task Delete();
    }
}
