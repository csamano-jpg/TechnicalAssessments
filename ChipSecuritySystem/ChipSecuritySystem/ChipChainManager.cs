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
    internal class ChipChainManager
    {
        public ChipChainManager() { }

        public IList<ColorChip> SearchBag(IList<ColorChip> chips, Color startMarker, Color endMarker)
        {
            try
            {
                if (chips == null)
                    throw new ArgumentNullException(nameof(chips), "The chip collection cannot be null");

                // The chip collection must contain at least one chip with a Blue start marker and one chip with a Green end marker.
                if (!chips.Any(x => x.StartColor == Color.Blue) || !chips.Any(x => x.EndColor == Color.Green))
                    return new List<ColorChip>();

                var bestPath = new List<ColorChip>();
                var currentPath = new List<ColorChip>();
                var usedChips = new bool[chips.Count];

                DFS(chips, startMarker, endMarker, usedChips, currentPath, bestPath);

                return bestPath;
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
        #endregion
        private void DFS(IList<ColorChip> chips, Color currentColor, Color endColor, bool[] usedChips, List<ColorChip> currentPath, List<ColorChip> bestPath)
        {
            if (currentColor == endColor)
            {
                //  Return the longest path
                if (currentPath.Count > bestPath.Count)
                {
                    bestPath.Clear();
                    bestPath.AddRange(currentPath);
                }
            }

            for (int i = 0; i < chips.Count; i++)
            {
                if (usedChips[i] || chips[i].StartColor != currentColor)
                    continue;

                // Mark current chip as in use and update the current path
                usedChips[i] = true;
                currentPath.Add(chips[i]);

                // Check the next color on the chip 
                DFS(chips, chips[i].EndColor, endColor, usedChips, currentPath, bestPath);

                // Backtrack - Remove the chip after exploring this path
                usedChips[i] = false;
                currentPath.RemoveAt(currentPath.Count - 1);
            }
        }
    }
}
