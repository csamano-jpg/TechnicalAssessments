using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            var output = new ConsoleOutputManager();
            int chips = output.WriteNumberOfChips();

            try
            {
                var generator = new RandomChipGenerator();
                var bag = new Bag(generator.Generate(chips));
                var manager = new ChipManager();

                var result = manager.SearchBag(bag.Chips, Color.Blue, Color.Green);

                output.WriteInputChips(bag.Chips);

                if (result.Count == 0)
                {
                    output.WriteNoSolution();
                    return;
                }

                output.WriteSolution(result);

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey(intercept: true);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception)
            {
                output.WriteUnexpectedError();
            }
        }
    }
}
