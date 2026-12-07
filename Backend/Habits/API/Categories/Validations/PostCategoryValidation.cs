using FluentValidation;
using Habits.API.Categories.DTO;

namespace Habits.API.Categories.Validations
{
    public class PostCategoryValidation : AbstractValidator<PostCategoryRequest>
    {
        public PostCategoryValidation()
        {
            RuleFor(x => x.Color).NotEmpty().Matches("\"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(40);
        }
    }
}
