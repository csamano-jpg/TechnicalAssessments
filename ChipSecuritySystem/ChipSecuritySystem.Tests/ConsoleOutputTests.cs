using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ChipSecuritySystem.Tests
{
    [TestClass]
    public sealed class ConsoleOutputManagerTests
    {
        [TestMethod]
        public void WriteSolution_WritesTheChipChain()
        {
            using (var outputBuffer = new StringWriter())
            {
                var output = new ConsoleOutputManager(outputBuffer);
                var chain = new List<ColorChip>
                {
                    new ColorChip(Color.Blue, Color.Yellow),
                    new ColorChip(Color.Yellow, Color.Green)
                };

                output.WriteSolution(chain);

                StringAssert.Contains(outputBuffer.ToString(), "[Blue, Yellow]");

                StringAssert.Contains(outputBuffer.ToString(), "[Yellow, Green]");
            }
        }
    }
}