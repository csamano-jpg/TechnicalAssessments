using System;
using System.Collections.Generic;
using System.IO;

namespace ChipSecuritySystem
{
    internal class ConsoleOutputManager
    {
        private readonly TextWriter writer;

        public ConsoleOutputManager() : this(Console.Out)
        {
        }

        public ConsoleOutputManager(TextWriter writer)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            this.writer = writer;
        }

        public void WriteNoSolution()
        {
            this.writer.WriteLine(Constants.ErrorMessage);
        }

        public int WriteNumberOfChips()
        {
            int chips = 0;
            do
            {
                this.writer.WriteLine("Enter number of chips (0-25):");
                string numChips = Console.ReadLine();
                int.TryParse(numChips, out chips);

                if (chips <= 25)
                    break;

            } while (true);

            return chips;
        }

        public void WriteInputChips(IList<ColorChip> chips)
        {
            this.writer.WriteLine("You have been given the following chips:");

            foreach (var chip in chips)
            {
                this.writer.WriteLine("[{0}, {1}]", chip.StartColor, chip.EndColor);
            }

            this.writer.WriteLine();
        }

        public void WriteSolution(IList<ColorChip> chipPath)
        {
            this.writer.WriteLine("The longest path to successfully link the Blue and Green markers is:");

            this.writer.WriteLine();
            this.writer.Write("Blue");

            foreach (var chip in chipPath)
            {
                this.writer.Write(" [{0}, {1}]", chip.StartColor, chip.EndColor);
            }

            this.writer.WriteLine(" Green");
        }

        public void WriteUnexpectedError()
        {
            this.writer.WriteLine("An unexpected error occurred while processing the chip bag.");
        }
    }
}