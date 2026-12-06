using Habits.API.Categories.DTO;
using System.Net;
using System.Net.Http.Json;
using Testing.IntegrationTesting.Helpers;

namespace Testing.IntegrationTesting.CategoriesEndpoints
{
    [Collection("Database collection")]
    public class PostCategoriesTests(CustomWebApplication application) : IAsyncLifetime
    {
        [Fact]
        public async Task Dont_add_category_if_name_is_already_used()
        {
            CancellationToken token = CancellationToken.None;
            var client = application.CreateAuthClient();

            PostCategoryRequest body = new("Existe", "FFF333", []);
            var request = await client.PostAsJsonAsync("/api/users/samu/categories/", body, token);
            request.EnsureSuccessStatusCode();

            var request1 = await client.PostAsJsonAsync("/api/users/samu/categories/", body, token);

            Assert.Equal(HttpStatusCode.BadRequest, request1.StatusCode);
        }

        public ValueTask InitializeAsync() => ValueTask.CompletedTask;
        public async ValueTask DisposeAsync() => await application.ResetDB();
    }
}
