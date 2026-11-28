using FluentValidation;
using Habits.API.Categories.DTO;

namespace Habits.API.Categories.Validations
{
    public class CategoryValidation : AbstractValidator<PostCategoryRequest>
    {
        public CategoryValidation()
        {
            RuleFor(x => x.Color).NotEmpty().Matches("@\"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(40);
        }
    }
}
