using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    internal class ChipManager
    {
        private List<ColorChip> _bestPath = new List<ColorChip>();
        private Dictionary<Color, List<int>> _chipLookup = new Dictionary<Color, List<int>>();

        public IList<ColorChip> SearchBag(IList<ColorChip> chips, Color startMarker, Color endMarker)
        {
            try
            {
                _bestPath.Clear();

                if (chips == null)
                    throw new ArgumentNullException(nameof(chips), "The chip collection cannot be null");

                // The chip collection must contain at least one chip with a Blue start marker and one chip with a Green end marker
                if (!chips.Any(x => x.StartColor == Color.Blue) || !chips.Any(x => x.EndColor == Color.Green))
                    return new List<ColorChip>();

                LoadChipDictionary(chips);

                var currentPath = new List<ColorChip>();
                var usedChips = new bool[chips.Count];
                

                DFS(chips, startMarker, endMarker, usedChips, currentPath);

                return _bestPath;
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("An error has occured: {0} - {1}", MethodBase.GetCurrentMethod()?.Name, ex.Message), ex);
            }
        }

        #region DFS Algorithm
        /* 
         * SearchBag(currentColor, usedChips, currentPath):
         *  if currentColor == Green (EndMarker)
         *   save currentPath if it is longer than the best path
         *   for each unused chip:
         *       if chip.StartColor == currentColor:
         *           mark chip as used
         *           SearchBag(chip.EndColor, usedChips, currentPath + currrent chip)
         *          
         *          if the search on the next color fails - Backtrack
         *           unmark chip in the currentPath and check the next unused chip
         *           
         *  Search will end when all possible paths have been explored        
         */

        private void DFS(IList<ColorChip> chips, Color currentColor, Color endColor, bool[] usedChips, List<ColorChip> currentPath)
        {
            if (currentColor == endColor)
            {
                //  Return the longest path
                if (currentPath.Count > _bestPath.Count)
                {
                    _bestPath.Clear();
                    _bestPath.AddRange(currentPath);
                }
            }

            // Slight Optimization - Let's prune some branches eailer on
            int remaining = chips.Count - currentPath.Count;

            if (currentPath.Count + remaining <= _bestPath.Count)
                return;

            // No chips connect to the current color
            if (!_chipLookup.TryGetValue(currentColor, out var candidates))
                return;

            // Only examine chips connected to the current color
            foreach (int chipIndex in candidates)
            {
                if (usedChips[chipIndex])
                    continue;

                // Mark current chip as in use and update the current path
                usedChips[chipIndex] = true;
                currentPath.Add(chips[chipIndex]);

                // Check the next color on the chip 
                ColorChip chip = chips[chipIndex];

                Color nextColor = chip.StartColor == currentColor ? chip.EndColor : chip.StartColor;

                DFS(chips, nextColor, endColor, usedChips, currentPath);

                // Backtrack - Remove the chip after exploring this path
                usedChips[chipIndex] = false;
                currentPath.RemoveAt(currentPath.Count - 1);
            }
        }
        #endregion

        #region Helpers
        private void LoadChipDictionary(IList<ColorChip> chips)
        {
            // Group chips by both of their colors
            _chipLookup = chips.SelectMany((chip, index) => new[]
                {
                    new { Color = chip.StartColor, Index = index },
                    new { Color = chip.EndColor, Index = index }
                })
                .GroupBy(x => x.Color)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(x => x.Index).ToList());
        }
        #endregion
    }
}
