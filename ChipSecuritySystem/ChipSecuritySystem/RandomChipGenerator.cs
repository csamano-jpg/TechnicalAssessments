using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    public class RandomChipGenerator
    {
        private readonly Random _random;
        private readonly Color[] _colors;

        public RandomChipGenerator() : this(new Random())
        {
        }

        public RandomChipGenerator(Random random)
        {
            this._random = random;
            this._colors = (Color[])Enum.GetValues(typeof(Color));
        }

        private Color GetNextRandomColor() 
        {
            return this._colors[this._random.Next(this._colors.Length)];
        }

        public IList<ColorChip> Generate(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be non-negative.");

            var chips = new List<ColorChip>(count);

            for (int i = 0; i < count; i++)
            {
                chips.Add(new ColorChip(GetNextRandomColor(), GetNextRandomColor()));
            }

            return chips;
        }
    }
}
