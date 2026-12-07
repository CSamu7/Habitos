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
        //Ampliar pruebas a 3 caracteres.
        public void Color_is_not_valid(string color)
        {
            PostCategoryRequest dto = new("Prueba", color, []);
            PostCategoryValidation validation = new PostCategoryValidation();

            var result = validation.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Color);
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
