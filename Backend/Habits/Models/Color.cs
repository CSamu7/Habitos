namespace Habits.Models
{
    public class Color
    {
        public string Hex { get; } = null!;

        public Color(string hex)
        {
            Hex = Normalize(hex);
        }

        private string Normalize(string hex)
        {
            if (hex.First() == '#')
                hex = hex.Substring(1);
                  
            if (hex.Length != 3 && hex.Length != 6) throw new ArgumentException();

            string upper = hex.ToUpper();

            if (upper.Length == 6) return upper;

            string normalized = 
                $"{upper[0]}{upper[0]}{upper[1]}{upper[1]}{upper[2]}{upper[2]}";

            return normalized;
        }
    }
}
