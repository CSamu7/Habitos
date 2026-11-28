using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Habits.Models.Converters
{
    public class NullableColorConverter : ValueConverter<Color?, string?>
    {
        public NullableColorConverter() : base(
            color => color == null ? null : color.Hex,
            value => value == null ? null : new Color(value)) { }
    }
}
