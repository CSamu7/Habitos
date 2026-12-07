using FluentValidation;
using Habits.API.Categories.DTO;
using Habits.API.Categories.Validations;
using Habits.API.Routines.DTO;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace Habits.API.Categories.Filters
{
    public class PostCategoryFilter : IEndpointFilter
    {
        private readonly IValidator<PostCategoryRequest> _validation;
        public PostCategoryFilter(IValidator<PostCategoryRequest> validation) {
            _validation = validation;
        }
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var body = context.GetArgument<PostCategoryRequest>(1);

            var result = _validation.Validate(body);

            if (!result.IsValid)
                return TypedResults.ValidationProblem(result.ToDictionary());

            return await next(context);

        }
    }
}
