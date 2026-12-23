using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ChipSecuritySystem.Tests
{
    [TestClass]
    public sealed class ChipManagerTests
    {
        [TestMethod]
        public void SearchBag_ReturnsValidPath()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Orange, Color.Purple)
            };

            ChipManager manager = new ChipManager();

            var result = manager.SearchBag(chips, Color.Blue, Color.Green);

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual(Color.Blue, result[0].StartColor);
            Assert.AreEqual(Color.Yellow, result[0].EndColor);
            Assert.AreEqual(Color.Yellow, result[1].StartColor);
            Assert.AreEqual(Color.Red, result[1].EndColor);
            Assert.AreEqual(Color.Red, result[2].StartColor);
            Assert.AreEqual(Color.Green, result[2].EndColor);
        }

        [TestMethod]
        public void SearchBag_ReturnsLongestAvailablePath()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Purple),
                new ColorChip(Color.Purple, Color.Green)
            };

            ChipManager manager = new ChipManager();

            var result = manager.SearchBag(chips, Color.Blue, Color.Green);

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual(Color.Blue, result[0].StartColor);
            Assert.AreEqual(Color.Yellow, result[1].StartColor);
            Assert.AreEqual(Color.Purple, result[2].StartColor);
        }

        [TestMethod]
        public void SearchBag_ReturnsEmptyListWhenNoPathExists()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Purple)
            };

            ChipManager manager = new ChipManager();

            var result = manager.SearchBag(chips, Color.Blue, Color.Green);

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void SearchBag_CanUseDuplicateChips()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Yellow, Color.Green)
            };

            ChipManager manager = new ChipManager();

            var result = manager.SearchBag(chips, Color.Blue, Color.Green);

            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void SearchBag_ReturnsCannotUnlockMasterPanelMessageOnly()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Blue),
                new ColorChip(Color.Yellow, Color.Yellow),
                new ColorChip(Color.Red, Color.Orange),
                new ColorChip(Color.Orange, Color.Blue),
                new ColorChip(Color.Purple, Color.Blue),
                new ColorChip(Color.Yellow, Color.Blue),
                new ColorChip(Color.Red, Color.Purple),
                new ColorChip(Color.Yellow, Color.Yellow),
                new ColorChip(Color.Green, Color.Purple),
                new ColorChip(Color.Green, Color.Yellow)
            };

            ChipManager manager = new ChipManager();

            var result = manager.SearchBag(chips, Color.Blue, Color.Green);

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void SearchBag_ThrowsWhenChipsAreNull()
        {
            ChipManager manager = new ChipManager();

            Assert.ThrowsException<System.ArgumentNullException>(
                () => manager.SearchBag(null, Color.Blue, Color.Green));
        }
    }
}