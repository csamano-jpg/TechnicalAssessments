using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    internal class Bag
    {
        private IList<ColorChip> _chips; // Use an IList to allow easier access of integer indexing later on for backtracking

        public Bag(IList<ColorChip> chips)
        {
            if (chips == null)
                throw new ArgumentNullException(nameof(chips), "The chip collection cannot be null.");

            this._chips = chips;
            this.SortChipsByStartColor();        
        }

        public IList<ColorChip> Chips
        {
            get { return _chips; }
            set { _chips = value; }
        }

        private void SortChipsByStartColor()
        {
            // Sort the chips - will help when printing the chips in order of their start color for easier debugging and visualization
            this._chips = this._chips.OrderBy(x =>
            {
                switch (x.StartColor)
                {
                    case Color.Blue:
                        return 0;
                    case Color.Green:
                        return 6;
                    default:
                        return 1;
                }
            }).ToList();
        }
    }
}
