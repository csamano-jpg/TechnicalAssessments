using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChipSecuritySystem.Tests
{
    [TestClass]
    public sealed class RandomChipGeneratorTests
    {
        [TestMethod]
        public void Generate_ReturnsRequestedNumberOfChips()
        {
            var generator = new RandomChipGenerator(new System.Random(12345));

            var result = generator.Generate(25);

            Assert.AreEqual(25, result.Count);
        }

        [TestMethod]
        public void Generate_ReturnsEmptyListForZeroCount()
        {
            var generator = new RandomChipGenerator(new System.Random(12345));

            var result = generator.Generate(0);

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Generate_ThrowsForNegativeCount()
        {
            var generator = new RandomChipGenerator(new System.Random(12345));

            Assert.ThrowsException<System.ArgumentOutOfRangeException>(
                () => generator.Generate(-1));
        }
    }
}