using FluentValidation.TestHelper;
using Habits.API.Categories.DTO;
using Habits.API.Categories.Validations;

namespace Testing.UnitTesting.API.Validations
{
    public class PostCategoryValidationTests
    {
        [Theory]
        [InlineData("#FE33")]
        [InlineData("64444GG")]
        [InlineData("F0P")]
        public void Color_is_not_valid(string color)
        {
            PostCategoryRequest dto = new("Prueba", color, []);
            PostCategoryValidation validation = new PostCategoryValidation();

            var result = validation.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Color);
        }
        [Theory]
        [InlineData("#F33")]
        [InlineData("F33")]
        [InlineData("ffffff")]
        public void Color_is_valid(string color)
        {
            PostCategoryRequest dto = new("Prueba", color, []);
            PostCategoryValidation validation = new PostCategoryValidation();

            var result = validation.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Name_contains_less_than_40_characters()
        {
            PostCategoryRequest dto = new("ackEmperorBlackEmperorBlackEmperorBlackEm", "FFFFFF", []);
            PostCategoryValidation validation = new PostCategoryValidation();

            var result = validation.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Name);
        }


    }
}
