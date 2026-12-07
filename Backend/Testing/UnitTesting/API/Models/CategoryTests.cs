using Habits.Models;

namespace Testing.UnitTesting.API.Models
{
    public class CategoryTests
    {
        [Theory]
        [InlineData("fff", "FFFFFF")]
        [InlineData("E2e2e2", "E2E2E2")]
        [InlineData("#FFF", "FFFFFF")]
        public void Color_is_normalized(string color, string expected)
        {
            Category category = new Category { Color = new(color), Name = "Prueba", Routines = [] };

            Assert.Equal(expected, category.Color.Hex);
        }
    }
}
